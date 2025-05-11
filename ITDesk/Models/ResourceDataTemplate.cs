using ITDesk.ResourceClasses;

namespace ITDesk.Models;

public class ResourceDataTemplate {
    public string ResourceId { get; set; }
    public string Name { get; set; }
    public bool IsCarResource { get; set; }
    public double AvailableGas { get; set; }
    public double GasConsumption { get; set; }
    public bool IsToolKitResource {get; set; }
    public List<Tool> Tools { get; set; }
    public bool IsCleaningResource { get; set; }
    public List<ProductInfo> Products { get; set; }

    /// <summary>
    /// Constructor for ResourceDataTemplate taking in a resource
    /// </summary>
    /// <param name="r">Resource</param>
    public ResourceDataTemplate(Resource r) {
    this.ResourceId = r.Id;
    this.Name = r.Name;
    }
    
    /// <summary>
    /// Constructor for ResourceDataTemplate taking in a CarResource
    /// </summary>
    /// <param name="r">CarResource</param>
    public ResourceDataTemplate(CarResource r) : this((Resource)r) {
        this.IsCarResource = true;
        this.AvailableGas = r.AvailableGas;
        this.GasConsumption = r.GasConsumption;
    }

    /// <summary>
    /// Constructor for ResourceDataTemplate taking in a ToolKitResource
    /// </summary>
    /// <param name="r">ToolKitResource</param>
    public ResourceDataTemplate(ToolKitResource r) : this((Resource)r) {
        this.IsToolKitResource = true;
        this.Tools = r.Tools;
    }

    /// <summary>
    /// Constructor for ResourceDataTemplate taking in a CleaningResource
    /// </summary>
    /// <param name="r">CleaningResource</param>
    public ResourceDataTemplate(CleaningResource r) : this((Resource)r) {
        this.IsCleaningResource = true;
        this.Products = r.Products;
    }

    /// <summary>
    /// Factory method to create a ResourceDataTemplate from a Resource
    /// This method checks the type of the resource and calls the appropriate constructor
    /// </summary>
    /// <param name="r">The resource</param>
    /// <returns>The appropriate ResourceDataTemplate</returns>
    public static ResourceDataTemplate FromResource(Resource r) {
        return r switch {
            CarResource car => new ResourceDataTemplate(car),
            ToolKitResource kit => new ResourceDataTemplate(kit),
            CleaningResource clean => new ResourceDataTemplate(clean),
            _ => new ResourceDataTemplate(r)
        };
    }

}