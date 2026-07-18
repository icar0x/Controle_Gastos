using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Domain;

namespace ControleGastos.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Pessoa> Pessoas { get; set; }
    public DbSet<Transacao> Transacoes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // RF: deletar uma pessoa apaga todas as suas transacoes
        modelBuilder.Entity<Transacao>()
            .HasOne(t => t.Pessoa)
            .WithMany(p => p.Transacoes)
            .HasForeignKey(t => t.PessoaId)
            .OnDelete(DeleteBehavior.Cascade);


        modelBuilder.Entity<Transacao>()
            .Property(t => t.Tipo)
            .HasConversion<string>();
      

        // Regra de negocio: valor da transacao sempre positivo
        modelBuilder.Entity<Transacao>()
            .ToTable(t => t.HasCheckConstraint("CK_Transacao_Valor_Positivo", "\"Valor\" > 0"));
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var agora = DateTime.UtcNow;

        foreach (var entrada in ChangeTracker.Entries<Pessoa>())
        {
            if (entrada.State == EntityState.Added)
                entrada.Entity.CriadoEm = agora;

            if (entrada.State == EntityState.Added || entrada.State == EntityState.Modified)
                entrada.Entity.AtualizadoEm = agora;
        }

        foreach (var entrada in ChangeTracker.Entries<Transacao>())
        {
            if (entrada.State == EntityState.Added)
                entrada.Entity.CriadoEm = agora;
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}