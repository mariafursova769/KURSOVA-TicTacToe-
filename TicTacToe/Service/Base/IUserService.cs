using TicTacToe.Service.Views;

namespace TicTacToe.Service.Base
{
    public interface IUserService
    {
        UserDTO Register(string username, string password);
        UserDTO Login(string username, string password);
        void UpdateRating(int userId, int ratingChange);
    }
}
