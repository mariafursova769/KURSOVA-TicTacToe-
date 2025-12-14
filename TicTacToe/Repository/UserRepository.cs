using System.Collections.Generic;
using System.Linq;
using TicTacToe.Repository.Base;

namespace TicTacToe.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly DbContext _context;

        public UserRepository(DbContext context)
        {
            _context = context;
        }

        public void Add(User user)
        {
            user.Id = _context.Users.Count + 1;
            _context.Users.Add(user);
        }

        public User GetByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username);
        }

        public List<User> GetAll()
        {
            return _context.Users;
        }

        public void Update(User user)
        {
            
        }
    }
}
