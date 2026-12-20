# ScienceSharp Courses · Electronics

From the Science workspace root, run the .NET 11 Blazor app with:

```powershell
dotnet run --project Courses/Electronics/src/Courses.Web
```

Open [the local course](http://localhost:5019). The syllabus is discovered from the numbered part and lesson directories. Restart the app after adding or moving lessons.

If the course directories move, point the app to their parent folder. An absolute path works from any working directory.

```powershell
$env:Course__ContentRoot = 'D:\path\to\course-content'
dotnet run --project Courses/Electronics/src/Courses.Web
```

The lesson reader uses the saved `lesson.md` export, with a fallback to the notebook view when the export is absent. Keep `lesson.ipynb`, `lesson.md`, and `lesson_images` together. MathJax loads from jsDelivr to display TeX.

The local launch profile enables **Run all** for the notebooks in the course catalog. The app copies the selected notebook to a temporary directory, runs JupyterSharp, and displays the newly generated output in the browser. The saved course files remain intact. If `jupytersharp` is missing from the server's PATH, set `Course__JupyterSharp` to its executable path. Set `Course__KernelPaths` to the MatSharp plugin directory when using a custom installation. The app otherwise checks the standard Windows MatSharp installation, then uses JupyterSharp's normal kernel discovery.

Execution defaults to disabled when the local launch profile is absent. Enable it only on a trusted local server. The temporary directory separates files for each run. JupyterSharp still executes under the server's account.

Lesson 2.3 includes an original theory note and a live RC lab. The lab evaluates the ideal charging equation directly in Blazor. The notebook runs the published exercise through MatSharp.

