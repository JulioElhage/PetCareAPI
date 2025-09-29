using Microsoft.EntityFrameworkCore;
using PetCareAPI.Models;

namespace PetCareAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Owner> Owners { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    // 👉 Laptop 2 agregará Pets y Treatments aquí después
}