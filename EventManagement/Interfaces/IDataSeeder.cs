namespace EventManagement.Interfaces
{
    /// <summary>
    /// Database seeder interface for first run
    /// </summary>
    /// <typeparam name="T">Type of data that needs to be seeded</typeparam>
    public interface IDataSeeder<T>
    {
        Task Seed();
    }
}
