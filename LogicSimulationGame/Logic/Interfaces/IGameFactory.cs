using LogicSimulationGame.Enums;
using LogicSimulationGame.Models;

namespace LogicSimulationGame.Logic.Interfaces;

public interface IGameFactory
{
    Game CreateGame(GameGenre genre, string title, HardwareRequirement requirement);
}
