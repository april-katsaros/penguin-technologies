using ITDesk.ResourceClasses;

namespace ITDesk.Models
{
    public class ResourceDataTemplate
    {
        public string ResourceId { get; set; }
        public string Name { get; set; }
        public bool IsCarResource { get; set; }
        public double AvailableGas { get; set; }
        public double GasConsumption { get; set; }
        public bool IsToolKitResource {get; set; }
        public List<Tool> T
        public bool IsCleaningResource { get; set; }

    }
}