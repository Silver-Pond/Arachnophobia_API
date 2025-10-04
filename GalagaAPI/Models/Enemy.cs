namespace GalagaAPI.Models;

public class Enemy
{
    public string Type { get; set; } = "spider_blue";
    public float SpawnX { get; set; }
    public float SpawnY { get; set; }
    public float Speed { get; set; } = 2f;
    public string Pattern { get; set; } = "straight"; // straight, zigzag, swoop, cluster
}