using System.Security.Claims;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using ServiceFlow.API.Middleware;
using ServiceFlow.Application.Configuration;
using ServiceFlow.Application.Services;
using ServiceFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters
        .Add(new JsonStringEnumConverter());
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt"));

builder.Services.AddScoped<JwtSettings>();

var connectionString = builder.Configuration
    .GetConnectionString("ConnectionString");

builder.Services.AddDbContext<ServiceFlowDbContext>(option =>
{
    option.UseSqlServer(connectionString);
});

builder.Services.AddScoped<ServiceFlow.Application.ServicesInterfaces.ICustomerRepository, ServiceFlow.Infrastructure.Repositories.customerRepository>();
builder.Services.AddScoped<ServiceFlow.Application.ServicesInterfaces.IAuthRepository, ServiceFlow.Infrastructure.Repositories.AuthRepository>();
builder.Services.AddScoped<ServiceFlow.Application.ServicesInterfaces.ITechnicanRepository, ServiceFlow.Infrastructure.Repositories.TechnicanRepository>();
builder.Services.AddScoped<ServiceFlow.Application.ServicesInterfaces.IPersonRepository, ServiceFlow.Infrastructure.Repositories.PersonRepository>();
builder.Services.AddScoped<ServiceFlow.Application.ServicesInterfaces.IUserRepository, ServiceFlow.Infrastructure.Repositories.userRepository>();
builder.Services.AddScoped<ServiceFlow.Application.ServicesInterfaces.IEmployeeRepository, ServiceFlow.Infrastructure.Repositories.EmployeeRepository>();
builder.Services.AddScoped<ServiceFlow.Application.ServicesInterfaces.IServiceTypeRepository, ServiceFlow.Infrastructure.Repositories.ServiceTypeRepository>();
builder.Services.AddScoped< ServiceFlow.Application.ServicesInterfaces.IManagerRepository,ServiceFlow.Infrastructure.Repositories.ManagerRepository>();


builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<TechnicanService>();
builder.Services.AddScoped<PersonService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<EmployeeService>();
builder.Services.AddScoped<ServiceTypeService>();
builder.Services.AddScoped<ManagerService>();



builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>

options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = true,
    ValidateAudience = true,
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true,

    ValidIssuer = builder.Configuration["jwt:issuer"],
    ValidAudience = builder.Configuration["jwt:audience"],
    IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(builder.Configuration["JWT:SecretKey"]!))


});

builder.Services.AddAuthorization(config =>
{
    config.AddPolicy("CustomerOwnerOrAdmin", policy =>
    {

        policy.RequireAuthenticatedUser();

        policy.RequireAssertion(context =>
        {
            if(context.Resource is not HttpContext httpContext)
            {
                return false;
            }

            if (!int.TryParse(
                httpContext.Request.RouteValues["personID"]?.ToString(),
                out int routeId) || routeId <= 0)
                return false;

            if (  httpContext.User.IsInRole("Employee") || httpContext.User.IsInRole("Manager"))
            {
                return true;
            }



            return int.TryParse(httpContext.User.FindFirstValue("personID"), out int personID) && personID == routeId;

        }
            );
    });

});


builder.Services.AddAuthorization(config =>

{
    config.AddPolicy("TechnicanOwnerOrAdmin", policy =>

    {
        policy.RequireAuthenticatedUser();

        policy.RequireAssertion(handler =>
        {
            if (handler.Resource is not HttpContext httpContext)
                return false;

            if (!int.TryParse(httpContext.Request.RouteValues["TechnicanID"]?.ToString(), out int routeID))
                return false;

            if (!int.TryParse(httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier), out int userID))
                return false;

            if(httpContext.User.IsInRole("Manager") || httpContext.User.IsInRole("Employee"))
                return true;

           

            return userID == routeID;
        }
        );
    }

    ) ;
}
);

builder.Services.AddAuthorization(config =>
{
    config.AddPolicy("EmployeeOwnerOrManager", policy =>
    {
        policy.RequireAuthenticatedUser();

        policy.RequireAssertion(handler =>
        {
            if (handler.User.IsInRole("Manager"))
                return true;

            if (!handler.User.IsInRole("Employee"))
                return false;

            if (handler.Resource is not HttpContext httpContext)
                return false;

            if (!int.TryParse(
                httpContext.Request.RouteValues["EmployeeID"]?
                    .ToString(),
                out int routeID))
                return false;

            if (!int.TryParse(
                handler.User.FindFirstValue(
                    ClaimTypes.NameIdentifier),
                out int userID))
                return false;

            return userID == routeID;
        });
    });
});


// Register Swagger generator and customize its behavior.
builder.Services.AddSwaggerGen(options =>
{


    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ServiceFlow API",
        Version = "v1"
    });

    // ===============================
    // 1) Define the JWT Bearer security scheme
    // ===============================
    //
    // This tells Swagger that our API uses JWT Bearer authentication
    // through the HTTP Authorization header.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        // The name of the HTTP header where the token will be sent.
        Name = "Authorization",


        // Indicates this is an HTTP authentication scheme.
        Type = SecuritySchemeType.Http,


        // Specifies the authentication scheme name.
        // Must be exactly "Bearer" for JWT Bearer tokens.
        Scheme = "Bearer",


        // Optional metadata to describe the token format.
        BearerFormat = "JWT",


        // Specifies that the token is sent in the request header.
        In = ParameterLocation.Header,


        // Text shown in Swagger UI to guide the user.
        Description = "Enter: Bearer {your JWT token}"
    });



// ===============================
// 2) Require the Bearer scheme for secured endpoints
// ===============================
//
// This tells Swagger that endpoints protected by [Authorize]
// require the Bearer token defined above.
options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
{
    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
});
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "ServiceFlow API V1");
    });
}

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
