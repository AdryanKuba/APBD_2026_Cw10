namespace Cwiczenia10.DTOs;
public class CreatePcDto
{
    public string name { get; set; } = string.Empty;
    public float weight { get; set; }
    public int warranty { get; set; }
    public DateTime createdAt { get; set; }
    public int stock { get; set; }
}