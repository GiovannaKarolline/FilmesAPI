using FilmesAPI.Data.DTOs;
using FilmesAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmesAPI.Data
{
    public class FilmeContext : DbContext
    {
        public FilmeContext(DbContextOptions<FilmeContext> opts):base(opts){
            
        }

        public DbSet<Filme> Filme { get; set; }

        internal T Map<T>(CreateFilmeDTO filmeDTO)
        {
            throw new NotImplementedException();
        }
    }
}

