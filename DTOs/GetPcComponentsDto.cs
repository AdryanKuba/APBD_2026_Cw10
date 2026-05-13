namespace Cwiczenia10.DTOs;
public class GetPcComponentsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public List<GetAmountComponentDto> Components {get; set;} = new List<GetAmountComponentDto>();

}