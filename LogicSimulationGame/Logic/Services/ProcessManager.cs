using System;
using LogicSimulationGame.Enums;
using LogicSimulationGame.Models;

namespace LogicSimulationGame.Logic.Services;

public class ProcessManager
{
   
        private static ProcessManager _instance;
        public static ProcessManager Instance => _instance ??= new ProcessManager();

        public Game CurrentGame { get; private set; }

        private ProcessManager() { }

        public void RegisterLaunch(Game game)
        {
            if (CurrentGame != null && CurrentGame.State == GameState.Running)
                throw new InvalidOperationException($"Не можна приєднатися {game.Title}. {CurrentGame.Title} is already running!");

            CurrentGame = game;
        }

        public void RegisterStop()
        {
            CurrentGame = null;
        }
    }

