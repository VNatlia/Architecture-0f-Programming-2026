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
            if (game.State != GameState.Installed)
                throw new InvalidOperationException("Гра інстальована");

            if (!player.IsLoggedIn)
                throw new InvalidOperationException("Користувач має бути зареєстрованим");

            if (!game.IsPlatformSupported(platform))
                throw new InvalidOperationException($"Платформа {platform} не підтримується для {game.Title}");

            if (!CheckHardware(game.MinRequirements, currentHardware))
                throw new InvalidOperationException("Вимоги щодо обладнання не виконані");

            _processManager.RegisterLaunch(game);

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

