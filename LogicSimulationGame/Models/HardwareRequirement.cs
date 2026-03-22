using System;

namespace LogicSimulationGame.Models;

public record HardwareRequirement
{
    public float CPU { get; set; }
    public int RAM { get; set; }
    public float HDD { get; set; }


    public HardwareRequirement(float cpu, int ram, float hdd)

    {
        CPU = cpu;
        RAM = ram;
        HDD = hdd;
    }
}
