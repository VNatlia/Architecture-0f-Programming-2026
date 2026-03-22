using System;
using LogicSimulationGame.Enums;
using LogicSimulationGame.Models;

namespace LogicSimulationGame.Logic.Services;

public class GameInstalledService
{
    public void InstallGame(Game game, double availableDiskSpace)
    {
        if (game.State != GameState.Uninstalled) return;

        if (availableDiskSpace < game.MinRequirements.HDD)
            throw new InvalidOperationException($"Недостатньо HDD місця для {game.Title}");

        game.SetInstalled();
    }

    public void UninstallGame(Game game)
    {
        game.SetUninstalled();
    }
}
