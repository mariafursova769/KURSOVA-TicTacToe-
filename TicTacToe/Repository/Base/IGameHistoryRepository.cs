using System.Collections.Generic;

namespace TicTacToe.Repository.Base
{
    public interface IGameHistoryRepository
    {
        void Add(GameHistory history);
        List<GameHistory> GetByUserId(int userId);
    }
}
