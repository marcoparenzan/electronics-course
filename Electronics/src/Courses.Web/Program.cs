using Courses.Web;
using Courses.Web.Components;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddSingleton<CourseCatalog>();
builder.Services.AddSingleton<CourseMarkdown>();
builder.Services.AddSingleton<NotebookRun>();

var app = builder.Build();
var catalog = app.Services.GetRequiredService<CourseCatalog>();

if (!app.Environment.IsDevelopment())
    app.UseExceptionHandler("/Error", createScopeForErrors: true);

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapGet("/notebooks/{id}", (string id, string? lang) =>
    catalog.Find(id)?.In(lang == "py") is { } lesson
        ? Results.File(lesson.Notebook, "application/x-ipynb+json", $"electronics-{id}{(lesson.IsPython ? "-python" : "")}.ipynb")
        : Results.NotFound());

IResult Media(Lesson? lesson, string name, HttpContext context)
{
    if (lesson is null ||
        CourseCatalog.MediaType(name) is not { } type ||
        !System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z0-9][a-zA-Z0-9_.-]*$"))
        return Results.NotFound();

    var path = Path.Combine(lesson.Images, name);
    if (!File.Exists(path))
        return Results.NotFound();
    context.Response.Headers.ContentSecurityPolicy = "default-src 'none'; style-src 'unsafe-inline'; sandbox";
    context.Response.Headers.XContentTypeOptions = "nosniff";
    return Results.File(path, type, enableRangeProcessing: true);
}

app.MapGet("/media/{id}/{name}", (string id, string name, HttpContext context) => Media(catalog.Find(id), name, context));
app.MapGet("/media/{id}/py/{name}", (string id, string name, HttpContext context) =>
    Media(catalog.Find(id) is { HasPython: true } lesson ? lesson.In(python: true) : null, name, context));

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
