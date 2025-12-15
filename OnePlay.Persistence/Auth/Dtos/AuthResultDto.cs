using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnePlay.Application.Auth.Dtos
{
    public class AuthResultDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string token { get; set; }
        public string refreshToken { get; set; }
    }
}
