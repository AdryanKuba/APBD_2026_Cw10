namespace Cwiczenia10.Entities;
public class Component
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<PCComponent> PCComponent  { get; set; } = new List<PCComponent>();
     public int ManufacturerId { get; set; }   
    public int ComponentTypeId { get; set; }
    public ComponentManufacturer? Manufacturer {get; set;}
    public ComponentType? ComponentType { get; set; }


}