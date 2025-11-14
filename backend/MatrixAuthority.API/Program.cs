using MatrixAuthority.API;

var builder = WebApplication.CreateBuilder();

// Create startup instance to configure services
var startup = new Startup(builder.Configuration);

// Add services configured in Startup
startup.ConfigureServices(builder.Services);

var app = builder.Build();

// Configure the application pipeline using Startup
startup.Configure(app, app.Environment);

app.Run();