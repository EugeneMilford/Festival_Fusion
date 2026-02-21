using FestivalFusion.API.Models.Domain;

namespace FestivalFusion.API.Repositories.Interface
{
    public interface ITokenRepository
    {
        string CreateJwtToken(ApplicationUser user, List<string> roles);
    }
}
