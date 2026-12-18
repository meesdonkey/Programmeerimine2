namespace KooliProjekt.Application.Infrastructure.Security
{
    public interface IUserProvider
    {
        int GetUserId();
        string GetUserName();
    }
}
