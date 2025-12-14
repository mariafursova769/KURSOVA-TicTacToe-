using System.Collections.Generic;
using TicTacToe.Service.Views;

namespace TicTacToe.Service.Base
{
    public interface IGameHistoryService
    {
        void AddGame(int userId, string result);
        List<GameHistoryDTO> GetHistory(int userId);
    }
}
