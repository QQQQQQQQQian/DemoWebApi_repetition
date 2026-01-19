using DemoWebApi_repetition.Data.Entities;
using DemoWebApi_repetition.Data.Interfaces;

namespace DemoWebApi_repetition.Data.Repos
{
    public class UserRepo : IUserRepo
    {
        public List<User> GetUsers()
        {
            //Här skall all logik som har att göra med databasen och hur den anropas ligga
            var users = new List<User>()
            {
                new User(1,"Kalle","kalla@gmail.com"),
                new User(2,"Lisa","lisa@gmail.com"),
               
            };
            return users;
        }
    }
}
