using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventManagement;
using EventManagement.Models;
using EventManagement.Interfaces;
using EventManagement.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace EventManagement.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EventsController : ControllerBase
    {
        private readonly ILogger<EventsController> logger;
        private readonly IEventService eventService;
        private UserManager<AppUser> userManager;
        public EventsController(IEventService eventService,ILogger<EventsController> logger,UserManager<AppUser> userManager)
        {
            this.eventService = eventService;
            this.logger = logger;
            this.userManager = userManager;
        }

        // GET: api/Events
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventDTO>>> GetEvents(string? orderBy,bool descending = false,int pageNumber = 1, int pageSize = 5)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Unauthorized();

            var events = await eventService.GetEventsAsync(userId,orderBy, descending,pageNumber,pageSize);

            var dtos = events.Select(e =>
            {
                return ToDTO(e);
            });
            return Ok(dtos);
        }

        // GET: api/Events/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EventDTO>> GetEvent(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Unauthorized();

            var @event = await eventService.GetAsync(id,userId);

            if (@event == null)
            {
                return NotFound();
            }

            return ToDTO(@event);
        }
        // POST: api/Events
        [HttpPost]
        public async Task<ActionResult<EventDTO>> PostEvent(EventCreateDTO @event)
        {

            AppUser? user = await userManager.GetUserAsync(HttpContext.User);

            if (user is null) return Unauthorized();


            var ev = new Event()
            {
                Name = @event.Name,
                Location = @event.Location,
                Capacity = @event.Capacity,
                Country = @event.Country,
                OwnerId = user.Id,
                Owner = user,
            };

            int newId = await eventService.AddEventAsync(ev);

            return CreatedAtAction(nameof(GetEvent), new { id = newId }, @event);
        }

        // DELETE: api/Events/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Unauthorized();

            bool success = await eventService.DeleteEventAsync(id, userId);

            if (!success) return NotFound();

            return NoContent();
           
        }
         // PUT: api/Events/5
         [HttpPut("{id}")]
         public async Task<IActionResult> PutEvent(int id, EventCreateDTO @event)
         {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return Unauthorized();

            bool success = await eventService.UpdateEventAsync(id, @event, userId);

            if (!success) return NotFound();
            return NoContent();
         }
  


        #region mappings
        public static EventDTO ToDTO(Event @event)
        {
            return new EventDTO()
            {
                Location = @event.Location,
                Name = @event.Name,
                Capacity = @event.Capacity,
                Country = @event.Country,
                Id = @event.Id
            };
        }
        #endregion
    }
}
