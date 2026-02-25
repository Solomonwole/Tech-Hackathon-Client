using Microsoft.AspNetCore.Mvc;
using TechHackathon.Models.MetaData;

namespace TechHackathon.Models.DTOs
{
    [ModelMetadataType(typeof(MemberMetaData))]
    public class MemberUpdateDTO
    {
        public int ID { get; set; }
        public string FirstName { get; set; } = "";
        public string? MiddleName { get; set; }
        public string LastName { get; set; } = "";
        public string MemberCode { get; set; } = "";
        public DateTime DOB { get; set; }
        public int SkillRating { get; set; }
        public int YearsExperience { get; set; }
        public string Category { get; set; } = "";
        public string Organization { get; set; } = "";
        public int RegionID { get; set; }
        public int? ChallengeID { get; set; }
        public byte[]? RowVersion { get; set; }
    }
}
