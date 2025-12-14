using System.Collections.Generic;
using System.Linq;
using TicTacToe.Repository.Base;

namespace TicTacToe.Repository
{
    public class GameHistoryRepository : IGameHistoryRepository
    {
        private readonly DbContext _context;

        public GameHistoryRepository(DbContext context)
        {
            _context = context;
        }

        public void Add(GameHistory history)
        {
            history.Id = _context.GameHistories.Count + 1;
            _context.GameHistories.Add(history);
        }

        public List<GameHistory> GetByUserId(int userId)
        {
            return _context.GameHistories
                .Where(h => h.UserId == userId)
                .ToList();
        }
    }
}
