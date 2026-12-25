# Courses

Courses written as notebooks on the [ScienceSharp](https://github.com/marcoparenzan/ScienceSharp) suite. One chapter is one lesson in one notebook, with a Markdown page generated from its run.

| Course | Chapters | State |
|---|---|---|
| [Electronics, step by step](Electronics/README.md) | 302 in 31 parts, each in MatSharp, PySharp and C# | written and run; review pending |

**Read it online:** <https://electronics-course.marcoparenzan.it>. The site shows every lesson in the three languages, has interactive labs, and can run the notebooks of the course again (**Run all**).

Start with [Electronics, part 1](Electronics/Lectures/01-circuits-constant-in-time/README.md). Each part is a folder, and each chapter has its own folder inside it: `01-.../02-...` is chapter 1.2. [PLAN.md](Electronics/PLAN.md) lists every chapter and what it needed from the suite; [BOOK-COVERAGE.md](Electronics/BOOK-COVERAGE.md) maps the course against the topics of a general electronics handbook.

## Installation

To run the lessons on your own machine you need the .NET 11 SDK, the `jupytersharp` command-line tool and three kernels:

| Notebook | Kernel | Version |
|---|---|---|
| `lesson.m.ipynb` (MatSharp, MATLAB language) | `MatSharp.JupyterSharp.Kernel` | 0.1.0-net11-preview.17 or later |
| `lesson.py.ipynb` (PySharp, Python) | `PySharp.JupyterSharp.Kernel` | 0.1.1-net11-preview.14 or later |
| `lesson.cs.ipynb` (C#) | `NDSharp.JupyterSharp.Kernel` | 0.1.0-net11-preview.4 or later |

`jupytersharp` 0.3.1-net11-preview.10 or later. MatSharp kernel preview.17 is the first with `atand`, `besselj`, `stairs` and the other functions that lessons 9.8 and 21.10 use. As of 2026-12-25 it is built from source (MatSharp `main`), not yet published as a package; with preview.16 every other lesson runs.

The web site does not depend on what is installed: it carries its own JupyterSharp with the three kernels, built from source by [src/bundle-jupytersharp.py](Electronics/src/bundle-jupytersharp.py).

## Run a lesson

From a terminal, or open the notebook in VS Code:

```powershell
cd Electronics\Lectures\01-circuits-constant-in-time\01-charge-current-voltage-power
jupytersharp run lesson.m.ipynb --in-place --markdown lesson.m.md
jupytersharp run lesson.py.ipynb --in-place --markdown lesson.py.md
jupytersharp run lesson.cs.ipynb --in-place --markdown lesson.cs.md
```

`lesson.*.md` and the `lesson.*_images` folders are generated: edit only the notebooks. If the environment variable `JUPYTERSHARP_KERNEL_PATHS` is set, it replaces the kernels found in the standard folders; clear it to use another installation.

## Three languages

Every lesson has the same text and the same cells in three notebooks:

- **MatSharp** (`lesson.m.ipynb`): the reference version; the numbers quoted in the text come from it.
- **PySharp** (`lesson.py.ipynb`): the cells translated to Python with PySharp's NumPy and Matplotlib. Since PySharp 0.1.1-net11-preview.18 (kernel preview.14) a seeded `np.random` draws exactly NumPy's values.
- **C#** (`lesson.cs.ipynb`): translated from the PySharp version, on the short functions of `NDSharp.Science` (no `#r` and no `using` needed).

Numbers that come from random generators (Monte Carlo, noise) differ between MatSharp and the other two. They also differ between PySharp and C# in the lessons with seeded draws (13 of them), since PySharp draws NumPy's values and C# keeps its own generator. Other numbers agree, at times printed in another format. When a lesson changes, change all three notebooks: nothing keeps them in step.

## Read it in the browser on your machine

```powershell
dotnet run --project Electronics\src\Courses.Web
```

See [the application](Electronics/src/README.md): how it finds the lessons, how **Run all** works, the labs and how the site is published.

## License

MIT, Copyright (c) 2026 Marco Parenzan; see [LICENSE](LICENSE).
