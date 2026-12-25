# ScienceSharp Courses · Electronics

Installation: the .NET 11 SDK is enough to read the course. **Run all** also needs `jupytersharp` 0.3.1-net11-preview.10 or later and the kernels listed in the [course README](../../README.md#installation): MatSharp kernel 0.1.0-net11-preview.17 or later (the first with `atand` and `besselj`, used by 9.8 and 21.10; built from source until it is packed), PySharp kernel 0.1.1-net11-preview.14, NDSharp kernel 0.1.0-net11-preview.4.

From the Science workspace root:

```powershell
dotnet run --project Courses/Electronics/src/Courses.Web
dotnet test Courses/Electronics/src/Courses.slnx
```

Open [the local course](http://localhost:5019). The syllabus is discovered from the numbered part and lesson directories in [Lectures](../Lectures); part titles come from each part's README. Restart the app after adding or moving lessons. The tests open every lesson page and its notebook view, and check figures and links, in both languages. Build output goes to `D:\Dev\BuildArtifacts\Courses` (see `Directory.Build.props`).

To read the lessons from another folder, give the folder that holds the numbered parts:

```powershell
$env:Course__ContentRoot = 'D:\path\to\Lectures'
dotnet run --project Courses/Electronics/src/Courses.Web
```

The lesson reader uses the saved `lesson.m.md` export, with a fallback to the notebook view when the export is absent. Keep `lesson.m.ipynb`, `lesson.m.md`, and `lesson.m_images` together. MathJax loads from jsDelivr to display TeX.

The local launch profile enables **Run all** for the notebooks in the course catalog. The app copies the selected notebook, and the data files next to it, to a temporary directory, runs JupyterSharp on the copy, and puts the fresh outputs into the cells, with the time of the run. The saved course files remain intact. **Clear outputs** empties the cells on the page, so that it is visible that what appears next has just been computed; **Saved outputs** brings the published ones back. If `jupytersharp` is missing from the server's PATH, set `Course__JupyterSharp` to its executable path. Set `Course__KernelPaths` to the MatSharp plugin directory when using a custom installation. The app otherwise checks the standard Windows MatSharp installation, then uses JupyterSharp's normal kernel discovery.

Execution defaults to disabled when the local launch profile is absent. A server with it enabled lets every visitor start a run. The temporary directory separates files for each run. JupyterSharp still executes under the server's account.

Lesson 2.3 includes an original theory note and a live RC lab. The lab evaluates the ideal charging equation directly in Blazor. The notebook runs the published exercise through MatSharp.

## MatSharp, PySharp and C#

A switch next to the lesson tabs shows the lesson and its notebook in MatSharp, PySharp or C#. The choice is the `lang` query parameter (`py` or `cs`; MatSharp when absent), kept by the sidebar, the previous and next links and the links between lessons. The PySharp files are `lesson.py.ipynb`, `lesson.py.md` and `lesson.py_images` in the same folder.

Running a PySharp notebook needs the PySharp kernel (`PySharp.JupyterSharp.Kernel` 0.1.1-net11-preview.14 or later): the app looks in the standard JupyterSharp `kernels\pysharp` folder, or set `Course__KernelPaths` to the folder of the plugin (it can list several folders, separated by `;`).

A run is stopped after 300 seconds; `Course__TimeoutSeconds` changes the limit.

## Editing the stylesheet

Tailwind CSS 4 scans the Razor components and compiles `wwwroot/app.css` from `tailwind.css`. The generated CSS is included in Git, so running or publishing the .NET app requires no Node.js. From `src/Courses.Web`, install the pinned packages with `npm ci`, then use `npm run build:css` before committing a style change. Use `npm run watch:css` while editing.

## Labs

Some lessons have a **Lab** tab: sliders that redraw charts as they move, listed at `/labs`. The site computes them itself (`Courses.Web/Labs`), with no notebook and no kernel, so they also work where **Run all** is off. To add one, add a `Lab` to `LabCatalog`: the lesson it belongs to, its sliders and a function that returns charts, values and, if wanted, sounds. `LabTests` computes every lab at the ends of its sliders.

## Published site

The course is at <https://electronics-course.marcoparenzan.it> (custom domain since 2026-12-25, with an App Service managed certificate bound by SNI; <https://electronics-marcoparenzan.azurewebsites.net> still works). Azure App Service `electronics-marcoparenzan`, resource group and plan `marcoparenzan`, subscription "Azure subscription 1", Windows, .NET 11, WebSockets on). **Run all** is on there: any visitor can run the notebooks of the course (not code of their own), one at a time, on the CPU of the plan. The deployed site carries its own JupyterSharp with the MatSharp, PySharp and C# kernels in the `jupytersharp` folder, set with the app settings `Course__EnableExecution=true` and `Course__JupyterSharp=jupytersharp\JupyterSharp.Cli.exe`. Set `Course__EnableExecution=false` to turn it off.

It is deployed by hand; there is no pipeline. The source is public: <https://github.com/marcoparenzan/electronics-course>, linked from the site header (**Source**). To publish a new version from `Courses/Electronics`:

```powershell
dotnet publish src/Courses.Web -c Release -o D:\Dev\BuildArtifacts\tmp\courses-publish-<date>
Copy-Item Lectures D:\Dev\BuildArtifacts\tmp\courses-publish-<date>\Lectures -Recurse
python src/bundle-jupytersharp.py D:\Dev\Science D:\Dev\BuildArtifacts\tmp\jupytersharp-<date> D:\Dev\BuildArtifacts\tmp\courses-publish-<date>\jupytersharp
# zip the folder, then upload the zip to Kudu (az webapp deploy dropped the connection; zipdeploy with a bearer token worked)
curl -X POST -H "Authorization: Bearer $(az account get-access-token --subscription 'Azure subscription 1' --query accessToken -o tsv)" -H "Content-Type: application/zip" --data-binary @courses.zip "https://electronics-marcoparenzan.scm.azurewebsites.net/api/zipdeploy?isAsync=true"
```

Build the JupyterSharp bundle once after a change in the suite and reuse it for the deploys that follow (copy its folder into the publish output as `jupytersharp`); the folders given to the script must not exist yet. Before publishing, re-run the lessons with the new bundle and compare the outputs, so that the saved pages match what **Run all** gives. When testing a bundle on this machine, clear `JUPYTERSHARP_KERNEL_PATHS`: it is set to the installed MatSharp kernel and would replace the bundled one.

The app setting `Course__ContentRoot=Lectures` makes the site read the `Lectures` folder that sits next to the application.

The C# files are `lesson.cs.ipynb`, `lesson.cs.md` and `lesson.cs_images`. Running them needs the C# kernel of NDSharp (`NDSharp.JupyterSharp.Kernel` 0.1.0-net11-preview.4 or later, the first with the functions of `NDSharp.Science`), in the standard JupyterSharp `kernels\ndsharp` folder or listed in `Course__KernelPaths`.
