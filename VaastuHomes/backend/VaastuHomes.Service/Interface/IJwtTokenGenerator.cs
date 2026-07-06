using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VaastuHomes.SQLDBContext.Models;

namespace VaastuHomes.Service.Interface
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user);
    }
}
