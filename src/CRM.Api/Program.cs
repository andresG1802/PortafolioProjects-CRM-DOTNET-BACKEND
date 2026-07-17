using CRM.Api.Common;
using CRM.Api.Database;
using CRM.Api.Repositories.Activities;
using CRM.Api.Repositories.Contacts;
using CRM.Api.Repositories.Customers;
using CRM.Api.Repositories.Deals;
using CRM.Api.Repositories.Leads;
using CRM.Api.Repositories.Notes;
using CRM.Api.Repositories.Tags;
using CRM.Api.Repositories.Users;
using CRM.Api.Services.Activities;
using CRM.Api.Services.Auth;
using CRM.Api.Services.Contacts;
using CRM.Api.Services.Customers;
using CRM.Api.Services.Dashboard;
using CRM.Api.Services.Deals;
using CRM.Api.Services.Leads;
using CRM.Api.Services.Notes;
using CRM.Api.Services.Tags;
using CRM.Api.Services.Users;
using FastEndpoints;
using FastEndpoints.Security;
using FastEndpoints.Swagger;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IContactRepository, ContactRepository>();
builder.Services.AddScoped<ILeadRepository, LeadRepository>();
builder.Services.AddScoped<IDealRepository, DealRepository>();
builder.Services.AddScoped<IActivityRepository, ActivityRepository>();
builder.Services.AddScoped<INoteRepository, NoteRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();

builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<ContactService>();
builder.Services.AddScoped<LeadService>();
builder.Services.AddScoped<DealService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<ActivityService>();
builder.Services.AddScoped<NoteService>();
builder.Services.AddScoped<TagService>();
builder.Services.AddScoped<DashboardService>();

var jwtSecret = builder.Configuration["Jwt:Secret"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services
    .AddAuthenticationJwtBearer(
        signingOptions => signingOptions.SigningKey = jwtSecret,
        bearerOptions =>
        {
            bearerOptions.TokenValidationParameters.ValidateIssuer = true;
            bearerOptions.TokenValidationParameters.ValidIssuer = jwtIssuer;
            bearerOptions.TokenValidationParameters.ValidateAudience = true;
            bearerOptions.TokenValidationParameters.ValidAudience = jwtAudience;
        })
    .AddAuthorization();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(o => o.AddPolicy("Default", p => p
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()));

builder.Services.AddFastEndpoints();
builder.Services.SwaggerDocument(o =>
{
    o.DocumentSettings = s =>
    {
        s.Title = "CRM API";
        s.Version = "v1";
    };
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseCors("Default");
app.UseAuthentication();
app.UseAuthorization();
app.UseFastEndpoints(c =>
{
    c.Serializer.Options.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerGen();
}

app.Run();
