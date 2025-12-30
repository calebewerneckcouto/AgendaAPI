using Microsoft.EntityFrameworkCore;
using AgendaAPI.Models;

namespace AgendaAPI.Data
{
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options) : base(options) { }

        public DbSet<Compromisso> Compromissos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurações do modelo
            modelBuilder.Entity<Compromisso>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                // Configura o Id como SERIAL (compatível com PostgreSQL antigo)
                entity.Property(e => e.Id)
                    .UseIdentityColumn(); // Esta é a configuração correta
                
                entity.Property(e => e.Titulo)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(e => e.Descricao)
                    .IsRequired()
                    .HasMaxLength(500);
                
                entity.Property(e => e.DataHora)
                    .IsRequired();
                
                entity.Property(e => e.Local)
                    .IsRequired()
                    .HasMaxLength(200);
                
                entity.Property(e => e.Contato)
                    .HasMaxLength(100);
                
                entity.Property(e => e.Concluido)
                    .HasDefaultValue(false);
                
                entity.Property(e => e.DataCriacao)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");
            });

            // Índices
            modelBuilder.Entity<Compromisso>()
                .HasIndex(c => c.DataHora);
        }
    }
}