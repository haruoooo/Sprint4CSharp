using Microsoft.EntityFrameworkCore;
using RiscoApostaV2.Model.Entidades;

namespace RiscoApostaV2.Data.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<AtendimentoConsulta> AtendimentosConsulta => Set<AtendimentoConsulta>();
    public DbSet<EventoRisco> EventosRisco => Set<EventoRisco>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(e =>
        {
            e.ToTable("APP_USER");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedOnAdd();
            e.Property(x => x.Nome).IsRequired().HasMaxLength(120);
            e.Property(x => x.Email).HasMaxLength(200);
            e.Property(x => x.DataCadastro).HasColumnType("DATE");
        });

        modelBuilder.Entity<AtendimentoConsulta>(e =>
        {
            e.ToTable("ATENDIMENTO_CONSULTA");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedOnAdd();
            e.Property(x => x.Profissional).IsRequired().HasMaxLength(120);
            e.Property(x => x.DataHora).HasColumnType("DATE");
            e.Property(x => x.Observacoes).HasMaxLength(2000);

            e.HasOne(x => x.AppUser)
             .WithMany(a => a.Atendimentos) 
             .HasForeignKey(x => x.AppUserId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EventoRisco>(e =>
        {
            e.ToTable("EVENTO_RISCO");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedOnAdd();
            e.Property(x => x.Tipo).IsRequired().HasMaxLength(60);
            e.Property(x => x.DataHora).HasColumnType("DATE");
            e.Property(x => x.Descricao).HasMaxLength(2000);

            e.HasOne(x => x.AppUser)
             .WithMany(a => a.EventosRisco)
             .HasForeignKey(x => x.AppUserId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
