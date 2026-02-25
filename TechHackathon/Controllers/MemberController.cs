using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechHackathon.Data;
using TechHackathon.Models.DTOs;
using TechHackathon.Models.Entities;

namespace TechHackathon.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly HackatonContext _context;

        public MemberController(HackatonContext context)
        {
            _context = context;
        }

        // GET: api/Member
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MemberDTO>>> GetMembers()
        {
            var memberDTOs = await _context.Members
                .Select(m => new MemberDTO
                {
                    ID = m.ID,
                    FirstName = m.FirstName,
                    MiddleName = m.MiddleName,
                    LastName = m.LastName,
                    MemberCode = m.MemberCode,
                    DOB = m.DOB,
                    SkillRating = m.SkillRating,
                    YearsExperience = m.YearsExperience,
                    Category = m.Category,
                    Organization = m.Organization,
                    RegionID = m.RegionID,
                    ChallengeID = m.ChallengeID
                })
                .ToListAsync();

            if (memberDTOs.Count() > 0)
            {
                return memberDTOs;
            }
            else
            {
                return NotFound(new { Message = "Error: No member found." });
            }
        }

        // POST: api/Member
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MemberDTO>> PostMember(MemberUpdateDTO memberDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            Member member = new Member
            {
                FirstName = memberDto.FirstName,
                MiddleName = memberDto.MiddleName,
                LastName = memberDto.LastName,
                MemberCode = memberDto.MemberCode,
                DOB = memberDto.DOB,
                SkillRating = memberDto.SkillRating,
                YearsExperience = memberDto.YearsExperience,
                Category = memberDto.Category,
                Organization = memberDto.Organization,
                RegionID = memberDto.RegionID,
                ChallengeID = memberDto.ChallengeID
            };

            try
            {
                _context.Members.Add(member);
                await _context.SaveChangesAsync();

                memberDto.ID = member.ID;
                memberDto.RowVersion = member.RowVersion;

                return CreatedAtAction("GetMember", new { id = member.ID }, memberDto);
            }
            catch (DbUpdateException dex)
            {
                if (dex.GetBaseException().Message.Contains("UNIQUE"))
                {
                    return BadRequest(new { message = "Unable to save: Duplicate exist" });
                }
                else
                {
                    return BadRequest(new { message = "Unable to save changes to the database. Try again, and if the problem persists see your administrator." });
                }
            }

        }

        //GET: api/Member/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MemberDTO>> GetMember(int id)
        {
            var memberDTO = await _context.Members
                .Where(m => m.ID == id)
                .Select(M => new MemberDTO
                {
                    ID = M.ID,
                    FirstName = M.FirstName,
                    MiddleName = M.MiddleName,
                    LastName = M.LastName,
                    MemberCode = M.MemberCode,
                    DOB = M.DOB,
                    SkillRating = M.SkillRating,
                    YearsExperience = M.YearsExperience,
                    Category = M.Category,
                    Organization = M.Organization,
                    RegionID = M.RegionID,
                    ChallengeID = M.ChallengeID
                })
                .FirstOrDefaultAsync();

            if (memberDTO == null)
            {
                return NotFound(new { message = "Member not found." });
            }

            return memberDTO;
        }

        // PUT: api/Member/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMember(int id, MemberUpdateDTO memberDTO)
        {
            if (id != memberDTO.ID)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var memberToUpdate = await _context.Members.FindAsync(id);

            if (memberToUpdate == null)
            {
                return NotFound(new { message = "Member record not found." });
            }

            //Concurency issue
            if (memberDTO.RowVersion != null)
            {
                if (!memberToUpdate.RowVersion.SequenceEqual(memberDTO.RowVersion))
                {
                    return Conflict(new { message = "The record you attempted to edit was modified by another user after you got the original value. The edit operation was canceled." });
                }
            }

            memberToUpdate.ID = memberDTO.ID;
            memberToUpdate.FirstName = memberDTO.FirstName;
            memberToUpdate.MiddleName = memberDTO.MiddleName;
            memberToUpdate.LastName = memberDTO.LastName;
            memberToUpdate.MemberCode = memberDTO.MemberCode;
            memberToUpdate.DOB = memberDTO.DOB;
            memberToUpdate.SkillRating = memberDTO.SkillRating;
            memberToUpdate.YearsExperience = memberDTO.YearsExperience;
            memberToUpdate.Category = memberDTO.Category;
            memberToUpdate.Organization = memberDTO.Organization;
            memberToUpdate.RegionID = memberDTO.RegionID;
            memberToUpdate.ChallengeID = memberDTO.ChallengeID;
            memberToUpdate.RowVersion = memberDTO.RowVersion;

            _context.Entry(memberToUpdate).Property("RowVersion").OriginalValue = memberDTO.RowVersion;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { message = "Member updated successfully!" });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MemberExists(id))
                {
                    return Conflict(new { message = "Concurrency Error: Member has been removed." });
                }
                else
                {
                    return Conflict(new { message = "Concurrency Error: Member has been updated by another user." });
                }
            }
            catch (DbUpdateException dex)
            {
                if (dex.GetBaseException().Message.Contains("UNIQUE"))
                {
                    return BadRequest(new { message = "Unable to save: Duplicate exist" });
                }
                else
                {
                    return BadRequest(new { message = "Unable to save changes to the database. Try again, and if the problem persists see your administrator." });
                }
            }

        }


        // DELETE: api/Member/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMember(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return NotFound(new { message = "Member does not exist." });
            }

            try
            {
                _context.Members.Remove(member);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Member deleted successfully!" });
            }
            catch (DbUpdateException)
            {

                return BadRequest(new { message = "Unable to delete member." });
            }

        }

        private bool MemberExists(int id)
        {
            return _context.Members.Any(e => e.ID == id);
        }

        //GET: api/Member/ByRegion/5
        [HttpGet("ByRegion/{id}")]
        public async Task<ActionResult<IEnumerable<MemberDTO>>> GetMemberByRegion(int id)
        {
            var memberDTO = await _context.Members
                .Where(m => m.RegionID == id)
                .Select(M => new MemberDTO
                {
                    ID = M.ID,
                    FirstName = M.FirstName,
                    MiddleName = M.MiddleName,
                    LastName = M.LastName,
                    MemberCode = M.MemberCode,
                    DOB = M.DOB,
                    SkillRating = M.SkillRating,
                    YearsExperience = M.YearsExperience,
                    Category = M.Category,
                    Organization = M.Organization,
                    RegionID = M.RegionID,
                    ChallengeID = M.ChallengeID
                })
                .ToListAsync();

            if (memberDTO.Count() > 0)
            {
                return memberDTO;
            }
            else
            {
                return NotFound(new { Message = "Members found." });
            }
        }
        //GET: api/Member/ByChallenge/5
        [HttpGet("ByChallenge/{id}")]
        public async Task<ActionResult<IEnumerable<MemberDTO>>> GetMemberByChallenge(int id)
        {
            var memberDTO = await _context.Members
                .Where(m => m.ChallengeID == id)
                .Select(M => new MemberDTO
                {
                    ID = M.ID,
                    FirstName = M.FirstName,
                    MiddleName = M.MiddleName,
                    LastName = M.LastName,
                    MemberCode = M.MemberCode,
                    DOB = M.DOB,
                    SkillRating = M.SkillRating,
                    YearsExperience = M.YearsExperience,
                    Category = M.Category,
                    Organization = M.Organization,
                    RegionID = M.RegionID,
                    ChallengeID = M.ChallengeID
                })
                .ToListAsync();

            if (memberDTO.Count() > 0)
            {
                return memberDTO;
            }
            else
            {
                return NotFound(new { Message = "Members found." });
            }
        }
    }
}
