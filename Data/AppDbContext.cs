using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ValeAtivos324118333.Models;

namespace ValeAtivos324118333.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
        public DbSet<Equipamento> Equipamentos => Set<Equipamento>();
        
        
    }
}