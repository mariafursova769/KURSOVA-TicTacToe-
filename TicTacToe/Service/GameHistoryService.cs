using System.Collections.Generic;
using System.Linq;
using TicTacToe.Repository;
using TicTacToe.Repository.Base;
using TicTacToe.Service.Base;
using TicTacToe.Service.Mappers;
using TicTacToe.Service.Views;

namespace TicTacToe.Service
{
    public class GameHistoryService : IGameHistoryService
    {
        private readonly IGameHistoryRepository _historyRepository;

        public GameHistoryService(IGameHistoryRepository historyRepository)
        {
            _historyRepository = historyRepository;
        }

        public void AddGame(int userId, string result)
        {
            var history = new GameHistory
            {
                UserId = userId,
                Result = result
            };

            _historyRepository.Add(history);
        }

        public List<GameHistoryDTO> GetHistory(int userId)
        {
            return _historyRepository
                .GetByUserId(userId)
                .Select(GameHistoryMapper.ToDTO)
                .ToList();
        }
    }
}
