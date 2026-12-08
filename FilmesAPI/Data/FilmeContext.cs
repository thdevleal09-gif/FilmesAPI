using FilmesAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmesAPI.Data;

public class FilmeContext : DbContext
{
    public FilmeContext(DbContextOptions<FilmeContext> options) : base(options)
    {

    }
    public DbSet<Filmes> Filmes { get; set; }
    public DbSet<Cinema> Cinemas { get; set; }




}
