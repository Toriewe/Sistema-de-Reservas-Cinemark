using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ProyCinemark_ADO.Modelos;

public partial class IsilContext : DbContext
{
    public IsilContext()
    {
    }

    public IsilContext(DbContextOptions<IsilContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asiento> Asientos { get; set; }

    public virtual DbSet<CanalVentum> CanalVenta { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<ClienteAud> ClienteAuds { get; set; }

    public virtual DbSet<DetalleReserva> DetalleReservas { get; set; }

    public virtual DbSet<DetalleReservaAud> DetalleReservaAuds { get; set; }

    public virtual DbSet<EstadoSala> EstadoSalas { get; set; }

    public virtual DbSet<Funcion> Funcions { get; set; }

    public virtual DbSet<Genero> Generos { get; set; }

    public virtual DbSet<MedioPago> MedioPagos { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Pelicula> Peliculas { get; set; }

    public virtual DbSet<Reserva> Reservas { get; set; }

    public virtual DbSet<ReservaAud> ReservaAuds { get; set; }

    public virtual DbSet<Sala> Salas { get; set; }

    public virtual DbSet<Sede> Sedes { get; set; }

    public virtual DbSet<TipoProyeccion> TipoProyeccions { get; set; }

    public virtual DbSet<TipoReserva> TipoReservas { get; set; }

    public virtual DbSet<Ubigeo> Ubigeos { get; set; }

    public virtual DbSet<VwClientesUbigeo> VwClientesUbigeos { get; set; }

    public virtual DbSet<VwFuncione> VwFunciones { get; set; }

    public virtual DbSet<VwPagoRealizadoCliente> VwPagoRealizadoClientes { get; set; }

    public virtual DbSet<VwPeliculasGenero> VwPeliculasGeneros { get; set; }

    public virtual DbSet<VwReservasRealizadum> VwReservasRealizada { get; set; }

    public virtual DbSet<VwSalasSede> VwSalasSedes { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
       // conexion general
       // => optionsBuilder.UseSqlServer("Server=.;Database=GESTION_RESERVAS_CINEMARK;Integrated Security=True;TrustServerCertificate=True;");
       
       //conexion provisional 
        => optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=GESTION_RESERVAS_CINEMARK;Integrated Security=True;TrustServerCertificate=True;");
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asiento>(entity =>
        {
            entity.HasKey(e => e.CodigoAsiento);

            entity.ToTable("ASIENTO");

            entity.HasIndex(e => new { e.CodigoSede, e.CodigoSala, e.NumeroFila, e.NumeroColumna }, "UQ_ASIENTO_UBICACION").IsUnique();

            entity.Property(e => e.CodigoAsiento)
                .ValueGeneratedNever()
                .HasColumnName("codigo_asiento");
            entity.Property(e => e.CodigoSala).HasColumnName("codigo_sala");
            entity.Property(e => e.CodigoSede).HasColumnName("codigo_sede");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true, "DF_ASIENTO_estado")
                .HasColumnName("estado");
            entity.Property(e => e.NumeroColumna).HasColumnName("numero_columna");
            entity.Property(e => e.NumeroFila).HasColumnName("numero_fila");

            entity.HasOne(d => d.Sala).WithMany(p => p.Asientos)
                .HasForeignKey(d => new { d.CodigoSede, d.CodigoSala })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ASIENTO_SALA");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.CodigoUsuario);

            entity.ToTable("USUARIO");

            entity.HasIndex(e => e.UsuarioNombre)
                .IsUnique()
                .HasDatabaseName("UQ_USUARIO_usuario");

            entity.Property(e => e.CodigoUsuario)
                .HasColumnName("codigo_usuario");

            entity.Property(e => e.UsuarioNombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsRequired()
                .HasColumnName("usuario");

            entity.Property(e => e.ClaveHash)
                .HasMaxLength(32)
                .IsRequired()
                .HasColumnName("clave_hash");

            entity.Property(e => e.ClaveSal)
                .HasMaxLength(16)
                .IsRequired()
                .HasColumnName("clave_sal");

            entity.Property(e => e.IteracionesHash)
                .IsRequired()
                .HasColumnName("iteraciones_hash");

            entity.Property(e => e.Rol)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("CLIENTE")
                .IsRequired()
                .HasColumnName("rol");

            entity.Property(e => e.Estado)
                .HasDefaultValue(true)
                .HasColumnName("estado");

            entity.Property(e => e.FechaRegistro)
                .HasColumnType("datetime2(0)")
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_registro");
        });

        modelBuilder.Entity<CanalVentum>(entity =>
        {
            entity.HasKey(e => e.CodigoCanalVenta);

            entity.ToTable("CANAL_VENTA");

            entity.Property(e => e.CodigoCanalVenta)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_canal_venta");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true, "DF_CANAL_VENTA_estado")
                .HasColumnName("estado");
            entity.Property(e => e.NombreCanal)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nombre_canal");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.CodigoCliente);

            entity.ToTable("CLIENTE");

            entity.HasIndex(e => e.Dni, "UQ_CLIENTE_DNI").IsUnique();

            entity.Property(e => e.CodigoCliente)
                .ValueGeneratedNever()
                .HasColumnName("codigo_cliente");
            entity.Property(e => e.ApellCliente)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("apell_cliente");
            entity.Property(e => e.CodigoUbigeo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_ubigeo");
            entity.Property(e => e.CorreoCliente)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("correo_cliente");
            entity.Property(e => e.Dni)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DNI");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true, "DF_CLIENTE_estado")
                .HasColumnName("estado");
            entity.Property(e => e.FechaNaciCliente).HasColumnName("fecha_naci_cliente");
            entity.Property(e => e.NomCliente)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_cliente");
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sexo");
            entity.Property(e => e.TelCliente)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("tel_cliente");

            entity.HasOne(d => d.CodigoUbigeoNavigation).WithMany(p => p.Clientes)
                .HasForeignKey(d => d.CodigoUbigeo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CLIENTE_UBIGEO");
        });

        modelBuilder.Entity<ClienteAud>(entity =>
        {
            entity.HasKey(e => e.IdOperacion);

            entity.ToTable("CLIENTE_AUD");

            entity.Property(e => e.IdOperacion).HasColumnName("id_operacion");
            entity.Property(e => e.Accion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("accion");
            entity.Property(e => e.ApellCliente)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("apell_cliente");
            entity.Property(e => e.CodigoCliente).HasColumnName("codigo_cliente");
            entity.Property(e => e.CodigoUbigeo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_ubigeo");
            entity.Property(e => e.CorreoCliente)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("correo_cliente");
            entity.Property(e => e.Dni)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DNI");
            entity.Property(e => e.FechaAccion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_CLIENTE_AUD_FECHA")
                .HasColumnName("fecha_accion");
            entity.Property(e => e.FechaNaciCliente).HasColumnName("fecha_naci_cliente");
            entity.Property(e => e.NomCliente)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_cliente");
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sexo");
            entity.Property(e => e.TelCliente)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("tel_cliente");
        });

        modelBuilder.Entity<DetalleReserva>(entity =>
        {
            entity.HasKey(e => new { e.CodigoReserva, e.CodigoAsiento });

            entity.ToTable("DETALLE_RESERVA");

            entity.Property(e => e.CodigoReserva).HasColumnName("codigo_reserva");
            entity.Property(e => e.CodigoAsiento).HasColumnName("codigo_asiento");
            entity.Property(e => e.CodigoTipoReserva).HasColumnName("codigo_tipo_reserva");
            entity.Property(e => e.PrecioAsiento)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precio_asiento");

            entity.HasOne(d => d.CodigoAsientoNavigation).WithMany(p => p.DetalleReservas)
                .HasForeignKey(d => d.CodigoAsiento)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DETALLE_RESERVA_ASIENTO");

            entity.HasOne(d => d.CodigoReservaNavigation).WithMany(p => p.DetalleReservas)
                .HasForeignKey(d => d.CodigoReserva)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DETALLE_RESERVA_RESERVA");

            entity.HasOne(d => d.CodigoTipoReservaNavigation).WithMany(p => p.DetalleReservas)
                .HasForeignKey(d => d.CodigoTipoReserva)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DETALLE_RESERVA_TIPO");
        });

        modelBuilder.Entity<DetalleReservaAud>(entity =>
        {
            entity.HasKey(e => e.IdDetalleOperacion);

            entity.ToTable("DETALLE_RESERVA_AUD");

            entity.Property(e => e.IdDetalleOperacion).HasColumnName("id_detalle_operacion");
            entity.Property(e => e.Accion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("accion");
            entity.Property(e => e.CodigoAsiento).HasColumnName("codigo_asiento");
            entity.Property(e => e.CodigoReserva).HasColumnName("codigo_reserva");
            entity.Property(e => e.CodigoTipoReserva).HasColumnName("codigo_tipo_reserva");
            entity.Property(e => e.FechaAccion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_DETALLE_RESERVA_AUD_FECHA")
                .HasColumnName("fecha_accion");
            entity.Property(e => e.PrecioAsiento)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precio_asiento");
        });

        modelBuilder.Entity<EstadoSala>(entity =>
        {
            entity.HasKey(e => e.CodigoEstadoSala);

            entity.ToTable("ESTADO_SALA");

            entity.Property(e => e.CodigoEstadoSala)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_estado_sala");
            entity.Property(e => e.NombreEstado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nombre_estado");
        });

        modelBuilder.Entity<Funcion>(entity =>
        {
            entity.HasKey(e => e.CodigoFuncion);

            entity.ToTable("FUNCION");

            entity.Property(e => e.CodigoFuncion)
                .ValueGeneratedNever()
                .HasColumnName("codigo_funcion");
            entity.Property(e => e.CodigoPelicula).HasColumnName("codigo_pelicula");
            entity.Property(e => e.CodigoSala).HasColumnName("codigo_sala");
            entity.Property(e => e.CodigoSede).HasColumnName("codigo_sede");
            entity.Property(e => e.CodigoTipoProyeccion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_tipo_proyeccion");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true, "DF_FUNCION_estado")
                .HasColumnName("estado");
            entity.Property(e => e.FechaFuncion).HasColumnName("fecha_funcion");
            entity.Property(e => e.HoraFin)
                .HasPrecision(0)
                .HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio)
                .HasPrecision(0)
                .HasColumnName("hora_inicio");

            entity.HasOne(d => d.CodigoPeliculaNavigation).WithMany(p => p.Funcions)
                .HasForeignKey(d => d.CodigoPelicula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FUNCION_PELICULA");

            entity.HasOne(d => d.CodigoTipoProyeccionNavigation).WithMany(p => p.Funcions)
                .HasForeignKey(d => d.CodigoTipoProyeccion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FUNCION_TIPO_PROYECCION");

            entity.HasOne(d => d.Sala).WithMany(p => p.Funcions)
                .HasForeignKey(d => new { d.CodigoSede, d.CodigoSala })
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FUNCION_SALA");
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.CodigoGenero);

            entity.ToTable("GENERO");

            entity.Property(e => e.CodigoGenero)
                .ValueGeneratedNever()
                .HasColumnName("codigo_genero");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true, "DF_GENERO_estado")
                .HasColumnName("estado");
            entity.Property(e => e.TipoGenero)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("tipo_genero");
        });

        modelBuilder.Entity<MedioPago>(entity =>
        {
            entity.HasKey(e => e.CodigoMedioPago);

            entity.ToTable("MEDIO_PAGO");

            entity.Property(e => e.CodigoMedioPago)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_medio_pago");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true, "DF_MEDIO_PAGO_estado")
                .HasColumnName("estado");
            entity.Property(e => e.NombrePago)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nombre_pago");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => new { e.CodigoReserva, e.CodigoMedioPago });

            entity.ToTable("PAGO");

            entity.HasIndex(e => e.CodigoReserva, "UQ_PAGO_RESERVA").IsUnique();

            entity.Property(e => e.CodigoReserva).HasColumnName("codigo_reserva");
            entity.Property(e => e.CodigoMedioPago)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_medio_pago");
            entity.Property(e => e.EstadoPago).HasColumnName("estado_pago");
            entity.Property(e => e.FechaPago)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_PAGO_FECHA")
                .HasColumnName("fecha_pago");
            entity.Property(e => e.MontoPagado)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto_pagado");

            entity.HasOne(d => d.CodigoMedioPagoNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.CodigoMedioPago)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PAGO_MEDIO");

            entity.HasOne(d => d.CodigoReservaNavigation).WithOne(p => p.Pago)
                .HasForeignKey<Pago>(d => d.CodigoReserva)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PAGO_RESERVA");
        });

        modelBuilder.Entity<Pelicula>(entity =>
        {
            entity.HasKey(e => e.CodigoPelicula);

            entity.ToTable("PELICULA");

            entity.Property(e => e.CodigoPelicula)
                .ValueGeneratedNever()
                .HasColumnName("codigo_pelicula");
            entity.Property(e => e.Clasificacion).HasColumnName("clasificacion");
            entity.Property(e => e.CodigoGenero).HasColumnName("codigo_genero");
            entity.Property(e => e.DuracionPeliMin).HasColumnName("duracion_peli_min");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true, "DF_PELICULA_estado")
                .HasColumnName("estado");
            entity.Property(e => e.FechaEstreno).HasColumnName("fecha_estreno");
            entity.Property(e => e.NomPelicula)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nom_pelicula");
            entity.Property(e => e.Resumen)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("resumen");

            entity.HasOne(d => d.CodigoGeneroNavigation).WithMany(p => p.Peliculas)
                .HasForeignKey(d => d.CodigoGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PELICULA_GENERO");
        });

        modelBuilder.Entity<Reserva>(entity =>
        {
            entity.HasKey(e => e.CodigoReserva);

            entity.ToTable("RESERVA");

            entity.Property(e => e.CodigoReserva)
                .ValueGeneratedNever()
                .HasColumnName("codigo_reserva");
            entity.Property(e => e.CodigoCanalVenta)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_canal_venta");
            entity.Property(e => e.CodigoCliente).HasColumnName("codigo_cliente");
            entity.Property(e => e.CodigoFuncion).HasColumnName("codigo_funcion");
            entity.Property(e => e.EstadoReserva).HasColumnName("estado_reserva");
            entity.Property(e => e.FechaReserva)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_RESERVA_FECHA")
                .HasColumnName("fecha_reserva");
            entity.Property(e => e.MontoTotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto_total");

            entity.HasOne(d => d.CodigoCanalVentaNavigation).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.CodigoCanalVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RESERVA_CANAL");

            entity.HasOne(d => d.CodigoClienteNavigation).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.CodigoCliente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RESERVA_CLIENTE");

            entity.HasOne(d => d.CodigoFuncionNavigation).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.CodigoFuncion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RESERVA_FUNCION");
        });

        modelBuilder.Entity<ReservaAud>(entity =>
        {
            entity.HasKey(e => e.IdOperacion);

            entity.ToTable("RESERVA_AUD");

            entity.Property(e => e.IdOperacion).HasColumnName("id_operacion");
            entity.Property(e => e.Accion)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("accion");
            entity.Property(e => e.CodigoCanalVenta)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_canal_venta");
            entity.Property(e => e.CodigoCliente).HasColumnName("codigo_cliente");
            entity.Property(e => e.CodigoFuncion).HasColumnName("codigo_funcion");
            entity.Property(e => e.CodigoReserva).HasColumnName("codigo_reserva");
            entity.Property(e => e.EstadoReserva).HasColumnName("estado_reserva");
            entity.Property(e => e.FechaAccion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_RESERVA_AUD_FECHA")
                .HasColumnName("fecha_accion");
            entity.Property(e => e.FechaReserva)
                .HasPrecision(0)
                .HasColumnName("fecha_reserva");
            entity.Property(e => e.MontoTotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto_total");
        });

        modelBuilder.Entity<Sala>(entity =>
        {
            entity.HasKey(e => new { e.CodigoSede, e.CodigoSala });

            entity.ToTable("SALA");

            entity.Property(e => e.CodigoSede).HasColumnName("codigo_sede");
            entity.Property(e => e.CodigoSala).HasColumnName("codigo_sala");
            entity.Property(e => e.CapacidadTotal).HasColumnName("capacidad_total");
            entity.Property(e => e.Categoria)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("categoria");
            entity.Property(e => e.CodigoEstadoSala)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_estado_sala");

            entity.HasOne(d => d.CodigoEstadoSalaNavigation).WithMany(p => p.Salas)
                .HasForeignKey(d => d.CodigoEstadoSala)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SALA_ESTADO");

            entity.HasOne(d => d.CodigoSedeNavigation).WithMany(p => p.Salas)
                .HasForeignKey(d => d.CodigoSede)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SALA_SEDE");
        });

        modelBuilder.Entity<Sede>(entity =>
        {
            entity.HasKey(e => e.CodigoSede);

            entity.ToTable("SEDE");

            entity.Property(e => e.CodigoSede)
                .ValueGeneratedNever()
                .HasColumnName("codigo_sede");
            entity.Property(e => e.CodigoUbigeo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_ubigeo");
            entity.Property(e => e.DireccionSede)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("direccion_sede");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true, "DF_SEDE_estado")
                .HasColumnName("estado");
            entity.Property(e => e.NomSede)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_sede");
            entity.Property(e => e.TelSede)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("tel_sede");

            entity.HasOne(d => d.CodigoUbigeoNavigation).WithMany(p => p.Sedes)
                .HasForeignKey(d => d.CodigoUbigeo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SEDE_UBIGEO");
        });

        modelBuilder.Entity<TipoProyeccion>(entity =>
        {
            entity.HasKey(e => e.CodigoTipoProyeccion);

            entity.ToTable("TIPO_PROYECCION");

            entity.Property(e => e.CodigoTipoProyeccion)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_tipo_proyeccion");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true, "DF_TIPO_PROYECCION_estado")
                .HasColumnName("estado");
            entity.Property(e => e.NombreTipo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nombre_tipo");
        });

        modelBuilder.Entity<TipoReserva>(entity =>
        {
            entity.HasKey(e => e.CodigoTipoReserva);

            entity.ToTable("TIPO_RESERVA");

            entity.Property(e => e.CodigoTipoReserva).HasColumnName("codigo_tipo_reserva");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true, "DF_TIPO_RESERVA_estado")
                .HasColumnName("estado");
            entity.Property(e => e.NombreTipo)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nombre_tipo");
        });

        modelBuilder.Entity<Ubigeo>(entity =>
        {
            entity.HasKey(e => e.CodigoUbigeo);

            entity.ToTable("UBIGEO");

            entity.Property(e => e.CodigoUbigeo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_ubigeo");
            entity.Property(e => e.Departamento)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("departamento");
            entity.Property(e => e.Distrito)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("distrito");
            entity.Property(e => e.Estado)
                .HasDefaultValue(true, "DF_UBIGEO_estado")
                .HasColumnName("estado");
            entity.Property(e => e.Provincia)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("provincia");
        });

        modelBuilder.Entity<VwClientesUbigeo>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_CLIENTES_UBIGEO");

            entity.Property(e => e.ApellCliente)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("apell_cliente");
            entity.Property(e => e.CodigoCliente).HasColumnName("codigo_cliente");
            entity.Property(e => e.CodigoUbigeo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_ubigeo");
            entity.Property(e => e.CorreoCliente)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("correo_cliente");
            entity.Property(e => e.Departamento)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("departamento");
            entity.Property(e => e.Distrito)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("distrito");
            entity.Property(e => e.Dni)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DNI");
            entity.Property(e => e.FechaNaciCliente).HasColumnName("fecha_naci_cliente");
            entity.Property(e => e.NomCliente)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_cliente");
            entity.Property(e => e.Provincia)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("provincia");
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sexo");
            entity.Property(e => e.TelCliente)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("tel_cliente");
        });

        modelBuilder.Entity<VwFuncione>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_FUNCIONES");

            entity.Property(e => e.CodigoFuncion).HasColumnName("codigo_funcion");
            entity.Property(e => e.CodigoSala).HasColumnName("codigo_sala");
            entity.Property(e => e.FechaFuncion).HasColumnName("fecha_funcion");
            entity.Property(e => e.HoraFin)
                .HasPrecision(0)
                .HasColumnName("hora_fin");
            entity.Property(e => e.HoraInicio)
                .HasPrecision(0)
                .HasColumnName("hora_inicio");
            entity.Property(e => e.NomPelicula)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nom_pelicula");
            entity.Property(e => e.NomSede)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_sede");
            entity.Property(e => e.TipoProyeccion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("tipo_proyeccion");
        });

        modelBuilder.Entity<VwPagoRealizadoCliente>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_PAGO_REALIZADO_CLIENTE");

            entity.Property(e => e.ApellCliente)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("apell_cliente");
            entity.Property(e => e.CodigoCliente).HasColumnName("codigo_cliente");
            entity.Property(e => e.CodigoReserva).HasColumnName("codigo_reserva");
            entity.Property(e => e.EstadoPago).HasColumnName("estado_pago");
            entity.Property(e => e.FechaPago)
                .HasPrecision(0)
                .HasColumnName("fecha_pago");
            entity.Property(e => e.MontoPagado)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("monto_pagado");
            entity.Property(e => e.NomCliente)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nom_cliente");
            entity.Property(e => e.NombrePago)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nombre_pago");
        });

        modelBuilder.Entity<VwPeliculasGenero>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_PELICULAS_GENERO");

            entity.Property(e => e.Clasificacion).HasColumnName("clasificacion");
            entity.Property(e => e.CodigoPelicula).HasColumnName("codigo_pelicula");
            entity.Property(e => e.DuracionPeliMin).HasColumnName("duracion_peli_min");
            entity.Property(e => e.FechaEstreno).HasColumnName("fecha_estreno");
            entity.Property(e => e.NomPelicula)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nom_pelicula");
            entity.Property(e => e.NombreClasificacion)
                .HasMaxLength(22)
                .IsUnicode(false)
                .HasColumnName("nombre_clasificacion");
            entity.Property(e => e.Resumen)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("resumen");
            entity.Property(e => e.TipoGenero)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("tipo_genero");
        });

        modelBuilder.Entity<VwReservasRealizadum>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_RESERVAS_REALIZADA");

            entity.Property(e => e.ApellidoCliente)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("Apellido_Cliente");
            entity.Property(e => e.ClasificacionPelicula)
                .HasMaxLength(22)
                .IsUnicode(false)
                .HasColumnName("Clasificacion_Pelicula");
            entity.Property(e => e.CodigoReserva).HasColumnName("Codigo_Reserva");
            entity.Property(e => e.Dni)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("DNI");
            entity.Property(e => e.EstadoReserva)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("Estado_Reserva");
            entity.Property(e => e.FechaFuncion).HasColumnName("Fecha_Funcion");
            entity.Property(e => e.GeneroPelicula)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("Genero_Pelicula");
            entity.Property(e => e.HoraFin)
                .HasPrecision(0)
                .HasColumnName("Hora_Fin");
            entity.Property(e => e.HoraInicio)
                .HasPrecision(0)
                .HasColumnName("Hora_Inicio");
            entity.Property(e => e.MontoPago)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Monto_Pago");
            entity.Property(e => e.MontoReserva)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Monto_Reserva");
            entity.Property(e => e.NombreCliente)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Nombre_Cliente");
            entity.Property(e => e.NombreSede)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("Nombre_Sede");
            entity.Property(e => e.Pelicula)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.TelefonoCliente)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasColumnName("Telefono_Cliente");
        });

        modelBuilder.Entity<VwSalasSede>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("VW_SALAS_SEDES");

            entity.Property(e => e.CapacidadTotal).HasColumnName("capacidad_total");
            entity.Property(e => e.Categoria)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("categoria");
            entity.Property(e => e.CodigoSala).HasColumnName("codigo_sala");
            entity.Property(e => e.CodigoSede).HasColumnName("codigo_sede");
            entity.Property(e => e.CodigoUbigeo)
                .HasMaxLength(6)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("codigo_ubigeo");
            entity.Property(e => e.Departamento)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("departamento");
            entity.Property(e => e.Distrito)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("distrito");
            entity.Property(e => e.NomSede)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("nom_sede");
            entity.Property(e => e.NombreEstado)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("nombre_estado");
            entity.Property(e => e.Provincia)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("provincia");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
