using DemoWebApi_repetition.Data.Entities;

namespace DemoWebApi_repetition.Data.Interfaces
{
    public interface IUserRepo
    {
        List<User> GetUsers();

    }
}
