using TicTacToe.Repository;
using TicTacToe.Service.Views;

namespace TicTacToe.Service.Mappers
{
    public static class GameHistoryMapper
    {
        public static GameHistoryDTO ToDTO(GameHistory history)
        {
            return new GameHistoryDTO
            {
                Result = history.Result
            };
        }
    }
}
