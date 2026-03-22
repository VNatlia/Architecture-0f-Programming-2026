using System;
using LogicSimulationGame.Enums;
using LogicSimulationGame.Logic.Interfaces;

namespace LogicSimulationGame.Models;

public class Adventure : Game, IStreamable
{
   public Adventure(string title, HardwareRequirement hardwareRequirement)
     : base(title, hardwareRequirement) { }

   public override bool IsPlatformSupported(Platform platform)
   {
      return true;
   }
}


