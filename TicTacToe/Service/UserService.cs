using TicTacToe.Repository;
using TicTacToe.Repository.Base;
using TicTacToe.Service.Base;
using TicTacToe.Service.Views;

namespace TicTacToe.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public UserDTO Register(string username, string password)
        {
            var existingUser = _userRepository.GetByUsername(username);
            if (existingUser != null)
            {
                return null;
            }

            var user = new User
            {
                Username = username,
                Password = password,
                Rating = 0
            };

            _userRepository.Add(user);

            return new UserDTO
            {
                Id = user.Id,
                Username = user.Username,
                Rating = user.Rating
            };
        }

        public UserDTO Login(string username, string password)
        {
            var user = _userRepository.GetByUsername(username);
            if (user == null || user.Password != password)
            {
                return null;
            }

            return new UserDTO
            {
                Id = user.Id,
                Username = user.Username,
                Rating = user.Rating
            };
        }

        public void UpdateRating(int userId, int ratingChange)
        {
            var user = _userRepository.GetAll().Find(u => u.Id == userId);
            if (user != null)
            {
                user.Rating += ratingChange;
                _userRepository.Update(user);
            }
        }
    }
}
