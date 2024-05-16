namespace projem_12c_513.Models
{
    public static class Db
    {
        public static AppDbContext Context;

        public static void Initialize()
        {
            Context = new AppDbContext();
            Context.Database.EnsureCreated();
        }
    }
}
