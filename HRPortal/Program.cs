using HRPortal.Data;
using HRPortal.Mappings;
using HRPortal.Repositories;
using HRPortal.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAutoMapper(typeof(EmployeeProfile));


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();

builder.Services.AddDbContext<HRPortalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CompanyDBConnection")));

builder.Services.AddMvc();

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IEmployeeFilterService, EmployeeFilterService>();
builder.Services.AddScoped<IExportDataService, ExportDataService>();

var app = builder.Build();


// Creates DB if not exists + applies migrations
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<HRPortalDbContext>();
    db.Database.Migrate();

    // Apply seed.sql
    var sqlFile = Path.Combine(AppContext.BaseDirectory, "Data", "seed.sql");
    if (File.Exists(sqlFile))
    {
        var sql = File.ReadAllText(sqlFile);
        db.Database.ExecuteSqlRaw(sql);
    }
}



// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.UseSession();

app.Run();
