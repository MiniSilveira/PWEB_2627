using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyHotels.API.Entities;

namespace MyHotels.API.Data;

// O esquema é da Gestão (migrations). A API só descreve as mesmas tabelas e regras: NUNCA faz migrations.
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<ModoDisponibilizacao> ModosDisponibilizacao { get; set; }
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Morada> Moradas { get; set; }

    // Ficha 8
    public DbSet<Favorito> Favoritos { get; set; }
    public DbSet<ReservaItem> ReservaItens { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
    public DbSet<LinhaReserva> LinhasReserva { get; set; }

    // Aula C: o histórico das reservas.
    public DbSet<AcaoReserva> AcoesReserva { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Categoria>().HasIndex(c => c.Nome).IsUnique();

        builder.Entity<Produto>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_Produtos_PrecoBase", "[PrecoBase] > 0");
            t.HasCheckConstraint("CK_Produtos_TaxaIva", $"[TaxaIva] IN ({string.Join(", ", TaxasIva.Todas)})");
        });
        builder.Entity<Produto>().Property(p => p.TaxaIva).HasDefaultValue(TaxasIva.Reduzida);

        // Favoritos
        builder.Entity<Favorito>().HasKey(f => new { f.UtilizadorId, f.ProdutoId });
        builder.Entity<Favorito>().HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(f => f.UtilizadorId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<Favorito>().HasOne(f => f.Produto).WithMany()
            .HasForeignKey(f => f.ProdutoId).OnDelete(DeleteBehavior.Cascade);

        // "A minha reserva"
        builder.Entity<ReservaItem>().HasIndex(r => new { r.UtilizadorId, r.ProdutoId }).IsUnique();
        builder.Entity<ReservaItem>().HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(r => r.UtilizadorId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ReservaItem>().HasOne(r => r.Produto).WithMany()
            .HasForeignKey(r => r.ProdutoId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<ReservaItem>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_ReservaItens_Quantidade", "[Quantidade] > 0");
            t.HasCheckConstraint("CK_ReservaItens_Datas", "[CheckOut] > [CheckIn]");
        });

        // Reservas
        builder.Entity<Reserva>().HasIndex(r => r.Numero).IsUnique();
        builder.Entity<Reserva>().HasOne<ApplicationUser>().WithMany()
            .HasForeignKey(r => r.UtilizadorId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Reserva>().HasOne(r => r.MoradaFaturacao).WithMany()
            .HasForeignKey(r => r.MoradaFaturacaoId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Reserva>().ToTable(t => t.HasCheckConstraint("CK_Reservas_Total", "[Total] >= 0"));

        // Linhas
        builder.Entity<LinhaReserva>().HasOne(l => l.Reserva).WithMany(r => r.Linhas)
            .HasForeignKey(l => l.ReservaId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<LinhaReserva>().HasOne(l => l.Produto).WithMany()
            .HasForeignKey(l => l.ProdutoId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<LinhaReserva>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_LinhasReserva_QuantidadePedida", "[QuantidadePedida] > 0");
            t.HasCheckConstraint("CK_LinhasReserva_QuantidadeConfirmada",
                "[QuantidadeConfirmada] >= 0 AND [QuantidadeConfirmada] <= [QuantidadePedida]");
            t.HasCheckConstraint("CK_LinhasReserva_Datas", "[CheckOut] > [CheckIn]");
        });

        // Aula C: o histórico
        builder.Entity<AcaoReserva>().HasOne(a => a.Reserva).WithMany(r => r.Acoes)
            .HasForeignKey(a => a.ReservaId).OnDelete(DeleteBehavior.Cascade);
    }
}