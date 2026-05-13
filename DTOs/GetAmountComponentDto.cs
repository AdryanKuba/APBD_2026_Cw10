namespace Cwiczenia10.DTOs;
public class GetAmountComponentDto
{
    public int Amount { get; set; }
    public GetComponentDto Component { get; set; } = new GetComponentDto();
}