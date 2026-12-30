namespace Demo.Persistence.Shared.SeedWork
{
    public interface IDatabaseSeeder
    {
        Task<int> SeedDatabaseAsync();
    }
}