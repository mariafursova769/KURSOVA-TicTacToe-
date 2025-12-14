using System;
using System.Text;
using TicTacToe.Repository;
using TicTacToe.Repository.Base;
using TicTacToe.Service;
using TicTacToe.Service.Base;

namespace TicTacToe
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var dbContext = new DbContext();

            IUserRepository userRepository = new UserRepository(dbContext);
            IGameHistoryRepository historyRepository = new GameHistoryRepository(dbContext);

            IUserService userService = new UserService(userRepository);
            IGameHistoryService historyService = new GameHistoryService(historyRepository);

            User currentUser = null;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Хрестики-нулики ===");
                Console.WriteLine("1. Реєстрація");
                Console.WriteLine("2. Вхід");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть дію: ");

                var input = Console.ReadLine();

                if (input == "1")
                {
                    Console.Write("Логін: ");
                    var username = Console.ReadLine();

                    Console.Write("Пароль: ");
                    var password = Console.ReadLine();

                    var userDto = userService.Register(username, password);
                    if (userDto == null)
                    {
                        Console.WriteLine("Користувач вже існує.");
                    }
                    else
                    {
                        Console.WriteLine("Реєстрація успішна.");
                    }
                }
                else if (input == "2")
                {
                    Console.Write("Логін: ");
                    var username = Console.ReadLine();

                    Console.Write("Пароль: ");
                    var password = Console.ReadLine();

                    var userDto = userService.Login(username, password);
                    if (userDto == null)
                    {
                        Console.WriteLine("Невірні дані.");
                    }
                    else
                    {
                        currentUser = userRepository.GetByUsername(username);
                        UserMenu(currentUser, userService, historyService);
                    }
                }
                else if (input == "0")
                {
                    break;
                }

                Console.WriteLine("Натисніть Enter...");
                Console.ReadLine();
            }
        }

        static void UserMenu(
            User user,
            IUserService userService,
            IGameHistoryService historyService)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"Користувач: {user.Username}");
                Console.WriteLine($"Рейтинг: {user.Rating}");
                Console.WriteLine("1. Зіграти");
                Console.WriteLine("2. Переглянути історію ігор");
                Console.WriteLine("0. Вийти");
                Console.Write("Оберіть дію: ");

                var input = Console.ReadLine();

                if (input == "1")
                {
                    var game = new TicTacToeGame();
                    var result = game.Play();


                    Console.WriteLine($"Результат гри: {result}");

                    historyService.AddGame(user.Id, result);

                    if (result == "Win")
                        userService.UpdateRating(user.Id, 1);
                    else if (result == "Lose")
                        userService.UpdateRating(user.Id, -1);

                    Console.WriteLine("Рейтинг оновлено.");
                }
                else if (input == "2")
                {
                    var history = historyService.GetHistory(user.Id);

                    Console.WriteLine("Історія ігор:");
                    foreach (var h in history)
                    {
                        Console.WriteLine($"- {h.Result}");
                    }
                }
                else if (input == "0")
                {
                    break;
                }

                Console.WriteLine("Натисніть Enter...");
                Console.ReadLine();
            }
        }
    }
}

