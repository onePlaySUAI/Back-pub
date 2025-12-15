using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using OnePlay.Infrastructure.Option;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Infrastructure.Configurators
{
    public class JwtBearerOptionsConfigurator : IConfigureNamedOptions<JwtBearerOptions>
    {
        private readonly IOptionsMonitor<AuthOptions> _authOptions;
        private readonly string cookieName;
        private readonly string cert;

        public JwtBearerOptionsConfigurator(IOptionsMonitor<AuthOptions> authOptions, IConfiguration _config)
        {
            _authOptions = authOptions;
            cookieName = _config.GetValue<string>("CookieName");
            cert = _config.GetValue<string>("SecretCert");
        }

        public void Configure(string name, JwtBearerOptions options)
        {
            var auth = _authOptions.CurrentValue;

            options.TokenValidationParameters = new TokenValidationParameters
            {
                RoleClaimType = ClaimTypes.Role,
                NameClaimType = ClaimTypes.Name,
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = auth.Issuer,
                ValidAudience = auth.Audience,
                IssuerSigningKey = auth.GetSymmetricSecurityKey()
            };
            
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var token = context.Request.Cookies[cookieName];
                    if (!string.IsNullOrEmpty(token))
                    {
                        context.Token = token;
                    }
                    var _cert = context.Request.Headers["X-App-Cert"];
                    if (_cert != cert)
                    {
                        context.Response.StatusCode = 476;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsync("{\"code\":476,\"message\":\"Bad Cert\"}");
                    }
                    return Task.CompletedTask;
                   
                },
                OnAuthenticationFailed = context =>
                {
                    // Игнорируем ошибки аутентификации, если эндпоинт не требует авторизации
                    var endpoint = context.HttpContext.GetEndpoint();
                    var authorizeData = endpoint?.Metadata.GetMetadata<IAuthorizeData>();
                    
                    if (authorizeData == null)
                    {
                        // Нет требования авторизации - игнорируем ошибку
                        context.NoResult();
                        return Task.CompletedTask;
                    }

                    if (context.Exception is SecurityTokenExpiredException)
                    {
                        context.Response.StatusCode = 467;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsync("{\"code\":467,\"message\":\"Token expired\"}");
                    }
                    else
                    {
                        context.Response.StatusCode = 401;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsync("{\"code\":401,\"message\":\"Invalid token\"}");
                    }
                },
                OnChallenge = context =>
                {
                    var endpoint = context.HttpContext.GetEndpoint();
                    var authorizeData = endpoint?.Metadata.GetMetadata<IAuthorizeData>();

                    if (authorizeData == null)
                    {
                        // Нет требования авторизации - не вызываем challenge
                        context.HandleResponse();
                        return Task.CompletedTask;
                    }

                    context.HandleResponse();

                    if (!context.Response.HasStarted)
                    {
                        context.Response.StatusCode = 401;
                        context.Response.ContentType = "application/json";
                        return context.Response.WriteAsync("{\"code\":401,\"message\":\"Unauthorized\"}");
                    }

                    return Task.CompletedTask;
                }
            };
        }

        public void Configure(JwtBearerOptions options) => Configure(Options.DefaultName, options);
    }
}
