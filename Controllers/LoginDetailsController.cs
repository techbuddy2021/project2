using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginDetailsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LoginDetailsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/LoginDetails
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoginDetails>>> GetCategories()
        {
          if (_context.Categories == null)
          {
              return NotFound();
          }
            return await _context.Categories.ToListAsync();
        }

        // GET: api/LoginDetails/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LoginDetails>> GetLoginDetails(string id)
        {
          if (_context.Categories == null)
          {
              return NotFound();
          }
            var loginDetails = await _context.Categories.FindAsync(id);

            if (loginDetails == null)
            {
                return NotFound();
            }

            return loginDetails;
        }

        // PUT: api/LoginDetails/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLoginDetails(string id, LoginDetails loginDetails)
        {
            if (id != loginDetails.name)
            {
                return BadRequest();
            }

            _context.Entry(loginDetails).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LoginDetailsExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/LoginDetails
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<LoginDetails>> PostLoginDetails(LoginDetails loginDetails)
        {
          if (_context.Categories == null)
          {
              return Problem("Entity set 'ApplicationDbContext.Categories'  is null.");
          }
            _context.Categories.Add(loginDetails);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (LoginDetailsExists(loginDetails.name))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            return CreatedAtAction("GetLoginDetails", new { id = loginDetails.name }, loginDetails);
        }

        // DELETE: api/LoginDetails/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLoginDetails(string id)
        {
            if (_context.Categories == null)
            {
                return NotFound();
            }
            var loginDetails = await _context.Categories.FindAsync(id);
            if (loginDetails == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(loginDetails);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LoginDetailsExists(string id)
        {
            return (_context.Categories?.Any(e => e.name == id)).GetValueOrDefault();
        }
    }
}
