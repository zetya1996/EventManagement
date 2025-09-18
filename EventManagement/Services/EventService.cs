using EventManagement.Interfaces;
using EventManagement.Models;
using EventManagement.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EventManagement.Services
{
    public class EventService : IEventService
    {

        private readonly ILogger<EventService> logger;
        private readonly AppDbContext dbContext;

        public EventService(ILogger<EventService> logger, AppDbContext dbContext)
        {
            this.logger = logger;
            this.dbContext = dbContext;
        }

        public async Task<int> AddEventAsync(Event @event)
        {
            await dbContext.Events.AddAsync(@event);

            await dbContext.SaveChangesAsync();
            logger.Log(LogLevel.Information, $"Event ({@event.Id}) created");

            return @event.Id;
        }

        public async Task<bool> DeleteEventAsync(int id, string userId)
        {
            Event? e = await dbContext.Events.FindAsync(id);

            if (e is null || e.OwnerId != userId)
            {
                logger.Log(LogLevel.Error, $"Error trying to delete event {id}");

                return false;
            }

            dbContext.Events.Remove(e);
            await dbContext.SaveChangesAsync();
            logger.Log(LogLevel.Information, $"Event ({id}) deleted");

            return true;
        }

        /// <summary>
        /// Fetch Event by ID
        /// </summary>
        /// <returns>Corresponding Event or null if not found</returns>
        public async Task<Event?> GetAsync(int id,string userId)
        {
            var e = await dbContext.Events.FindAsync(id);
            if (e is not null && e.OwnerId != userId)
            {
                logger.Log(LogLevel.Error, $"Error trying to get event {id}");
                return null;
            }


            logger.Log(LogLevel.Information,$"Fetched event ({id})");
            return e;
        }

        public async Task<IEnumerable<Event>> GetEventsAsync(string userId)
        {
            logger.Log(LogLevel.Information, $"Fetching events for user {userId}");
            return await dbContext.Events.Where(e=> e.OwnerId == userId).ToListAsync();
        }

        public async Task<bool> UpdateEventAsync(int id, EventCreateDTO @event, string userId)
        {
            
            Event? ev = await dbContext.Events.FindAsync(id);
            
            if (ev is null || ev.OwnerId != userId) return false;

            logger.Log(LogLevel.Information,$"Updating event ({id})");
            //Update domain model
            ev.Location = @event.Location;
            ev.Capacity = @event.Capacity;
            ev.Country = @event.Country;
            ev.Name = @event.Name;


            await dbContext.SaveChangesAsync();
            return true;

        }
    }
}
