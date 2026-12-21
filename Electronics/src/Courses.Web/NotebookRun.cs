using System.ComponentModel;
using System.Diagnostics;

namespace Courses.Web;

public sealed class NotebookRun(IConfiguration config, CourseMarkdown markdown)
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
            // The notebook and the data it reads; the generated page and figures are made again by the run.
            foreach (var file in Directory.EnumerateFiles(lesson.Folder))
                if (!string.Equals(Path.GetExtension(file), ".md", StringComparison.OrdinalIgnoreCase))
                    File.Copy(file, Path.Combine(folder, Path.GetFileName(file)));

            var start = new ProcessStartInfo(config["Course:JupyterSharp"] ?? "jupytersharp")
            {
                WorkingDirectory = folder,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            foreach (var argument in new[] { "run", lesson.Stem + ".ipynb", "--markdown", lesson.Stem + ".md", "--fail-fast" })
                start.ArgumentList.Add(argument);

            var kernelPaths = config["Course:KernelPaths"];
            if (string.IsNullOrWhiteSpace(kernelPaths) && OperatingSystem.IsWindows())
            {
                var installed = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "Programs", "JupyterSharp", "kernels", lesson.IsPython ? "pysharp" : "matsharp");
                if (Directory.Exists(installed))
                    kernelPaths = string.Join(Path.PathSeparator, new[] { installed,
                        Environment.GetEnvironmentVariable("JUPYTERSHARP_KERNEL_PATHS") }
                        .Where(path => !string.IsNullOrWhiteSpace(path)));
            }
            if (!string.IsNullOrWhiteSpace(kernelPaths))
            {
                start.ArgumentList.Add("--kernel-paths");
                start.ArgumentList.Add(kernelPaths);
            }

            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            var limit = TimeSpan.FromSeconds(config.GetValue("Course:TimeoutSeconds", 300));
            timeout.CancelAfter(limit);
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
            var export = Path.Combine(folder, lesson.Stem + ".md");
            if (process.ExitCode != 0 || !File.Exists(export))
            {
                var diagnostic = string.IsNullOrWhiteSpace(errors) ? output : errors;
                var hint = diagnostic.Contains("Undefined function or variable") || diagnostic.Contains("ModuleNotFoundError")
                    ? $"The {(lesson.IsPython ? "PySharp" : "MatSharp")} kernel may be older than this lesson needs: set Course:KernelPaths to a newer one.\n" : "";
                return new(null, $"JupyterSharp exited with code {process.ExitCode}.\n{hint}{diagnostic[^Math.Min(diagnostic.Length, 2000)..]}");
            }

            var html = markdown.Render(await File.ReadAllTextAsync(export, cancellationToken),
                lesson, removeTitle: true, runFolder: folder);
            return new(html, "Notebook completed.");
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
}

public sealed record RunResult(string? Html, string Message);
