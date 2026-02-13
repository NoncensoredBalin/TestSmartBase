using FileCommander.Core.Abstractions;
using FileCommander.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddScoped<IFileSystemProvider, FileSystemProvider>();
builder.Services.AddScoped<IFileBrowserService, FileBrowserService>();
builder.Services.AddScoped<IFileOperationsService, FileOperationsService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();

app.Run();
