namespace Cwiczenia10.Entities;
public class PCComponent
{
    public int PCId { get; set; }
    public string ComponentCode { get; set; } = string.Empty;
    public PC? PC { get; set; }
    public Component? Component { get; set; }
    public int Amount { get; set; }

}