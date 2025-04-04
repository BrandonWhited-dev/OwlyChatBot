using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;
using OwlyChatBot.Services;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add authentication services
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = OpenIdConnectDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = OpenIdConnectDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme) // 🔹 Add Cookie authentication
.AddOpenIdConnect(OpenIdConnectDefaults.AuthenticationScheme, options =>
{

    string authority = Environment.GetEnvironmentVariable("AUTH_OIDC_AUTHORITY");
    string clientId = Environment.GetEnvironmentVariable("AUTH_OIDC_CLIENT_ID");
    string clientSecret = Environment.GetEnvironmentVariable("AUTH_OIDC_CLIENT_SECRET");


    options.Authority = authority;

    options.ClientId = clientId;
    options.ClientSecret = clientSecret;
    options.ResponseType = "code";
    options.CallbackPath = "/signin-oidc";  // Ensure this matches AWS Cognito
    options.SaveTokens = true;
    options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme; // Ensure SignInScheme is set properly

    // Add the necessary scopes
    options.Scope.Add("openid");   // Required for OpenID Connect
    options.Scope.Add("profile");  // Optional: Request basic profile information
    options.Scope.Add("email");    // Optional: Request email information from user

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

//regester signalr hub
app.MapHub<ChatHub>("/chathub");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
