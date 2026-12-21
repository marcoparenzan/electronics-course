using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;

namespace Courses.Web;

public sealed class NotebookRun(IConfiguration config)
{
    private readonly SemaphoreSlim slot = new(1, 1);

    public bool Enabled => config.GetValue<bool>("Course:EnableExecution");

    public async Task<RunResult> RunAsync(Lesson lesson, CancellationToken cancellationToken)
    {
        if (!Enabled)
            return new(null, "Notebook execution is disabled.");
        if (!await slot.WaitAsync(0, cancellationToken))
            return new(null, "Another notebook is running. Try again once it finishes.");

        var folder = Path.Combine(Path.GetTempPath(), "electronics-" + Guid.NewGuid().ToString("N"));
        try
        {
            Directory.CreateDirectory(folder);
            // The notebook and the data it reads. The run works on this copy: the course files stay as they are.
            foreach (var file in Directory.EnumerateFiles(lesson.Folder))
                if (!string.Equals(Path.GetExtension(file), ".md", StringComparison.OrdinalIgnoreCase))
                    File.Copy(file, Path.Combine(folder, Path.GetFileName(file)));

            var jupytersharp = Locate(config["Course:JupyterSharp"] ?? "jupytersharp");
            var start = new ProcessStartInfo(jupytersharp)
            {
                WorkingDirectory = folder,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            foreach (var argument in new[] { "run", lesson.Stem + ".ipynb", "--output", "executed.ipynb", "--fail-fast" })
                start.ArgumentList.Add(argument);

            var kernelPaths = config["Course:KernelPaths"];
            // A JupyterSharp that carries the kernel in its own kernels folder needs no other.
            var bundled = Path.GetDirectoryName(jupytersharp) is { Length: > 0 } home
                && Directory.Exists(Path.Combine(home, "kernels", lesson.Language.Kernel));
            if (string.IsNullOrWhiteSpace(kernelPaths) && !bundled && OperatingSystem.IsWindows())
            {
                var installed = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Programs", "JupyterSharp", "kernels", lesson.Language.Kernel);
                if (Directory.Exists(installed))
                    kernelPaths = string.Join(Path.PathSeparator, new[] { installed,
                        Environment.GetEnvironmentVariable("JUPYTERSHARP_KERNEL_PATHS") }
                        .Where(path => !string.IsNullOrWhiteSpace(path)));
            }
            // JUPYTERSHARP_KERNEL_PATHS would replace the bundled kernels with the ones installed on the machine.
            if (bundled)
                start.Environment.Remove("JUPYTERSHARP_KERNEL_PATHS");
            if (!string.IsNullOrWhiteSpace(kernelPaths))
            {
                start.ArgumentList.Add("--kernel-paths");
                start.ArgumentList.Add(kernelPaths);
            }

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            var limit = TimeSpan.FromSeconds(config.GetValue("Course:TimeoutSeconds", 300));
            timeout.CancelAfter(limit);
            var clock = Stopwatch.StartNew();
            using var process = Process.Start(start)!;
            var stdout = process.StandardOutput.ReadToEndAsync();
            var stderr = process.StandardError.ReadToEndAsync();
            try
            {
                await process.WaitForExitAsync(timeout.Token);
            }
            catch (OperationCanceledException)
            {
                if (!process.HasExited)
                {
                    try { process.Kill(entireProcessTree: true); }
                    catch (InvalidOperationException) when (process.HasExited) { }
                }
                await process.WaitForExitAsync();
                await Task.WhenAll(stdout, stderr);
                return new(null, cancellationToken.IsCancellationRequested
                    ? "Run stopped." : $"The notebook exceeded the time limit of {limit.TotalSeconds:0} seconds.");
            }

            var output = await stdout;
            var errors = await stderr;
            var executed = Path.Combine(folder, "executed.ipynb");
            var cells = File.Exists(executed)
                ? NotebookCells.Read(await File.ReadAllTextAsync(executed, cancellationToken), embeddedMedia: true) : null;
            if (process.ExitCode != 0 || cells is null)
            {
                var diagnostic = string.IsNullOrWhiteSpace(errors) ? output : errors;
                var hint = diagnostic.Contains("Undefined function or variable") || diagnostic.Contains("ModuleNotFoundError") || diagnostic.Contains("error CS0103")
                    ? $"The {lesson.Language.Label} kernel may be older than this lesson needs: set Course:KernelPaths to a newer one.\n" : "";
                return new(cells, $"JupyterSharp exited with code {process.ExitCode}.\n{hint}{diagnostic[^Math.Min(diagnostic.Length, 2000)..]}");
            }

            return new(cells, string.Create(CultureInfo.InvariantCulture,
                $"Evaluated on a copy at {DateTime.Now:HH:mm:ss} in {clock.Elapsed.TotalSeconds:0.0} s."));
        }
        catch (Win32Exception)
        {
            return new(null, "Could not start JupyterSharp. Check Course:JupyterSharp and the server's PATH.");
        }
        catch (OperationCanceledException)
        {
            return new(null, "Run stopped.");
        }
        finally
        {
            try
            {
                if (Directory.Exists(folder))
                    Directory.Delete(folder, recursive: true);
            }
            finally { slot.Release(); }
        }
    }

    // A path with a folder in it is relative to the application, not to the temporary folder of the run.
    private static string Locate(string command) =>
        Path.GetFileName(command) == command ? command : Path.GetFullPath(command, AppContext.BaseDirectory);
}

/// <summary>The cells as the run left them (null when there are none to show) and what happened.</summary>
public sealed record RunResult(IReadOnlyList<NotebookCell>? Cells, string Message);
