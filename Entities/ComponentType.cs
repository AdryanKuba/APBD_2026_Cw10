namespace Cwiczenia10.Entities;

public class ComponentType
{
    public int Id { get; set; }
    public string Abbreviation { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<Component> Components { get; set; } = new List<Component>();

}