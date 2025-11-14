using Microsoft.EntityFrameworkCore;
using MatrixAuthority.API.Data;
using MatrixAuthority.API.Services;

namespace MatrixAuthority.API
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            // Database configuration
            var connectionString = Configuration.GetConnectionString("DefaultConnection") ??
                                  "Server=localhost;Database=approval;User Id=root;Password=;";
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseMySql(connectionString,
                    new MySqlServerVersion(new Version(8, 0, 21)),
                    mySqlOptions => mySqlOptions
                        .EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorNumbersToAdd: null)
                        .CommandTimeout(120)));

            // Add custom services
            services.AddScoped<IApprovalService, ApprovalService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITemplateService, TemplateService>();
            services.AddScoped<IApplicationService, ApplicationService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IWebhookService, WebhookService>();

            // BPM Services
            services.AddScoped<IRuleEngineService, RuleEngineService>();
            services.AddScoped<IBpmService, BpmService>();
            services.AddScoped<ITaskService, TaskService>();

            // Notification Services
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IEmailService, EmailService>();

            // Add SignalR for real-time notifications
            services.AddSignalR();

            // Add HttpClient for webhooks
            services.AddHttpClient();

            // Add CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    builder =>
                    {
                        builder.AllowAnyOrigin()
                               .AllowAnyMethod()
                               .AllowAnyHeader();
                    });
            });

            // Add authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = "JwtBearer";
                options.DefaultChallengeScheme = "JwtBearer";
            }).AddJwtBearer("JwtBearer", options =>
            {
                options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(Configuration["Jwt:Key"] ?? "default_secret_key")),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                };
            });

            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
                });
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
        }

        public void Configure(WebApplication app, IWebHostEnvironment env)
        {
            // Auto-create database and tables on startup
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Startup>>();

                try
                {
                    // Ensure database is created (will create if not exists)
                    logger.LogInformation("🔧 Checking database...");
                    context.Database.EnsureCreated();
                    logger.LogInformation("✅ Database is ready!");

                    // Seed initial data (users, roles, groups, etc.)
                    logger.LogInformation("🌱 Seeding initial data...");
                    var seeder = new DatabaseSeeder(context);
                    seeder.SeedAsync().Wait();
                    logger.LogInformation("✅ Initial data seeded successfully!");

                    logger.LogInformation("🚀 Matrix Authority BPM is ready!");
                    logger.LogInformation("📝 Default login - Username: admin, Password: admin123");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "❌ An error occurred while setting up the database.");
                    throw; // Re-throw to prevent app from starting with broken database
                }
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Only use HTTPS redirection in production
            // Comment out for local development to avoid warnings
            // app.UseHttpsRedirection();

            app.UseCors("AllowAll");
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            // Map SignalR Hub
            app.MapHub<MatrixAuthority.API.Hubs.NotificationHub>("/hubs/notifications");
        }
    }
}