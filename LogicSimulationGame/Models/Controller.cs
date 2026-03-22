using System;
using LogicSimulationGame.Enums;

namespace LogicSimulationGame.Models;

public class Controller
{
    public string Id { get; set; }
    public ControllerType Type { get; set; }
    public Device ConnectedDevice { get; set; }

    public Controller(string id, ControllerType type)
    {
        Id = id;
        Type = type;
    }
}

