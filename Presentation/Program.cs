using System;
using System.Collections.Generic;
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

        static readonly IGameFactory _gameFactory = new GameFactory();
        static readonly GameObserver _observer = new GameObserver();
        static readonly GameObserverManager _observerManager = new GameObserverManager();

        static Player _user = null!;
        static HardwareRequirement _currentDeviceSpecs = null!;
        static Platform _currentPlatform;
        static OperatingSystemType _currentOS;
        static double _diskSpace;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            SetupEnvironment();

            _user = new Player("Gamer");

            List<Game> gamesLibrary = InitializeLibrary();

            foreach (Game game in gamesLibrary)
            {
                _user.AddGameToLibrary(game);
                _observerManager.Subscribe(game, _observer);
            }

            MainMenu(gamesLibrary);

            foreach (Game game in gamesLibrary)
            {
                _observerManager.Unsubscribe(game, _observer);
            }
        }

        static void MainMenu(List<Game> gamesLibrary)
        {
            bool exit = false;

            while (!exit)
            {
                PrintMainMenu();

                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.WriteLine();
                        LoginAction();
                        Console.WriteLine();
                        break;

                    case "2":
                        Console.WriteLine();
                        LogoutAction();
                        Console.WriteLine();
                        break;

                    case "3":
                        if (!_user.IsLoggedIn)
                        {
                            Console.WriteLine();
                            WriteLineColor("Користувач ще не увійшов", ConsoleColor.Red);
                            Console.WriteLine();
                            
                        }
                            else
                        {
                            Console.WriteLine();
                            OpenGameLibraryMenu(gamesLibrary);
                            Console.WriteLine();
                        }
                        
                        break;

                    case "4":
                        Console.WriteLine();
                        ShowDeviceInfo();
                        Console.WriteLine();
                        break;

                    case "0":
                        exit = true;
                        WriteLineColor("Завершення програми.", ConsoleColor.DarkYellow);
                        break;

                    default:
                        Console.WriteLine();
                        WriteLineColor("Помилка: невірний пункт меню.", ConsoleColor.Red);
                        Console.WriteLine();
                        break;
                }

                Console.WriteLine();
            }
        }

        static void LoginAction()
        {
            string result = _user.LogIn("123");

            if (_user.IsLoggedIn)
                WriteLineColor(result, ConsoleColor.Green);
            else
                WriteLineColor(result, ConsoleColor.Red);
        }

        static void LogoutAction()
        {
            if (!_user.IsLoggedIn)
            {
                WriteLineColor("Користувач ще не увійшов в акаунт", ConsoleColor.Red);
                return;
            }

            _user.LogOut();
            WriteLineColor("Ви вийшли з акаунту", ConsoleColor.Red);
        }

        static void OpenGameLibraryMenu(List<Game> games)
        {
            bool back = false;

            while (!back)
            {
                PrintLibraryMenu(games);

                Console.Write("Оберіть гру: ");
                string input = Console.ReadLine() ?? "";

                if (input == "0")
                {
                    back = true;
                    Console.WriteLine("Повернення до головного меню.");
                }
                else if (int.TryParse(input, out int index) && index >= 1 && index <= games.Count)
                {
                    Console.WriteLine();
                    Game selectedGame = games[index - 1];
                    OpenSingleGameMenu(selectedGame);
                }
                else
                {
                    WriteLineColor("Помилка: невірний номер гри.", ConsoleColor.Red);
                }

                Console.WriteLine();
            }
        }

        static void OpenSingleGameMenu(Game game)
        {
            bool back = false;

            while (!back)
            {
                PrintSingleGameMenu(game);

                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine() ?? "";

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine();
                            InstallGameAction(game);
                            Console.WriteLine();
                            break;

                        case "2":
                            Console.WriteLine();
                            LaunchGameAction(game);
                            Console.WriteLine();
                            break;

                        case "3":
                            Console.WriteLine();
                            StopGameAction(game);
                            Console.WriteLine();
                            break;

                        case "4":
                            Console.WriteLine();
                            UninstallGameAction(game);
                            Console.WriteLine();
                            break;

                        case "5":
                            Console.WriteLine();
                            SaveGameAction(game);
                            Console.WriteLine();
                            break;

                        case "6":
                            Console.WriteLine();
                            LoadGameAction(game);
                            Console.WriteLine();
                            break;

                        case "7":
                            if (game is IMultiplayer)
                                MultiplayerAction(game);
                            else
                                Console.WriteLine();
                                WriteLineColor("Ця гра не підтримує мультиплеєр.", ConsoleColor.Red);
                                Console.WriteLine();
                            break;

                        case "8":
                            if (game is IStreamable && _currentPlatform == Platform.Mobile)
                                StreamAction(game);
                            else
                                Console.WriteLine();
                                WriteLineColor("Трансляція недоступна для цієї гри або платформи.", ConsoleColor.Red);
                                Console.WriteLine();
                            break;

                        case "9":
                            Console.WriteLine();
                            ShowDetailedGameInfo(game);
                            Console.WriteLine();
                            break;

                        case "0":
                            back = true;
                            Console.WriteLine($"Вихід з меню гри {game.Title}.");
                            break;

                        default:
                            WriteLineColor("Помилка: невірний пункт меню.", ConsoleColor.Red);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    WriteLineColor($"Помилка: {ex.Message}", ConsoleColor.Red);
                }

                Console.WriteLine();
            }
        }

        static void InstallGameAction(Game game)
        {
            if (game.State != GameState.Uninstalled)
            {
                WriteLineColor("Гра вже встановлена або вже запущена.", ConsoleColor.Yellow);
                return;
            }

            _installer.InstallGame(game, _diskSpace);

            if (game.State == GameState.Installed)
            {
                _diskSpace -= game.MinRequirements.HDD;
                WriteLineColor("Гру успішно встановлено.", ConsoleColor.Green);
            }
        }

        static void LaunchGameAction(Game game)
        {
            _launcher.Launch(game, _user, _currentDeviceSpecs, _currentPlatform);
            WriteLineColor("Гру успішно запущено.", ConsoleColor.Green);
        }

        static void StopGameAction(Game game)
        {
            if (game.State != GameState.Running)
            {
                WriteLineColor("Гра зараз не запущена.", ConsoleColor.Yellow);
                return;
            }

            _launcher.Stop(game);
            WriteLineColor("Гру зупинено.", ConsoleColor.Green);
        }

        static void UninstallGameAction(Game game)
        {
            if (game.State == GameState.Running)
            {
                WriteLineColor("Не можна видалити гру, поки вона запущена.", ConsoleColor.Red);
                return;
            }

            if (game.State == GameState.Uninstalled)
            {
                WriteLineColor("Гра вже видалена.", ConsoleColor.Yellow);
                return;
            }

            _installer.UninstallGame(game);
            _diskSpace += game.MinRequirements.HDD;
            WriteLineColor("Гру видалено.", ConsoleColor.Green);
        }

        static void SaveGameAction(Game game)
        {
            string result = _saveManager.SaveGame(game);
            WriteLineColor(result, ConsoleColor.Green);
        }

        static void LoadGameAction(Game game)
        {
            string result = _saveManager.LoadGame(game);
            WriteLineColor(result, ConsoleColor.Green);
        }

        static void MultiplayerAction(Game game)
        {
            Console.WriteLine();
            Console.Write("Введіть кількість підключених контролерів: ");
            string input = Console.ReadLine() ?? "0";

            if (!int.TryParse(input, out int count))
            {
                WriteLineColor("Помилка: потрібно ввести число.", ConsoleColor.Red);
                return;
            }

            _multiplayer.EnableMultiplayer(game, count);
            WriteLineColor("Мультиплеєр активовано.", ConsoleColor.Green);
        }

        static void StreamAction(Game game)
        {
            Console.WriteLine();
            Console.Write("Введіть назву або IP пристрою для трансляції: ");
            string target = Console.ReadLine() ?? "";

            string result = _streaming.StartStream(game, _currentPlatform, target);
            WriteLineColor(result, ConsoleColor.Green);
        }

        static void SetupEnvironment()
        {
            while (true)
            {
                Console.WriteLine("\tНАЛАШТУВАННЯ СЕРЕДОВИЩА");
                Console.WriteLine("1. Windows PC");
                Console.WriteLine("2. Мобільний телефон");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine() ?? "";
                Console.WriteLine();

                if (choice == "1")
                {
                    _currentPlatform = Platform.Desktop;
                    _currentOS = OperatingSystemType.Windows;
                    _currentDeviceSpecs = new HardwareRequirement(8f, 16, 1000);
                    _diskSpace = 1000;
                    Console.WriteLine("Обрано пристрій: Windows PC");
                    Console.WriteLine();
                    break;
                }
                else if (choice == "2")
                {
                    _currentPlatform = Platform.Mobile;
                    _currentOS = OperatingSystemType.Android;
                    _currentDeviceSpecs = new HardwareRequirement(4f, 4, 128);
                    _diskSpace = 128;
                    Console.WriteLine("Обрано пристрій: Мобільний телефон");
                    Console.WriteLine();
                    break;
                }
                else
                {
                    WriteLineColor("Помилка: невірний вибір пристрою.", ConsoleColor.Red);
                    Console.WriteLine();
                }
            }
        }

        static List<Game> InitializeLibrary()
        {
            return new List<Game>
            {
                _gameFactory.CreateGame(GameGenre.Strategy, "Civilization VII", new HardwareRequirement(4f, 8, 50)),
                _gameFactory.CreateGame(GameGenre.RPG, "Baldur's Gate 3", new HardwareRequirement(6f, 12, 150)),
                _gameFactory.CreateGame(GameGenre.Adventure, "Genshin Impact", new HardwareRequirement(2f, 4, 20))
            };
        }

        static void PrintMainMenu()
        {

            Console.WriteLine("\t\tGAME SIMULATOR");

            Console.WriteLine($"Користувач: {(_user.IsLoggedIn ? _user.Nickname : "Гість")}");
            Console.WriteLine($"Платформа: {_currentPlatform}");
            Console.WriteLine($"Операційна система: {_currentOS}");
            Console.WriteLine($"RAM: {_currentDeviceSpecs.RAM} GB");
            Console.WriteLine($"CPU: {_currentDeviceSpecs.CPU}");
            Console.WriteLine($"Вільне місце: {_diskSpace} GB");

            Game activeGame = ProcessManager.Instance.CurrentGame;
            Console.WriteLine($"Активна гра: {(activeGame != null ? activeGame.Title : "немає")}");

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("1. Увійти в акаунт");
            Console.WriteLine("2. Вийти з акаунту");
            Console.WriteLine("3. Переглянути бібліотеку ігор");
            Console.WriteLine("4. Інформація про пристрій");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("--------------------------------------------------\n");
        }

        static void PrintLibraryMenu(List<Game> games)
        {
            Console.WriteLine("\t\tБІБЛІОТЕКА ІГОР");
            for (int i = 0; i < games.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {games[i].Title} | Стан: {GetGameStateText(games[i].State)}");
            }
            Console.WriteLine("0. Назад");
            Console.WriteLine("--------------------------------------------------");
        }

        static void PrintSingleGameMenu(Game game)
        {
            Console.WriteLine($"\t\t{game.Title}");
            Console.WriteLine($"Стан: {GetGameStateText(game.State)}");
            Console.WriteLine($"Мінімальний CPU: {game.MinRequirements.CPU}");
            Console.WriteLine($"Мінімальна RAM: {game.MinRequirements.RAM} GB");
            Console.WriteLine($"Потрібно місця на диску: {game.MinRequirements.HDD} GB");
            Console.WriteLine($"Збереження існує: {(game.IsSaveFile ? "Так" : "Ні")}");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("1. Інсталювати гру");
            Console.WriteLine("2. Запустити гру");
            Console.WriteLine("3. Зупинити гру");
            Console.WriteLine("4. Видалити гру");
            Console.WriteLine("5. Зберегти прогрес");
            Console.WriteLine("6. Завантажити прогрес");

            if (game is IMultiplayer)
                Console.WriteLine("7. Увімкнути мультиплеєр");

            if (game is IStreamable && _currentPlatform == Platform.Mobile)
                Console.WriteLine("8. Транслювати на інший пристрій");

            Console.WriteLine("9. Показати детальну інформацію про гру");
            Console.WriteLine("0. Назад");
            Console.WriteLine("--------------------------------------------------");
        }

        static void ShowDeviceInfo()
        {
            Console.WriteLine("\t\tІНФОРМАЦІЯ ПРО ПРИСТРІЙ");
            Console.WriteLine($"Платформа: {_currentPlatform}");
            Console.WriteLine($"Операційна система: {_currentOS}");
            Console.WriteLine($"CPU: {_currentDeviceSpecs.CPU}");
            Console.WriteLine($"RAM: {_currentDeviceSpecs.RAM} GB");
            Console.WriteLine($"Диск: {_currentDeviceSpecs.HDD} GB");
            Console.WriteLine($"Вільне місце: {_diskSpace} GB");
        }

        static void ShowDetailedGameInfo(Game game)
        {
            Console.WriteLine("\t\tДЕТАЛЬНА ІНФОРМАЦІЯ ПРО ГРУ");
            Console.WriteLine($"Назва гри: {game.Title}");
            Console.WriteLine($"Поточний стан: {GetGameStateText(game.State)}");
            Console.WriteLine($"Підтримка Desktop: {(game.IsPlatformSupported(Platform.Desktop) ? "Так" : "Ні")}");
            Console.WriteLine($"Підтримка Mobile: {(game.IsPlatformSupported(Platform.Mobile) ? "Так" : "Ні")}");
            Console.WriteLine($"Мінімальний CPU: {game.MinRequirements.CPU}");
            Console.WriteLine($"Мінімальна RAM: {game.MinRequirements.RAM} GB");
            Console.WriteLine($"Потрібно HDD: {game.MinRequirements.HDD} GB");
            Console.WriteLine($"Чи є збереження: {(game.IsSaveFile ? "Так" : "Ні")}");

            if (game is IMultiplayer multiplayerGame)
                Console.WriteLine($"Мінімум контролерів для мультиплеєра: {multiplayerGame.MinControllersRequired}");

            Console.WriteLine($"Підтримка трансляції: {(game is IStreamable ? "Так" : "Ні")}");
        }

        static string GetGameStateText(GameState state)
        {
            return state switch
            {
                GameState.Uninstalled => "Не встановлено",
                GameState.Installed => "Встановлено",
                GameState.Running => "Запущено",
                _ => "Невідомо"
            };
        }

        static void WriteLineColor(string message, ConsoleColor color)
        {
            Console.WriteLine();
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }
    }
}