using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechHackathon.Data;
using TechHackathon.Models.DTOs;

namespace TechHackathon.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChallengeController : ControllerBase
    {
        private readonly HackatonContext _context;

        public ChallengeController(HackatonContext context)
        {
            _context = context;
        }

        // GET: api/Challenge
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ChallengeDTO>>> GetChallenges()
        {
            var challengeDTOs = await _context.Challenges
                .Select(c => new ChallengeDTO
                {
                    ID = c.ID,
                    Code = c.Code,
                    Name = c.Name
                })
                .ToListAsync();

            if (challengeDTOs.Count() > 0)
            {
                return challengeDTOs;
            }
            else
            {
                return NotFound(new { Message = "Error: No challenges found." });
            }
        }
        // GET: api/Challenge/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ChallengeDTO>> GetChallenge(int id)
        {
            var challengeDto = await _context.Challenges
                .Where(c => c.ID == id)
                .Select(c => new ChallengeDTO
                {
                    ID = c.ID,
                    Code = c.Code,
                    Name = c.Name
                }).FirstOrDefaultAsync();

            //await _context.Challenges.FindAsync(id);

            if (challengeDto == null)
            {
                return NotFound(new { message = "Challenge not found." });
            }

            return challengeDto;
        }

        // GET: api/Challenge/inc
        [HttpGet("inc")]
        public async Task<ActionResult<IEnumerable<ChallengeWithMembersDTO>>> GetChallengesWithMembers()
        {
            var challengeDTOs = await _context.Challenges
                .Select(c => new ChallengeWithMembersDTO
                {
                    ID = c.ID,
                    Code = c.Code,
                    Name = c.Name,
                    Members = c.Members.Select(cMember => new MemberDTO
                    {
                        ID = cMember.ID,
                        FirstName = cMember.FirstName,
                        MiddleName = cMember.MiddleName,
                        LastName = cMember.LastName,
                        MemberCode = cMember.MemberCode,
                        DOB = cMember.DOB,
                        SkillRating = cMember.SkillRating,
                        YearsExperience = cMember.YearsExperience,
                        Category = cMember.Category,
                        Organization = cMember.Organization,
                        RegionID = cMember.RegionID,
                        ChallengeID = cMember.ChallengeID
                    }).ToList()
                })
                .ToListAsync();

            if (challengeDTOs.Count() > 0)
            {
                return challengeDTOs;
            }
            else
            {
                return NotFound(new { Message = "Error: No challenges found." });
            }
        }

        // GET: api/Challenge/inc/5
        [HttpGet("inc/{id}")]
        public async Task<ActionResult<ChallengeWithMembersDTO>> GetChallengeWithMembers(int id)
        {
            var challengeDto = await _context.Challenges
                .Where(c => c.ID == id)
                .Select(c => new ChallengeWithMembersDTO
                {
                    ID = c.ID,
                    Code = c.Code,
                    Name = c.Name,
                    Members = c.Members.Select(cMember => new MemberDTO
                    {
                        ID = cMember.ID,
                        FirstName = cMember.FirstName,
                        MiddleName = cMember.MiddleName,
                        LastName = cMember.LastName,
                        MemberCode = cMember.MemberCode,
                        DOB = cMember.DOB,
                        SkillRating = cMember.SkillRating,
                        YearsExperience = cMember.YearsExperience,
                        Category = cMember.Category,
                        Organization = cMember.Organization,
                        RegionID = cMember.RegionID,
                        ChallengeID = cMember.ChallengeID
                    }).ToList()
                }).FirstOrDefaultAsync();

            //await _context.Challenges.FindAsync(id);

            if (challengeDto == null)
            {
                return NotFound(new { message = "Challenge not found." });
            }

            return challengeDto;
        }
    }
}
