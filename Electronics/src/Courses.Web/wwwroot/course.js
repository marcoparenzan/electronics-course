window.MathJax = { startup: { typeset: false } };

function updateCourseContent() {
    document.querySelectorAll('.prose a[href$=".wav"]:not([data-audio])').forEach(link => {
        link.dataset.audio = "true";
        const audio = document.createElement("audio");
        audio.controls = true;
        audio.preload = "none";
        audio.src = link.href;
        link.after(audio);
    });

    document.querySelectorAll('.prose a[href^="data:audio/wav;base64,"]:not([data-audio])').forEach(link => {
        link.dataset.audio = "true";
        const audio = document.createElement("audio");
        audio.controls = true;
        audio.preload = "none";
        audio.src = link.href;
        link.after(audio);
    });

    // Source code: MatSharp is MATLAB, PySharp is Python, the ndsharp kernel runs C#. Output blocks (language-text) stay plain.
    if (window.hljs) {
        if (!window.hljs.getLanguage("matsharp") && window.hljs.getLanguage("matlab"))
            window.hljs.registerAliases(["matsharp"], { languageName: "matlab" });
        if (!window.hljs.getLanguage("pysharp"))
            window.hljs.registerAliases(["pysharp"], { languageName: "python" });
        if (!window.hljs.getLanguage("ndsharp"))
            window.hljs.registerAliases(["ndsharp"], { languageName: "csharp" });
        document.querySelectorAll('pre code[class*="language-"]:not(.language-text):not([data-highlighted])').forEach(block => {
            const language = [...block.classList].find(name => name.startsWith("language-")).slice(9);
            if (window.hljs.getLanguage(language))
                window.hljs.highlightElement(block);
        });
    }

    if (window.MathJax.typesetPromise) {
        const math = [...document.querySelectorAll('.prose .math:not([data-typeset])')];
        if (math.length) {
            math.forEach(element => element.dataset.typeset = "true");
            window.MathJax.typesetPromise(math).catch(error => console.error(error));
        }
    }
}

const courseObserver = new MutationObserver(updateCourseContent);
document.addEventListener("DOMContentLoaded", () => {
    courseObserver.observe(document.body, { childList: true, subtree: true });
    updateCourseContent();
});
window.addEventListener("load", updateCourseContent);
