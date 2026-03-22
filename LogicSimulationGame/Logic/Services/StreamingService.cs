using System;
using LogicSimulationGame.Enums;
using LogicSimulationGame.Logic.Interfaces;
using LogicSimulationGame.Models;

namespace LogicSimulationGame.Logic.Services;


public class StreamingService
{
    public string StartStream(Game game, Platform sourcePlatform, string targetDeviceIP)
    {
        if (game is IStreamable && sourcePlatform == Platform.Mobile)
        {
            if (game.State != GameState.Running)
                throw new InvalidOperationException("Гра має бути запущена");

            return $"Передачу до {targetDeviceIP} розпочато";
        }
        else
        {
            throw new NotSupportedException("Передавання не доступне (неправильна платформа або тип)");
        }
    }
}
