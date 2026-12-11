using Microsoft.EntityFrameworkCore;
using RajuTrainingInstitute.Data;
using RajuTrainingInstitute.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<InstituteDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("InstituteDb")
        ?? "Data Source=institute.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InstituteDbContext>();
    db.Database.EnsureCreated();
    if (!db.Courses.Any())
    {
        db.Courses.AddRange(
            new Course { Title = "Azure DevOps Engineer", Category = "Cloud & DevOps", Duration = "12 Weeks", Fee = 18000, Mode = "Online / Classroom", Description = "Azure, Git, CI/CD, Docker, Kubernetes and Terraform." },
            new Course { Title = "Full Stack .NET Developer", Category = "Development", Duration = "16 Weeks", Fee = 22000, Mode = "Online / Classroom", Description = "C#, ASP.NET Core, MVC, Web API, SQL and deployment." },
            new Course { Title = "Kubernetes & AKS", Category = "Cloud & DevOps", Duration = "6 Weeks", Fee = 12000, Mode = "Online", Description = "Containers, YAML, Deployments, Services, Ingress and AKS." }
        );
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.Run();
