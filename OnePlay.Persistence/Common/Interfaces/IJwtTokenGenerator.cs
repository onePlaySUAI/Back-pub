using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using OnePlay.Domain.Models.Auth;


namespace OnePlay.Application.Common.Interfaces
{
    public interface IJwtTokenGenerator
    {
        string GenerateJwtToken(User user);
        string GenerateRefreshToken();
    }
}
