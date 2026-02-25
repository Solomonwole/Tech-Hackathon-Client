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
    public class RegionController : ControllerBase
    {
        private readonly HackatonContext _context;

        public RegionController(HackatonContext context)
        {
            _context = context;
        }

        // GET: api/Region
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RegionDTO>>> GetRegions()
        {
            var regionDTOs = await _context.Regions
                .Select(r => new RegionDTO
                {
                    ID = r.ID,
                    Code = r.Code,
                    Name = r.Name
                })
                .ToListAsync();

            if (regionDTOs.Count() > 0)
            {
                return regionDTOs;
            }else
            {
                return NotFound(new { Message = "Error: No regions found." });
            }
        }

        // GET: api/Region/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RegionDTO>> GetRegion(int id)
        {
            var regionDTOs = await _context.Regions
                .Where(r => r.ID == id)
                .Select(r => new RegionDTO
                {
                    ID = r.ID,
                    Code = r.Code,
                    Name = r.Name
                })
                .FirstOrDefaultAsync();
                

            //await _context.Regions.FindAsync(id);

            if (regionDTOs == null)
            {
                return NotFound(new {message= "Error: Region not found"});
            }

            return regionDTOs;
        }
        // GET: api/Region/inc
        [HttpGet("inc")]
        public async Task<ActionResult<IEnumerable<RegionWithMembersDTO>>> GetRegionsWithMembers()
        {
            var regionDTOs = await _context.Regions
                .Select(r => new RegionWithMembersDTO
                {
                    ID = r.ID,
                    Code = r.Code,
                    Name = r.Name,
                    Members = r.Members.Select(rMember => new MemberDTO
                    {
                        ID = rMember.ID,
                        FirstName = rMember.FirstName,
                        MiddleName = rMember.MiddleName,
                        LastName = rMember.LastName,
                        MemberCode = rMember.MemberCode,
                        DOB = rMember.DOB,
                        SkillRating = rMember.SkillRating,
                        YearsExperience = rMember.YearsExperience,
                        Category = rMember.Category,
                        Organization = rMember.Organization,
                        RegionID = rMember.RegionID,
                        ChallengeID = rMember.ChallengeID
                    }).ToList()
                })
                .ToListAsync();

            if (regionDTOs.Count() > 0)
            {
                return regionDTOs;
            }
            else
            {
                return NotFound(new { Message = "Error: No regions found." });
            }
        }

        // GET: api/Region/inc/5
        [HttpGet("inc/{id}")]
        public async Task<ActionResult<RegionWithMembersDTO>> GetRegionWithMembers(int id)
        {
            var regionDTOs = await _context.Regions
                .Where(r => r.ID == id)
                .Select(r => new RegionWithMembersDTO
                {
                    ID = r.ID,
                    Code = r.Code,
                    Name = r.Name,
                    Members = r.Members.Select(rMember => new MemberDTO
                    {
                        ID = rMember.ID,
                        FirstName = rMember.FirstName,
                        MiddleName = rMember.MiddleName,
                        LastName = rMember.LastName,
                        MemberCode = rMember.MemberCode,
                        DOB = rMember.DOB,
                        SkillRating = rMember.SkillRating,
                        YearsExperience = rMember.YearsExperience,
                        Category = rMember.Category,
                        Organization = rMember.Organization,
                        RegionID = rMember.RegionID,
                        ChallengeID = rMember.ChallengeID
                    }).ToList()
                })
                .FirstOrDefaultAsync();


            //await _context.Regions.FindAsync(id);

            if (regionDTOs == null)
            {
                return NotFound(new { message = "Error: Region not found" });
            }

            return regionDTOs;
        }
    }
}
