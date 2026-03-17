#region Builder And Logging
var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var cfg = builder.Configuration;
var env = builder.Environment;

builder.Services.AddOpenTelemetryFeature(builder);

services.AddHttpLogging(logging =>
{
    logging.LoggingFields = HttpLoggingFields.RequestQuery | HttpLoggingFields.RequestBody | HttpLoggingFields.RequestPath;
    logging.RequestBodyLogLimit = 512;
    logging.ResponseBodyLogLimit = 512;
});

#endregion
#region DATABASE
var dbType = cfg.GetValue<string>("DatabaseProviderConfiguration:ProviderType");
services.AddDataBase<AppDbContext>(env, cfg, (DataBaseType)Enum.Parse(typeof(DataBaseType), dbType!, true));
#endregion
#region AUTH
services.AddAuth(env, cfg);
services.AddAuthorizationCore(config =>
{
    foreach (var p in builder.Configuration.GetSection("Auth:Policies").Get<List<Policy>>() ?? new List<Policy>())
    {
        config.AddPolicy(p.Name, policy => policy.RequireRole(p.Roles));
    }
});
#endregion
#region ActualLab.Fusion
ComputedState.DefaultOptions.FlowExecutionContext = true;
services.AddFusionServices();
services.AddSingleton(c => new CommandTracer(c));
#endregion
#region MudBlazor and Pages
builder.Services
    .AddControllers();
builder.Services
    .AddRazorComponents()
    .AddInteractiveServerComponents((t) =>
    {
        t.DetailedErrors = true;

    });
services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopCenter;
    config.SnackbarConfiguration.PreventDuplicates = false;
    config.SnackbarConfiguration.NewestOnTop = false;
    config.SnackbarConfiguration.ShowCloseIcon = true;
    config.SnackbarConfiguration.VisibleStateDuration = 10000;
    config.SnackbarConfiguration.HideTransitionDuration = 500;
    config.SnackbarConfiguration.ShowTransitionDuration = 500;
    config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
});
#endregion
#region swagger and compression
services.AddResponseCompression(opts =>
{
    opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
        new[] { "application/octet-stream" });
});

services.AddEndpointsApiExplorer();
services.AddSwaggerDocument();
#endregion
#region Localization
services.AddLocalization();
services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(SupportedLocales.Locales.FirstOrDefault() ?? "en-US");
    options.AddSupportedCultures(SupportedLocales.Locales);
    options.AddSupportedUICultures(SupportedLocales.Locales);
});
#endregion
#region CORS AND PROXY
services.AddCors(cors => cors.AddDefaultPolicy(
   policy => policy
       .WithOrigins("http://localhost:7100", "https://localhost:7101", "https://auth.utc.uz:44310")
   ));
services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});
#endregion
#region UI Services
services.AddBlazoredLocalStorage();
services.AddScoped<IUserPreferencesService, UserPreferencesService>();
services.AddScoped<LayoutService>();
services.AddSingleton<UserContext>();
services.AddScoped<PageHistoryState>();
services.AddScoped<UInjector>();
#endregion


#region Audit and HttpAcess
services.AddAudit(cfg);
services.AddHttpContextAccessor();
#endregion

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseOpenApi();
    app.UseSwaggerUi();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
    app.UseResponseCompression();
}

#region Loggin Proxy Socket
app.UseHttpLogging();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedProto
});

app.UseWebSockets(new WebSocketOptions()
{
    KeepAliveInterval = TimeSpan.FromSeconds(30)
});
#endregion

app.UseFusionSession();
app.UseRequestLocalization();

app.UseResponseCaching();
app.UseResponseCompression();
app.UseStaticFiles();
app.UseAntiforgery();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<FusionAuthMiddleWare>();

#region Mapping
app.MapControllers();
app.MapRpcWebSocketServer();
app
 .MapRazorComponents<App>()
 .AddAdditionalAssemblies(typeof(_discovery).Assembly)
 .AddInteractiveServerRenderMode();
app.MapAdditionalIdentityEndpoints();
#endregion

await app.InitializeDatabaseAsync();

app.Run();