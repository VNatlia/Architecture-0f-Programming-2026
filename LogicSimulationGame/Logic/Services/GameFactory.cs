using System;
using LogicSimulationGame.Enums;
using LogicSimulationGame.Logic.Interfaces;
using LogicSimulationGame.Models;

namespace LogicSimulationGame.Logic.Services;

public class GameFactory : IGameFactory
{
    public Game CreateGame(GameGenre genre, string title, HardwareRequirement requirement)
    {
        switch (genre)
        {
            case GameGenre.Strategy:
                return new Strategy(title, requirement);

            case GameGenre.Adventure:
                return new Adventure(title, requirement);

            case GameGenre.RPG:
                return new RPG(title, requirement);

            default:
                throw new NotSupportedException("Unknown game genre.");
        }
    }
}
