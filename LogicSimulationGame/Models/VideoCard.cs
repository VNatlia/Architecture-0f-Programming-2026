using System;

namespace LogicSimulationGame.Models;

public class VideoCard
{
    public string Model { get; set; }      
    public int MemoryGB { get; set; }      
    public float GPU { get; set; } 

    public VideoCard(string model, int memoryGB, float gpu)
    {
        Model = model;
        MemoryGB = memoryGB;
        GPU= gpu;
    }
}
