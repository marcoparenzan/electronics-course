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
