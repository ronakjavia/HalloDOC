using BusinessAccessLayer.Respository;
using BusinessAccessLayer.Respository.Interfaces;
using DataAccessLayer.DataContext;
using DataAccessLayer.ViewModels;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<HalloDocDbContext>(Options => Options.UseNpgsql(builder.Configuration.GetConnectionString("dbcs")));

builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IActionsRepo, ActionsRepo>();
builder.Services.AddScoped<IProviderLocationRepository, ProviderLocationRepository>();
builder.Services.AddScoped<IPartnerRepository, PartnerRepository>();
builder.Services.AddScoped<IProviderRepository, ProviderRepository>();
builder.Services.AddScoped<IAccessRepository, AccessRepository>();
builder.Services.AddScoped<IRecordRepository, RecordRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IPatientReqRepository, PatientReqRepository>();
builder.Services.AddScoped<IProviderDashRepository, ProviderDashRepository>();
builder.Services.AddScoped<IProviderActionsRepo, ProviderActionsRepo>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddSession();


var emailConfig = builder.Configuration
                    .GetSection("EmailConfiguration")
                    .Get<EmailConfiguration>();

builder.Services.AddSingleton(emailConfig);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseSession();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
