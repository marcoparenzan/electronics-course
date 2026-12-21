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
jupytersharp run lesson.m.ipynb --in-place --markdown lesson.m.md
```

Needs `jupytersharp` 0.3.1-net11-preview.10 and the MatSharp kernel 0.1.0-net11-preview.15, or later. `lesson.m.md` and `lesson.m_images` are generated: edit only the notebook.

## PySharp version

Every lesson also has a Python notebook, `lesson.py.ipynb`, with the same text and the same cells translated to PySharp; `lesson.py.md` and `lesson.py_images` are generated from it.

```powershell
jupytersharp run lesson.py.ipynb --in-place --markdown lesson.py.md
```

It needs the PySharp kernel `PySharp.JupyterSharp.Kernel` 0.1.1-net11-preview.11 or later. Numbers that come from random generators (Monte Carlo, noise) differ from the MatSharp run, and some values are printed in another format.

When a lesson changes, change both notebooks: nothing keeps them in step.

## Read it in the browser

```powershell
dotnet run --project Electronics\src\Courses.Web
```

See [the application](Electronics/src/README.md).

## License

MIT, Copyright (c) 2026 Marco Parenzan; see [LICENSE](LICENSE).

## C# version

Every lesson also has a C# notebook, `lesson.cs.ipynb`, with the same text and the same cells; `lesson.cs.md` and `lesson.cs_images` are generated from it.
It runs on the `ndsharp` kernel (`NDSharp.JupyterSharp.Kernel` 0.1.0-net11-preview.4 or later), which imports the short functions of `NDSharp.Science`: the cells need no `#r` and no `using`.
The C# notebooks were translated from the PySharp ones and use the same numerical methods and random generator, so the numbers they print agree with the PySharp run.
