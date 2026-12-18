using BookTracker.Data;
using BookTracker.Exceptions;
using BookTracker.Services.External;
using BookTracker.Services.Internal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

//CORS
var origin = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? throw new InvalidOperationException("CORS Origin not found");
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins(origin)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

//Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//Identity and Auth
builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

//Controllers and Json
builder.Services.AddControllers()
    .AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});
builder.Services.AddOpenApi();

//External Services
builder.Services.AddOptions<IsbnApiOptions>()
    .Bind(builder.Configuration.GetSection(IsbnApiOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddHttpClient<IIsbnService, IsbnService>((serviceProvider, client) =>
{
    var config = serviceProvider.GetRequiredService<IOptions<IsbnApiOptions>>().Value;
    client.BaseAddress = new Uri(config?.BaseUrl);
    client.DefaultRequestHeaders.Add("Authorization", config?.ApiKey);
    client.DefaultRequestHeaders.Add("Accept", "application/json");
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("isbndb", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 20,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});



//App Services
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<ISettingsService, SettingsService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddHttpContextAccessor();

//Exception Handler
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("AllowAngularDev");
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapGroup("/api/auth")
    .MapIdentityApi<IdentityUser>()
    .AddEndpointFilter(async (context, next) =>
    {
        var path = context.HttpContext.Request.Path.Value ?? "";
        if (path.EndsWith("/register", StringComparison.OrdinalIgnoreCase) ||
            path.EndsWith("/login", StringComparison.OrdinalIgnoreCase) ||
            path.EndsWith("/refresh", StringComparison.OrdinalIgnoreCase))
        {
            return Results.NotFound();
        }
        return await next(context);
    });
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();
app.Run();
