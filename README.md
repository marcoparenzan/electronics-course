# Courses

Courses written as notebooks on the [ScienceSharp](https://github.com/marcoparenzan/ScienceSharp) suite. One lesson is one notebook, with a Markdown page generated from its run.

| Course | Lessons | State |
|---|---|---|
| [Electronics, step by step](Electronics/PLAN.md) | 149 planned in 17 chapters, 2 written | in progress |

Start with [Electronics, chapter 1](Electronics/01-circuits-constant-in-time/README.md). Each chapter is a folder, and each lesson has its own folder inside it.

## Run a lesson

The lessons use MatSharp (MATLAB language) and run in JupyterSharp, in VS Code or from a terminal:

```powershell
cd Electronics\01-circuits-constant-in-time\01-charge-current-voltage-power
jupytersharp run lesson.ipynb --in-place --markdown lesson.md
```

Needs `jupytersharp` 0.3.1-net11-preview.9 and the MatSharp kernel 0.1.0-net11-preview.6, or later. `lesson.md` and `lesson_images` are generated: edit only the notebook.

## License

MIT, Copyright (c) 2026 Marco Parenzan; see [LICENSE](LICENSE).
