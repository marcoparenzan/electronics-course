# Courses

Courses written as notebooks on the [ScienceSharp](https://github.com/marcoparenzan/ScienceSharp) suite. One chapter is one lesson in one notebook, with a Markdown page generated from its run.

| Course | Chapters | State |
|---|---|---|
| [Electronics, step by step](Electronics/README.md) | 149 planned in 17 parts, 149 written | written and run; review pending |

Start with [Electronics, part 1](Electronics/Lectures/01-circuits-constant-in-time/README.md). Each part is a folder, and each chapter has its own folder inside it: `01-.../02-...` is chapter 1.2.

## Run a lesson

The lessons use MatSharp (MATLAB language) and run in JupyterSharp, in VS Code or from a terminal:

```powershell
cd Electronics\Lectures\01-circuits-constant-in-time\01-charge-current-voltage-power
jupytersharp run lesson.ipynb --in-place --markdown lesson.md
```

Needs `jupytersharp` 0.3.1-net11-preview.10 and the MatSharp kernel 0.1.0-net11-preview.15, or later. `lesson.md` and `lesson_images` are generated: edit only the notebook.

## Read it in the browser

```powershell
dotnet run --project Electronics\src\Courses.Web
```

See [the application](Electronics/src/README.md).

## License

MIT, Copyright (c) 2026 Marco Parenzan; see [LICENSE](LICENSE).
