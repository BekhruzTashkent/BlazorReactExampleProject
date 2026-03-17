using SameSiteMode = Microsoft.AspNetCore.Http.SameSiteMode;

public static class AuthenticationService
{
    public static IServiceCollection AddAuth(this IServiceCollection services, IWebHostEnvironment env, ConfigurationManager configuration)
    {
        services.AddAuthentication(options =>
        {
            options.DefaultScheme = "oidc";
            options.DefaultChallengeScheme = "oidc";
        })
        .AddJwtBearer("Bearer", options =>
            {
                options.Authority = configuration.GetValue<string>("Identity:Url");
                options.Audience = configuration.GetValue<string>("Identity:Audience"); ;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ClockSkew = TimeSpan.Zero,
                    ValidateAudience = false,
                    ValidateActor = true
                };
            })

        .AddCookie("Cookies", options =>
        {
            options.LoginPath = "/signIn";
            options.LogoutPath = "/signOut";
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.Cookie.SecurePolicy = CookieSecurePolicy.None;
        })

       .AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, (options) =>
       {
           options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
           options.SignOutScheme = OpenIdConnectDefaults.AuthenticationScheme;

           options.Authority = configuration.GetValue<string>("Identity:Url");
           options.ClientId = configuration.GetValue<string>("Identity:ClientId");
           options.ClientSecret = configuration.GetValue<string>("Identity:ClientSecret");
           options.PushedAuthorizationBehavior = PushedAuthorizationBehavior.Disable;
           options.ResponseType = "code";
           options.NonceCookie.SecurePolicy = CookieSecurePolicy.Always;
           options.CorrelationCookie.SecurePolicy = CookieSecurePolicy.Always;
           options.GetClaimsFromUserInfoEndpoint = true;
           options.MapInboundClaims = true;
           options.ResponseMode = "query";

           foreach (var scope in configuration.GetSection("Identity:Scopes").Get<string[]>() ?? Array.Empty<string>())
           {
               options.Scope.Add(scope);
           }

           options.TokenValidationParameters.RoleClaimType = "role";

           options.SaveTokens = true;
           options.SignInScheme = "Cookies";
           options.Events = new OpenIdConnectEvents
           {
               OnAccessDenied = context =>
               {
                   context.HandleResponse();
                   context.Response.Redirect("/");
                   return Task.CompletedTask;
               }
           };

       })
       .AddPolicyScheme("oidc", "oidc", options =>
                options.ForwardDefaultSelector = context =>
                {
                    string? authorization = context.Request.Headers?[HeaderNames.Authorization];
                    if (string.IsNullOrEmpty(authorization) || !authorization.StartsWith("Bearer "))
                        return "OpenIdConnect";
                    var token = authorization["Bearer ".Length..].Trim();
                    var jwtHandler = new JwtSecurityTokenHandler();

                    return jwtHandler.CanReadToken(token) && jwtHandler.ReadJwtToken(token).Issuer
                        .Equals(configuration.GetValue<string>("Identity:Url"))
                        ? "Bearer"
                        : "Bearer";
                }
            );
        ;
        return services;
    }
}
