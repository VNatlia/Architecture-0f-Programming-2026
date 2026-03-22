using System;
using System.Collections.Generic;
using System.Linq;
using LogicSimulationGame.Enums;
using LogicSimulationGame.Logic.Interfaces;
using LogicSimulationGame.Logic.Services;
using LogicSimulationGame.Models;


namespace Presentation
{
    class Program
    {
        static readonly GameInstalledService _installer = new GameInstalledService();
        static readonly GameLauncher _launcher = new GameLauncher();
        static readonly SaveSystemService _saveManager = new SaveSystemService();
        static readonly MultiplayerService _multiplayer = new MultiplayerService();
        static readonly StreamingService _streaming = new StreamingService();

        static Player _user;
        static HardwareRequirement _currentDeviceSpecs;
        static Platform _currentPlatform;
        static double _diskSpace = 1000.0; 

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            SetupEnvironment();

            var gamesLibrary = InitializeLibrary();

            _user = new Player("Gamer");

            foreach (var game in gamesLibrary)
            {
                game.OnStateChanged += (msg) => PrintColor($"[EVENT]: {msg}", ConsoleColor.Yellow);
            }

            bool exit = false;
            while (!exit)
            {
                DrawHeader();
                Console.WriteLine("1. Увійти в акаунт");
                Console.WriteLine("2. Вийти з акаунту");
                Console.WriteLine("3. Обрати гру (Бібліотека)");
                Console.WriteLine("0. Вихід");
                Console.Write("\nВаш вибір: ");

                switch (Console.ReadLine())
                {
                    case "1": Console.WriteLine (_user.LogIn("password123")); break;
                    case "2": _user.LogOut(); break;
                    case "3": OpenGameMenu(gamesLibrary); break;
                    case "0": exit = true; break;
                    default: PrintColor("Невірний вибір.", ConsoleColor.Red); break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();
                }
            }
        }

        static void OpenGameMenu(List<Game> games)
        {
            Console.Clear();
            Console.WriteLine("БІБЛІОТЕКА ІГОР");
            for (int i = 0; i < games.Count; i++)
            {
                var g = games[i];

                string statusString = g.State switch
                {
                    GameState.Running => "[ЗАПУЩЕНО]",
                    GameState.Installed => "[ВСТАНОВЛЕНО]",
                    GameState.Uninstalled => "[НЕ ВСТАНОВЛЕНО]",
                    _ => "[?]"
                };

                Console.WriteLine($"{i + 1}. {g.Title} — {statusString}");
            }
            Console.WriteLine("0. Назад");
            Console.Write("\nОберіть номер гри: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= games.Count)
            {
                var selectedGame = games[index - 1];
                InteractWithGame(selectedGame);
            }
        }
        static void InteractWithGame(Game game)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine($" КЕРУВАННЯ: {game.Title}");
                Console.ResetColor();
                Console.WriteLine($"Стан: {game.State}");
                Console.WriteLine($"Платформа: {_currentPlatform}");
                Console.WriteLine($"Місце на диску: {_diskSpace} GB");
              
                if (game.State == GameState.Uninstalled)
                {
                    Console.WriteLine("1. Інсталювати");
                }
                else
                {
                    if (game.State != GameState.Running)
                        Console.WriteLine("2. Запустити гру");
                    else
                        Console.WriteLine("3. Зупинити гру");

                    Console.WriteLine("4. Видалити гру");

                    if (game.State == GameState.Running)
                    {
                        Console.WriteLine("5. Зберегти прогрес");
                        Console.WriteLine("6. Завантажити прогрес");

                        if (game is IMultiplayer)
                            Console.WriteLine("7. [RPG] Підключити контролери (Мультиплеєр)");

                        if (game is IStreamable && _currentPlatform == Platform.Mobile)
                            Console.WriteLine("8. [Mobile] Транслювати на TV");
                    }
                }
                Console.WriteLine("0. Назад");

                Console.Write("\nДія: ");
                try
                {
                    string choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            _installer.InstallGame(game, _diskSpace);
                            if (game.State == GameState.Installed) _diskSpace -= game.MinRequirements.HDD;
                            break;

                        case "2":
                            _launcher.Launch(game, _user, _currentDeviceSpecs, _currentPlatform);
                            break;

                        case "3":
                            _launcher.Stop(game);
                            break;

                        case "4":
                            _installer.UninstallGame(game);
                            _diskSpace += game.MinRequirements.HDD;
                            break;

                        case "5": Console.WriteLine (_saveManager.SaveGame(game)); break;
                        case "6": Console.WriteLine (_saveManager.LoadGame(game)); break;

                        case "7":
                            Console.Write("Кількість контролерів: ");
                            int count = int.Parse(Console.ReadLine() ?? "0");
                            _multiplayer.EnableMultiplayer(game, count);
                            break;

                        case "8":
                            Console.WriteLine(_streaming.StartStream(game, _currentPlatform, "Samsung"));
                            break;
                        case "0": back = true; break;
                        default: PrintColor("Невідома команда", ConsoleColor.Red); break;
                    }
                }
                catch (Exception exception)
                {
                    PrintColor($"Помилка: {exception.Message}", ConsoleColor.Red);
                    Console.ReadKey();
                }
            }
        }

        static void SetupEnvironment()
        {
            Console.WriteLine("Оберіть ваш пристрій:");
            Console.WriteLine("1. Ігровий PC (Windows)");
            Console.WriteLine("2. Мобільний телефон (Android)");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                _currentPlatform = Platform.Desktop;
                _currentDeviceSpecs = new HardwareRequirement(8f, 16, 1000);
            } 
            else
            {
                _currentPlatform = Platform.Mobile;
                _currentDeviceSpecs = new HardwareRequirement(4f, 4, 128);
                _diskSpace = 128;
            }
        }

        static List<Game> InitializeLibrary()
        {
            return new List<Game>
            {
                new Strategy("Civilization VII", new HardwareRequirement(4f, 8, 50)),
                
                new RPG("Baldur's Gate 3", new HardwareRequirement(6f, 12, 150)),
                
                new Adventure("Genshin Impact", new HardwareRequirement(2f, 4, 20))
            };
        }

        static void DrawHeader()
        {
            Console.Clear();
            Console.WriteLine($"GAME SIMULATOR");
            Console.WriteLine($"User: {(_user.IsLoggedIn ? _user.Nickname : "Guest")}");
            Console.WriteLine($"Device: {_currentPlatform} | RAM: {_currentDeviceSpecs.RAM}GB");

            var activeGame = ProcessManager.Instance.CurrentGame;
            if (activeGame != null)
                PrintColor($"[Запущено]: {activeGame.Title}", ConsoleColor.Green);
            else
                Console.WriteLine("[Запущено]: Немає активних ігор");

           
        }

        static void PrintColor(string msg, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(msg);
            Console.ResetColor();
        }
    }
}