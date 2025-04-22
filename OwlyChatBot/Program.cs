using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using OwlyChatBot.Services;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Register IHttpContextAccessor before other services
builder.Services.AddHttpContextAccessor();

// Add authentication services
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme)
.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
{
    // Your OpenID Connect configuration (e.g., AWS Cognito setup)
    string authority = Environment.GetEnvironmentVariable("AUTH_OIDC_AUTHORITY");
    string clientId = Environment.GetEnvironmentVariable("AUTH_OIDC_CLIENT_ID");
    string clientSecret = Environment.GetEnvironmentVariable("AUTH_OIDC_CLIENT_SECRET");

    options.Authority = authority;
    options.ClientId = clientId;
    options.ClientSecret = clientSecret;
    options.ResponseType = "code";
    options.CallbackPath = "/signin-oidc";  // Ensure this matches AWS Cognito callback
    options.SaveTokens = true;
    options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.ClaimActions.MapUniqueJsonKey("custom:Admin", "custom:Admin");

    // Add the necessary scopes
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = authority,
        ValidateAudience = true,
        ValidAudience = clientId,
        ValidateLifetime = true
    };
});


// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
builder.Services.AddSignalR();
builder.Services.AddAuthorization();
builder.Services.AddHttpClient<DashboardAPIClient>();
builder.Services.AddSingleton<OwlyChatBot.Models.DBConnect>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Register signalr hub
app.MapHub<ChatHub>("/chathub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
