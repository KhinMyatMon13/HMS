using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HMS.Models;

namespace HMS.Models
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {

        }

        public DatabaseContext()
        {

        }

        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Room> Room { get; set; }
        public DbSet<MenuType> MenuTypes { get; set; }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }
        public DbSet<Guest> Guest { get; set; }
    }
}
