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

app.MapGet("/notebooks/{id}", (string id) =>
    catalog.Find(id) is { } lesson
        ? Results.File(lesson.Notebook, "application/x-ipynb+json", $"electronics-{id}.ipynb")
        : Results.NotFound());

app.MapGet("/media/{id}/{name}", (string id, string name, HttpContext context) =>
{
    if (catalog.Find(id) is not { } lesson ||
        CourseCatalog.MediaType(name) is not { } type ||
        !System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z0-9][a-zA-Z0-9_.-]*$"))
        return Results.NotFound();

    var path = Path.Combine(lesson.Folder, "lesson_images", name);
    if (!File.Exists(path))
        return Results.NotFound();
    context.Response.Headers.ContentSecurityPolicy = "default-src 'none'; style-src 'unsafe-inline'; sandbox";
    context.Response.Headers.XContentTypeOptions = "nosniff";
    return Results.File(path, type, enableRangeProcessing: true);
});

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
