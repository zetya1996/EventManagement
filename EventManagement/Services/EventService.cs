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
            if (e is null || e.OwnerId != userId)
            {
                logger.Log(LogLevel.Error, $"Error trying to get event {id}");
                return null;
            }


            logger.Log(LogLevel.Information,$"Fetched event ({id})");
            return e;
        }

        public async Task<IEnumerable<Event>> GetEventsAsync(string userId, string? orderBy, bool descending, int pageNumber, int pageSize)
        {
            logger.Log(LogLevel.Information, $"Fetching events for user {userId}");


            IQueryable<Event> query = dbContext.Events.Where(e => e.OwnerId == userId);

            //if orderBy is present, we need to sort
            if (!string.IsNullOrEmpty(orderBy))
            {
                //TODO - Use reflection ?
                switch (orderBy.ToLower())
                {
                    case "name":
                        query = descending ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name);
                        break;
                    case "capacity":
                        query = descending ? query.OrderByDescending(e => e.Capacity) : query.OrderBy(e => e.Capacity);
                        break;
                    case "location":
                        query = descending ? query.OrderByDescending(e => e.Location) : query.OrderBy(e => e.Location);
                        break;
                    case "country":
                        query = descending ? query.OrderByDescending(e => e.Country) : query.OrderBy(e => e.Country);
                        break;

                }
            }

            //Pagination
            query = query.Skip((pageNumber -1) * pageSize).Take(pageSize);


            return await query.ToListAsync();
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
