class DroneModel
{
    public string Name { get; set; }
    public int MaxCheckPoints { get; set; }
    public double DelayMs { get; set; }

    public DroneModel(string name, int maxCheckPoints, double delayMs)
    {
        Name = name;
        MaxCheckPoints = maxCheckPoints;
        DelayMs = delayMs;
    }

    public override string ToString()
    {
        return $"{Name} - Max Check Points: {MaxCheckPoints}, Delay: {DelayMs} ms";
    }
}