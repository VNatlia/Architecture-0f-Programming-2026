using System;
using LogicSimulationGame.Enums;
using LogicSimulationGame.Logic.Interfaces;
using LogicSimulationGame.Models;

namespace LogicSimulationGame.Logic.Services;

public class MultiplayerService
{
    public void EnableMultiplayer(Game game, int connectedControllers)
    {
        if (game is IMultiplayer rpgGame)
        {
            if (game.State != GameState.Running)
                throw new Exception("Гра має бути запущена");

            if (connectedControllers < rpgGame.MinControllersRequired)
                throw new Exception("Недостатньо контроллерів для мультиплеєра");

            Console.WriteLine("Мультиплеєр активований");
        }
        else
        {
            throw new NotSupportedException("Ця гра не пдтримує мультиплеєр");
        }
    }
}


