using EventManagement.Models;
using EventManagement.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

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
        /// <param name="user">User to check owner</param>
        Task<bool> DeleteEventAsync(int id, AppUser user);

        /// <summary>
        /// Gets the Event by ID
        /// </summary>
        Task<Event?> GetAsync(int id,AppUser currentUser);
        Task<IEnumerable<Event>> GetEventsAsync(AppUser user);
        Task<bool> UpdateEventAsync(int id, EventCreateDTO @event, AppUser user);
    }
}
