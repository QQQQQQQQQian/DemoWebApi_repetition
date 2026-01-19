using DemoWebApi_repetition.Core.Interfaces;
using DemoWebApi_repetition.Data.Entities;
using DemoWebApi_repetition.Data.Interfaces;

namespace DemoWebApi_repetition.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepo _userRepo;

        public UserService(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }

        public List<User> GetUsers()
        {
            // Har man något form av applikationslogik kommer den att ligga här
            return _userRepo.GetUsers();
        }
    }
}
