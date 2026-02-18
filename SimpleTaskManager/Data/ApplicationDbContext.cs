using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Models.DBModels;

namespace SimpleTaskManager.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}
        public DbSet<TaskItem> Tasks { get; set; }
    }
}
