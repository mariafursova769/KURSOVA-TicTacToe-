using System.Collections.Generic;

namespace TicTacToe.Repository.Base
{
    public interface IUserRepository
    {
        void Add(User user);
        User GetByUsername(string username);
        List<User> GetAll();
        void Update(User user);
    }
}
