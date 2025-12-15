using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace OnePlay.Infrastructure.Auth
{
    public class JwtCookieService
    {
        private readonly string cookieName;
        public JwtCookieService(IConfiguration config)
        {
            cookieName = config.GetValue<string>("CookieName")
                    ?? throw new ArgumentException("CookieName must be configured", "CookieName");

        }

        public void setTokenToCookie(HttpContext HttpContext, string token)
        {
            HttpContext.Response.Cookies.Append(cookieName, token);
        }

        public void removeTokenFromCookie(HttpContext HttpContext)
        {
            HttpContext.Response.Cookies.Delete(cookieName);
        }
    }
}
