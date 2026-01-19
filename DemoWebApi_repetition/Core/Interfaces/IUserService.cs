using DemoWebApi_repetition.Data.Entities;

namespace DemoWebApi_repetition.Core.Interfaces
{
    public interface IUserService
    {
        List<User> GetUsers();
    }
}
