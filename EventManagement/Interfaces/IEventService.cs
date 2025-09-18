using EventManagement.Models;
using EventManagement.Models.DTOs;

namespace EventManagement.Interfaces
{
    public interface IEventService
    {

        /// <summary>
        /// Creates a new event
        /// </summary>
        /// <returns>The ID of the created Event</returns>
        Task<int> AddEventAsync(Event @event);
        /// <summary>
        /// Deletes an event
        /// </summary>
        /// <param name="id">ID of the event</param>
        /// <param name="userId">UserID to check owner</param>
        Task<bool> DeleteEventAsync(int id, string userId);

        /// <summary>
        /// Gets the Event by ID
        /// </summary>
        Task<Event?> GetAsync(int id,string userId);
        Task<IEnumerable<Event>> GetEventsAsync(string userId,string? orderBy,bool descending = false,int pageNumber = 1,int pageSize = 5);
        Task<bool> UpdateEventAsync(int id, EventCreateDTO @event, string userId);
    }
}
