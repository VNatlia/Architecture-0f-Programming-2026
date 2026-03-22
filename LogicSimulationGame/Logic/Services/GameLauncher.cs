using System;
using LogicSimulationGame.Enums;
using LogicSimulationGame.Models;

namespace LogicSimulationGame.Logic.Services;

public class GameLauncher
{
   
        private readonly ProcessManager _processManager;

        public GameLauncher()
        {
            _processManager = ProcessManager.Instance;
        }

        public void Launch(Game game, Player player, HardwareRequirement currentHardware, Platform platform)
        {
            // 1. Перевірка інсталяції
            if (game.State != GameState.Installed)
                throw new InvalidOperationException(" Гра інстальована");

            // 2. Перевірка авторизації
            if (!player.IsLoggedIn)
                throw new InvalidOperationException("Користувач має бути зареєстрованим");

            // 3. Перевірка платформи
            if (!game.IsPlatformSupported(platform))
                throw new InvalidOperationException($"Платформа {platform} не підтримується для {game.Title}");

            // 4. Перевірка заліза (HardwareSpecs має реалізувати логіку порівняння)
            if (!CheckHardware(game.MinRequirements, currentHardware))
                throw new InvalidOperationException("Вимоги щодо обладнання не виконані");

            // 5. Перевірка "одна гра за раз"
            _processManager.RegisterLaunch(game);

            // Власне запуск
            game.SetRunning(true);
        }

        public void Stop(Game game)
        {
            if (game.State == GameState.Running)
            {
                game.SetRunning(false);
                _processManager.RegisterStop();
            }
        }

        private bool CheckHardware(HardwareRequirement required, HardwareRequirement actual)
        {
            return actual.RAM >= required.RAM&& actual.CPU >= required.CPU;
          
        }
    }

