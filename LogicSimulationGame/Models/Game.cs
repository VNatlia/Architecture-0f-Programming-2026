using System;
using LogicSimulationGame.Enums;

namespace LogicSimulationGame.Models;

public abstract class Game
{
    public string Title { get; }
    public HardwareRequirement MinRequirements { get; }
    public GameState State { get; private set; } = GameState.Uninstalled;
    public bool IsSaveFile { get; private set; }
    

    public event Action<string> OnStateChanged;

    protected Game(string title, HardwareRequirement requirement)
    {
        Title = title;
        MinRequirements = requirement;
    }

    public void SetInstalled()
    {
        State = GameState.Installed;
        OnStateChanged?.Invoke($"{Title} status: встановлено гру");
    }

    public void SetUninstalled()
    {
        State = GameState.Uninstalled;
        OnStateChanged?.Invoke($"{Title} status: видалено гру");
    }

    public void SetRunning(bool isRunning)
    {
        State = isRunning ? GameState.Running : GameState.Installed; 
        OnStateChanged?.Invoke($"{Title} status: {(isRunning ? "запущенно" : "зупинено")}");
    }

    public void SetSaveCreated()
    {
        IsSaveFile = true;
        OnStateChanged?.Invoke($"{Title}: Збережений файл створено/оновлено");
    }

    public abstract bool IsPlatformSupported(Platform platform);
}

