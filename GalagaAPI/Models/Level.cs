namespace GalagaAPI.Models;

public class Level
{
    public int LevelNumber { get; set; }
    public List<Enemy> Enemies { get; set; } = new();
}