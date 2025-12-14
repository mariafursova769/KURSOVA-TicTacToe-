using System.Collections.Generic;

namespace TicTacToe.Repository
{
    public class DbContext
    {
        public List<User> Users { get; set; }
        public List<GameHistory> GameHistories { get; set; }

        public DbContext()
        {
            Users = new List<User>();
            GameHistories = new List<GameHistory>();
        }
    }
}
