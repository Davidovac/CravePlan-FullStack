using System.Text;
using Npgsql;
using AutoMapper;
using CravePlan.Application.Mapping;
using CravePlan.Application.Common;
using CravePlan.Application.Interfaces;
using CravePlan.Application.Services;
using CravePlan.Api.Middleware;
using CravePlan.Domain.Interfaces;
using CravePlan.Infrastructure.Data;
using CravePlan.Infrastructure.Identity;
using CravePlan.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("PostgreSQL")
	?? throw new InvalidOperationException("Connection string 'PostgreSQL' is missing.");

if (builder.Environment.IsEnvironment("Testing"))
{
	var testingConnectionStringBuilder = new NpgsqlConnectionStringBuilder(connectionString);
	if (string.IsNullOrWhiteSpace(testingConnectionStringBuilder.Host))
	{
		testingConnectionStringBuilder.Host = "localhost";
		testingConnectionStringBuilder.Port = 5432;
		testingConnectionStringBuilder.Database = "test";
		testingConnectionStringBuilder.Username = "test";
		testingConnectionStringBuilder.Password = "test";
		connectionString = testingConnectionStringBuilder.ConnectionString;
	}
}

var jwtSecret = builder.Configuration["Jwt:SecretKey"];

if (string.IsNullOrWhiteSpace(jwtSecret) || jwtSecret.Length < 32)
{
	if (builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Testing"))
	{
		jwtSecret = "development-placeholder-secret-key-1234567890";
	}
	else
	{
		throw new InvalidOperationException("Jwt:SecretKey must be configured and be at least 32 characters long.");
	}
}

var npgsqlDataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString)
    .EnableDynamicJson()
	.UseNetTopologySuite();

var npgsqlDataSource = npgsqlDataSourceBuilder.Build();

builder.Services.AddControllers()
	.ConfigureApiBehaviorOptions(options =>
	{
		options.InvalidModelStateResponseFactory = context =>
		{
			var details = new ValidationProblemDetails(context.ModelState)
			{
				Status = StatusCodes.Status422UnprocessableEntity,
			};

			return new UnprocessableEntityObjectResult(details);
		};
	});
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
	options.UseNpgsql(npgsqlDataSource, npgsqlOptions => npgsqlOptions.UseNetTopologySuite());
    options.EnableSensitiveDataLogging(); // TEMP: shows parameter values
    options.LogTo(Console.WriteLine, new[] { Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted });
});
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
	{
		options.Password.RequiredLength = 8;
		options.Password.RequireDigit = true;
		options.Password.RequireUppercase = true;
		options.SignIn.RequireConfirmedEmail = false;
		options.User.RequireUniqueEmail = true;
	})
	.AddEntityFrameworkStores<ApplicationDbContext>()
	.AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
	{
		options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
		options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
	})
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
			ValidateIssuer = true,
			ValidIssuer = builder.Configuration["Jwt:Issuer"],
			ValidateAudience = true,
			ValidAudience = builder.Configuration["Jwt:Audience"],
			ValidateLifetime = true,
			ClockSkew = TimeSpan.Zero,
		};
		options.Events = new JwtBearerEvents
		{
			OnMessageReceived = context =>
			{
				if (context.Request.Cookies.TryGetValue("accessToken", out var token))
				{
					context.Token = token;
				}

				return Task.CompletedTask;
			},
		};
	});

builder.Services.AddAuthorizationBuilder()
	.AddPolicy("AdminOnly", policy => policy.RequireRole(RoleNames.Administrator))
	.AddPolicy("OwnerOnly", policy => policy.RequireRole(RoleNames.Owner))
	.AddPolicy("CustomerOnly", policy => policy.RequireRole(RoleNames.Customer));

builder.Services.AddCors(options =>
{
	options.AddPolicy("SpaPolicy", policy =>
	{
		policy.WithOrigins("http://localhost:5173", "https://localhost:5173")
			.AllowAnyHeader()
			.AllowAnyMethod()
			.AllowCredentials();
	});
});

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAdminUserService, AdminUserService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IOwnerService, OwnerService>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<IOwnerPlanService, OwnerPlanService>();
builder.Services.AddScoped<IOwnerPanelService, OwnerPanelService>();
builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IRestaurantService, RestaurantService>();
builder.Services.AddScoped<ITableService, TableService>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddScoped<IWorkScheduleService, WorkScheduleService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserService, IdentityUserService>();
builder.Services.AddScoped<IEmailService, StubEmailService>();
builder.Services.AddScoped<IImageStorageService, LocalImageStorageService>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();
var mapperConfiguration = new MapperConfiguration(cfg =>
{
    cfg.AddMaps(typeof(OwnerMappingProfile).Assembly);
}, Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);

mapperConfiguration.AssertConfigurationIsValid();

builder.Services.AddSingleton(mapperConfiguration);
builder.Services.AddSingleton<IMapper>(sp => mapperConfiguration.CreateMapper(sp.GetService));
builder.Services.AddHostedService<IdentitySeeder>();

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
	var mapper = scope.ServiceProvider.GetRequiredService<IMapper>();
	mapper.ConfigurationProvider.AssertConfigurationIsValid();
}

app.UseHttpsRedirection();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors("SpaPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapFallbackToFile("index.html");

app.Run();

public partial class Program;
