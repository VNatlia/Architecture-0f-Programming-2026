using System;
using LogicSimulationGame.Enums;

namespace LogicSimulationGame.Models;

public class Strategy : Game
{
    public Strategy(string title, HardwareRequirement hardwareRequirement)
        : base(title, hardwareRequirement) { }

    public override bool IsPlatformSupported(Platform platform)
    {
        if (platform == Platform.Desktop)
        {
            return true;
        }
        else
        {
            return false;
        }
    }


}
