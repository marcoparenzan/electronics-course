"""Builds the JupyterSharp that the web site carries: the CLI and the three kernels of the course.

usage: python bundle-jupytersharp.py <science-folder> <staging-folder> <destination-folder>

<science-folder> holds the JupyterSharp, MatSharp, PySharp and NDSharp repositories.
The full publish goes to <staging-folder>; only what Windows x64 needs for the course is copied
to <destination-folder> (for the site: <publish-output>/jupytersharp).
"""
import fnmatch
import os
import shutil
import subprocess
import sys

KERNELS = {"matsharp": "MatSharp", "pysharp": "PySharp", "ndsharp": "NDSharp"}
# Native libraries no lesson uses: OpenCV and libtorch. Debug symbols are not needed either.
LEFT_OUT = ("OpenCvSharpExtern*", "opencv_videoio_ffmpeg*", "torch_cpu.*", "*.pdb")


def wanted(parts):
    if parts[0] == "kernels" and len(parts) > 1 and parts[1] not in KERNELS:
        return False
    if "runtimes" in parts[:-1]:
        platform = parts[parts.index("runtimes") + 1]
        if platform not in ("win", "win-x64"):
            return False
    return not any(fnmatch.fnmatch(parts[-1], pattern) for pattern in LEFT_OUT)


def publish(project, output, *options):
    subprocess.run(["dotnet", "publish", project, "-c", "Release", "-o", output, *options], check=True)


def main(science, staging, destination):
    for folder in (staging, destination):
        if os.path.exists(folder):
            sys.exit(f"{folder} already exists: give a new folder.")
    # Self-contained: the site does not depend on where the server keeps its .NET runtime.
    publish(os.path.join(science, "JupyterSharp", "src", "JupyterSharp.Cli"), staging,
            "-r", "win-x64", "--self-contained", "true")
    for kernel, repo in KERNELS.items():
        publish(os.path.join(science, repo, "src", f"{repo}.JupyterSharp.Kernel"),
                os.path.join(staging, "kernels", kernel), "-p:PySharpExternalNatives=true")
    for root, _, files in os.walk(staging):
        for name in files:
            source = os.path.join(root, name)
            relative = os.path.relpath(source, staging)
            if wanted(relative.split(os.sep)):
                target = os.path.join(destination, relative)
                os.makedirs(os.path.dirname(target), exist_ok=True)
                shutil.copy2(source, target)


if __name__ == "__main__":
    if len(sys.argv) != 4:
        sys.exit(__doc__)
    main(*sys.argv[1:])
