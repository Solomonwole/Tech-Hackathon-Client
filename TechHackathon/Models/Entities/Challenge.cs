using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TechHackathon.Models.MetaData;

namespace TechHackathon.Models.Entities
{
    [ModelMetadataType(typeof(ChallengeMetaData))]
    public class Challenge : Auditable
    {
        public int ID { get; set; }
        public string Code { get; set; } = "";  
        public string Name { get; set; } = "";
        public ICollection<Member> Members { get; set; } = new List<Member>();
    }
}
