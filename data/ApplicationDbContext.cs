using InventoryMvcApp.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryMvcApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Equipment> Equipments => Set<Equipment>();
        public DbSet<Borrower> Borrowers => Set<Borrower>();
        public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();
    }
}