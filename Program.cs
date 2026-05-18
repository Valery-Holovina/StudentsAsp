
//dotnet new web -n MyWebApp && cd MyWebApp && dotnet run

using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection"); // in appsettings.json 

            builder.Services.AddDbContext<StudentContext>(options =>
                options.UseNpgsql(connectionString));
 

builder.Services.AddControllers();
builder.Services.AddScoped<IStudentService, StudentService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();
app.MapControllers();
app.UseCors("AllowAll");
 



app.Run();
