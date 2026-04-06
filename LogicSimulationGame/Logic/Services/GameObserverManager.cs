using System;
using LogicSimulationGame.Models;

namespace LogicSimulationGame.Logic.Services;

public class GameObserverManager
{
    public void Subscribe(Game game, GameObserver observer)
    {
        game.OnStateChanged += observer.Handle;
    }

    public void Unsubscribe(Game game, GameObserver observer)
    {
        game.OnStateChanged -= observer.Handle;
    }
}