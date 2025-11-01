using Microsoft.AspNetCore.Identity;

namespace NZWalksAPI_Ver1._0.Repository
{
    public interface ITokenRepository
    {
       string  CreateJwtToken(IdentityUser user,List<string>roles);
    }
}
