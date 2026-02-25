namespace TechHackathon.Models.DTOs
{
    public class ChallengeWithMembersDTO
    {
        public int ID { get; set; }
        public string Code { get; set; } = "";
        public string Name { get; set; } = "";
        public ICollection<MemberDTO> Members { get; set; } = new List<MemberDTO>();
    }
}
