using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;



namespace session14_pro3.Data
{
    public class HealthDbContextFactory: IDesignTimeDbContextFactory<HealthDbContext>
    {
        public HealthDbContext CreateDbContext(string[] args)
        {
            var options = new DbContextOptionsBuilder<HealthDbContext>()
             .UseSqlServer("Server=DESKTOP-H6MEIS4\\SQLEXPRESS;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;")
             .Options;
            return new HealthDbContext(options);
        }
    }
}
