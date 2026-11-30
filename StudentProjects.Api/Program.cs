using Microsoft.EntityFrameworkCore;
using StudentProjects.Api.Data;
using StudentProjects.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("StudentProjectsDatabase");
if (builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddDbContext<StudentProjectsDbContext>(options => options.UseInMemoryDatabase("StudentProjects"));
}
else
{
    builder.Services.AddDbContext<StudentProjectsDbContext>(options =>
        options.UseSqlServer(connectionString));
}
builder.Services.AddScoped<ProjectService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudentProjectsDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.Run();
