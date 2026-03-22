using System;
using LogicSimulationGame.Enums;
using LogicSimulationGame.Logic.Interfaces;

namespace LogicSimulationGame.Models;

public class RPG : Game, IMultiplayer
{
    public int MinControllersRequired => 2;
    public override bool IsPlatformSupported(Platform platform) => true;
    public RPG(string title, HardwareRequirement hardwareRequirement)
           : base(title, hardwareRequirement) { }
           
    
}


