using System;

namespace LogicSimulationGame.Logic.Services;

public class GameObserver
{
    public void Handle(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[EVENT]: {message}");
        Console.ResetColor();
    }
}