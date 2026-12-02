using Microsoft.EntityFrameworkCore;

namespace TarefasAPI.Data;
public class TarefasAPIContext:DbContext
{
    public TarefasAPIContext(DbContextOptions<TarefasAPIContext> options) : base(options)
    {
        
    }

    public DbSet<Categoria> Categorias { get; set;}

    public DbSet<Tarefa> Tarefas { get; set;}

    // protected override void OnModelCreating(ModelBuilder modelBuilder)
    // {
    //     base.OnModelCreating(modelBuilder);
    // }
}