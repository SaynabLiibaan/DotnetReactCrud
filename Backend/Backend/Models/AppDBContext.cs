using System;
using Microsoft.EntityFrameworkCore;

namespace Backend.Models;

public class AppDBContext : DbContext
{
    public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
    {
        
    }

    public DbSet<Person> People {get; set;}
}
