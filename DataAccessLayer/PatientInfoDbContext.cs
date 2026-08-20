
using Microsoft.EntityFrameworkCore;
using NewLifeHospital.DataAccessLayer.Models;

namespace NewLifeHospital.DataAccessLayer
{
    public class PatientInfoDbContext:DbContext
    {
        public DbSet<PatientInfoDetail> PatientInfoDetails { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=MUKUL-PC\\SQLEXPRESS;DATABASE=Patient;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
