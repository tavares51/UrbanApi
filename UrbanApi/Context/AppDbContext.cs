using Microsoft.EntityFrameworkCore;
using UrbanApi.Models;

namespace UrbanApi.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Setor) // Um usuário pertence a um setor
                .WithMany(s => s.Usuarios) // Um setor tem muitos usuários
                .HasForeignKey(u => u.SetorId)
                .OnDelete(DeleteBehavior.Restrict); // Evita deleção em cascata

            modelBuilder.Entity<Setor>()
                .HasOne(s => s.Categoria) // Um Setor tem uma Categoria
                .WithOne(c => c.Setor)    // Uma Categoria pertence a um Setor
                .HasForeignKey<Setor>(s => s.CategoriaId) // CategoriaId é a FK
                .OnDelete(DeleteBehavior.Restrict); // Evita deleção em cascata

            modelBuilder.Entity<Chamado>()
                .HasOne(c => c.Categoria)
                .WithMany()
                .HasForeignKey(c => c.CategoriaId)
                .IsRequired(false);
        }

        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Categoria> Categoria { get; set; }
        public DbSet<Setor> Setor { get; set; }
        public DbSet<Chamado> Chamado { get; set; }
        public DbSet<HistoricoStatus> HistoricoStatus { get; set; }
    }
}
