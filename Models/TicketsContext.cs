using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SistemaTickets.Models;

public partial class TicketsContext : DbContext
{
    public TicketsContext()
    {
    }

    public TicketsContext(DbContextOptions<TicketsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CatTipoAplicacion> CatTipoAplicacions { get; set; }

    public virtual DbSet<CatTipoEstadoTicket> CatTipoEstadoTickets { get; set; }

    public virtual DbSet<CatTipoPrioridad> CatTipoPrioridads { get; set; }

    public virtual DbSet<CatTipoTicket> CatTipoTickets { get; set; }

    public virtual DbSet<Comentario> Comentarios { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    public virtual DbSet<TicketEstadosHistorico> TicketEstadosHistoricos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=tickets;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CatTipoAplicacion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__cat_tipo__3213E83F1A8BAA7B");

            entity.ToTable("cat_tipo_aplicacion");

            entity.HasIndex(e => e.Nombre, "UQ__cat_tipo__72AFBCC63FA2270F").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<CatTipoEstadoTicket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__cat_tipo__3213E83FF8B0932F");

            entity.ToTable("cat_tipo_estado_ticket");

            entity.HasIndex(e => e.Nombre, "UQ__cat_tipo__72AFBCC6C1068388").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<CatTipoPrioridad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__cat_tipo__3213E83F63AB7123");

            entity.ToTable("cat_tipo_prioridad");

            entity.HasIndex(e => e.Nombre, "UQ__cat_tipo__72AFBCC686EC27E4").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<CatTipoTicket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__cat_tipo__3213E83FCD110175");

            entity.ToTable("cat_tipo_ticket");

            entity.HasIndex(e => e.Nombre, "UQ__cat_tipo__72AFBCC644D533B5").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Comentario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__comentar__3213E83F6FFD917D");

            entity.ToTable("comentarios");

            entity.HasIndex(e => e.IdTicket, "idx_comentarios_ticket");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Comentario1).HasColumnName("comentario");
            entity.Property(e => e.CreadoEn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("creado_en");
            entity.Property(e => e.CreadoPor)
                .HasMaxLength(100)
                .HasColumnName("creado_por");
            entity.Property(e => e.IdTicket).HasColumnName("id_ticket");

            entity.HasOne(d => d.IdTicketNavigation).WithMany(p => p.Comentarios)
                .HasForeignKey(d => d.IdTicket)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ticket_comentario");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ticket__3213E83FB50D9B91");

            entity.ToTable("ticket");

            entity.HasIndex(e => e.IdAplicacion, "idx_ticket_app");

            entity.HasIndex(e => e.IdEstado, "idx_ticket_estado");

            entity.HasIndex(e => e.CreadoEn, "idx_ticket_fecha");

            entity.HasIndex(e => e.IdPrioridad, "idx_ticket_prioridad");

            entity.HasIndex(e => e.IdTipo, "idx_ticket_tipo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActualizadoEn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("actualizado_en");
            entity.Property(e => e.AsignadoA)
                .HasMaxLength(100)
                .HasColumnName("asignado_a");
            entity.Property(e => e.CreadoEn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("creado_en");
            entity.Property(e => e.CreadoPor)
                .HasMaxLength(100)
                .HasColumnName("creado_por");
            entity.Property(e => e.Descripcion).HasColumnName("descripcion");
            entity.Property(e => e.IdAplicacion).HasColumnName("id_aplicacion");
            entity.Property(e => e.IdEstado).HasColumnName("id_estado");
            entity.Property(e => e.IdPrioridad).HasColumnName("id_prioridad");
            entity.Property(e => e.IdTipo).HasColumnName("id_tipo");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .HasColumnName("titulo");

            entity.HasOne(d => d.IdAplicacionNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.IdAplicacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ticket_aplicacion");

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.IdEstado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ticket_estado");

            entity.HasOne(d => d.IdPrioridadNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.IdPrioridad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ticket_prioridad");

            entity.HasOne(d => d.IdTipoNavigation).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.IdTipo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ticket_tipo");
        });

        modelBuilder.Entity<TicketEstadosHistorico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ticket_e__3213E83F2C547095");

            entity.ToTable("ticket_estados_historico");

            entity.HasIndex(e => e.IdTicket, "idx_estado_historico");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CambiadoEn)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("cambiado_en");
            entity.Property(e => e.CambiadoPor)
                .HasMaxLength(100)
                .HasColumnName("cambiado_por");
            entity.Property(e => e.IdEstadoAnterior).HasColumnName("id_estado_anterior");
            entity.Property(e => e.IdEstadoNuevo).HasColumnName("id_estado_nuevo");
            entity.Property(e => e.IdTicket).HasColumnName("id_ticket");

            entity.HasOne(d => d.IdEstadoAnteriorNavigation).WithMany(p => p.TicketEstadosHistoricoIdEstadoAnteriorNavigations)
                .HasForeignKey(d => d.IdEstadoAnterior)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ticket_estado_anterior");

            entity.HasOne(d => d.IdEstadoNuevoNavigation).WithMany(p => p.TicketEstadosHistoricoIdEstadoNuevoNavigations)
                .HasForeignKey(d => d.IdEstadoNuevo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ticket_estado_nuevo");

            entity.HasOne(d => d.IdTicketNavigation).WithMany(p => p.TicketEstadosHistoricos)
                .HasForeignKey(d => d.IdTicket)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ticket_historico");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
