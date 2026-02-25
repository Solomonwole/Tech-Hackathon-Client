using Microsoft.AspNetCore.Mvc;
using TechHackathon.Models.MetaData;

namespace TechHackathon.Models.DTOs
{
    [ModelMetadataType(typeof(RegionMetaData))]
    public class RegionDTO
    {
        public int ID { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
    }
}
