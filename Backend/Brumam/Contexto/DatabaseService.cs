using Brumam.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Brumam.Data
{
    public class DatabaseService : DbContext
    {
        public DatabaseService(DbContextOptions<DatabaseService> options)
      : base(options)
        {
        }

        public DbSet<Ajuste3D> Ajuste3D { get; set; }

        public DbSet<Carrito> Carrito { get; set; }

        public DbSet<Categoria> Categoria { get; set; }

        public DbSet<Color> Color { get; set; }

        public DbSet<DetalleCarrito> DetalleCarrito { get; set; }

        public DbSet<DetallePedido> DetallePedido { get; set; }

        public DbSet<DetalleProducto> DetalleProducto { get; set; }

        public DbSet<Devolucion> Devolucion { get; set; }

        public DbSet<Direccion> Direccion { get; set; }
        public DbSet<Envio> Envio { get; set; }

        public DbSet<ImagenProducto> ImagenProducto { get; set; }

        public DbSet<Inventario> Inventario { get; set; }

        public DbSet<ListaDeseos> ListaDeseos { get; set; }

        public DbSet<ListaDeseosProducto> ListaDeseosProducto { get; set; }

        public DbSet<MedidasCorporales> MedidasCorporales { get; set; }

        public DbSet<Modelo3D> Modelo3D { get; set; }

        public DbSet<MovimientoInventario> MovimientoInventario { get; set; }

        public DbSet<Notificacion> Notificacion { get; set; }

        public DbSet<Pago> Pago { get; set; }

        public DbSet<Pedido> Pedido { get; set; }

        public DbSet<Producto> Producto { get; set; }

        public DbSet<Proveedor> Proveedor { get; set; }

        public DbSet<Rol> Rol { get; set; }

        public DbSet<Talla> Talla { get; set; }

        public DbSet<Usuario> Usuario { get; set; }




        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            EntityConfiguration(modelBuilder);

            modelBuilder.Entity<Ajuste3D>()
                .Ignore(a => a.TallaRecomendada);
        }

        public void EntityConfiguration(ModelBuilder modelBuilder)
        {
            // Tabla Rol

            modelBuilder.Entity<Rol>().ToTable("Rol");
            modelBuilder.Entity<Rol>().HasKey(u => u.IdRol);
            modelBuilder.Entity<Rol>().Property(u => u.IdRol).HasColumnName("IdRol").ValueGeneratedOnAdd();
            modelBuilder.Entity<Rol>().Property(u => u.NombreRol).HasColumnName("NombreRol");
            modelBuilder.Entity<Rol>().Property(u => u.DescripcionRol).HasColumnName("DescripcionRol");
            modelBuilder.Entity<Rol>().Property(u => u.Estado).HasColumnName("Estado");
            
            // Tabla Usuario

            modelBuilder.Entity<Usuario>().ToTable("Usuario");
            modelBuilder.Entity<Usuario>().HasKey(u => u.IdUsuario);
            modelBuilder.Entity<Usuario>().Property(u => u.IdUsuario).HasColumnName("IdUsuario").ValueGeneratedOnAdd();
            modelBuilder.Entity<Usuario>().Property(u => u.Nombre).HasColumnName("Nombre");
            modelBuilder.Entity<Usuario>().Property(u => u.Apellido).HasColumnName("Apellido");
            modelBuilder.Entity<Usuario>().Property(u => u.Documento).HasColumnName("Documento");
            modelBuilder.Entity<Usuario>().Property(u => u.Correo).HasColumnName("Correo");
            modelBuilder.Entity<Usuario>().Property(u => u.Contraseña).HasColumnName("Contraseña");
            modelBuilder.Entity<Usuario>().Property(u => u.Telefono).HasColumnName("Telefono");
            modelBuilder.Entity<Usuario>().Property(u => u.FechaRegistro).HasColumnName("FechaRegistro");
            modelBuilder.Entity<Usuario>().Property(u => u.Estado).HasColumnName("Estado");

            // Tabla Categoria

            modelBuilder.Entity<Categoria>().ToTable("Categoria");
            modelBuilder.Entity<Categoria>().HasKey(u => u.IdCategoria);
            modelBuilder.Entity<Categoria>().Property(u => u.IdCategoria).HasColumnName("IdCategoria").ValueGeneratedOnAdd();
            modelBuilder.Entity<Categoria>().Property(u => u.NombreCategoria).HasColumnName("NombreCategoria");
            modelBuilder.Entity<Categoria>().Property(u => u.Descripcion).HasColumnName("Descripcion");

            // Tabla Producto

            modelBuilder.Entity<Producto>().ToTable("Producto");
            modelBuilder.Entity<Producto>().HasKey(u => u.IdProducto);
            modelBuilder.Entity<Producto>().Property(u => u.IdProducto).HasColumnName("IdProducto").ValueGeneratedOnAdd();
            modelBuilder.Entity<Producto>().Property(u => u.NombreProducto).HasColumnName("NombreProducto");
            modelBuilder.Entity<Producto>().Property(u => u.Descripcion).HasColumnName("Descripcion");
            modelBuilder.Entity<Producto>().Property(u => u.Precio).HasColumnName("Precio");
            modelBuilder.Entity<Producto>().Property(u => u.Estado).HasColumnName("Estado");
            modelBuilder.Entity<Producto>().Property(u => u.FechaCreacion).HasColumnName("FechaCreacion");
            modelBuilder.Entity<Producto>().Property(u => u.IdCategoria).HasColumnName("IdCategoria");


            // Tabla Talla

            modelBuilder.Entity<Talla>().ToTable("Talla");
            modelBuilder.Entity<Talla>().HasKey(u => u.IdTalla);
            modelBuilder.Entity<Talla>().Property(u => u.IdTalla).HasColumnName("IdTalla").ValueGeneratedOnAdd();
            modelBuilder.Entity<Talla>().Property(u => u.NombreTalla).HasColumnName("NombreTalla");
            modelBuilder.Entity<Talla>().Property(u => u.Estado).HasColumnName("Estado");


            // Tabla Inventario

            modelBuilder.Entity<Inventario>().ToTable("Inventario");
            modelBuilder.Entity<Inventario>().HasKey(u => u.IdInventario);
            modelBuilder.Entity<Inventario>().Property(u => u.IdInventario).HasColumnName("IdInventario").ValueGeneratedOnAdd();
            modelBuilder.Entity<Inventario>().Property(u => u.IdDetalleProducto).HasColumnName("IdDetalleProducto");
            modelBuilder.Entity<Inventario>().Property(u => u.StockActual).HasColumnName("StockActual");
            modelBuilder.Entity<Inventario>().Property(u => u.StockMinimo).HasColumnName("StockMinimo");
            modelBuilder.Entity<Inventario>().Property(u => u.StockMaximo).HasColumnName("StockMaximo");
            modelBuilder.Entity<Inventario>().Property(u => u.FechaActualizacion).HasColumnName("FechaActualizacion");

            // Tabla MedidasCorporales

            modelBuilder.Entity<MedidasCorporales>().ToTable("MedidasCorporales");
            modelBuilder.Entity<MedidasCorporales>().HasKey(u => u.IdMedidasCorporales);
            modelBuilder.Entity<MedidasCorporales>().Property(u => u.IdMedidasCorporales).HasColumnName("IdMedidasCorporales").ValueGeneratedOnAdd();
            modelBuilder.Entity<MedidasCorporales>().Property(u => u.Cintura).HasColumnName("Cintura");
            modelBuilder.Entity<MedidasCorporales>().Property(u => u.Cadera).HasColumnName("Cadera");
            modelBuilder.Entity<MedidasCorporales>().Property(u => u.Tiro).HasColumnName("Tiro");
            modelBuilder.Entity<MedidasCorporales>().Property(u => u.Estatura).HasColumnName("Estatura");
            modelBuilder.Entity<MedidasCorporales>().Property(u => u.Genero).HasColumnName("Genero");
            modelBuilder.Entity<MedidasCorporales>().Property(u => u.FechaRegistro).HasColumnName("FechaRegistro");
            modelBuilder.Entity<MedidasCorporales>().Property(u => u.IdUsuario).HasColumnName("IdUsuario");

            // Tabla Modelo3D

            modelBuilder.Entity<Modelo3D>().ToTable("Modelo3D");
            modelBuilder.Entity<Modelo3D>().HasKey(u => u.IdModelo3D);
            modelBuilder.Entity<Modelo3D>().Property(u => u.IdModelo3D).HasColumnName("IdModelo3D").ValueGeneratedOnAdd();
            modelBuilder.Entity<Modelo3D>().Property(u => u.NombreModelo).HasColumnName("NombreModelo");
            modelBuilder.Entity<Modelo3D>().Property(u => u.RutaArchivo).HasColumnName("RutaArchivo");
            modelBuilder.Entity<Modelo3D>().Property(u => u.Version).HasColumnName("Version");

            // Tabla Carrito

            modelBuilder.Entity<Carrito>().ToTable("Carrito");
            modelBuilder.Entity<Carrito>().Property(x => x.IdUsuario).HasColumnName("IdUsuario");
            modelBuilder.Entity<Carrito>().HasKey(u => u.IdCarrito);
            modelBuilder.Entity<Carrito>().Property(u => u.IdCarrito).HasColumnName("IdCarrito").ValueGeneratedOnAdd();
            modelBuilder.Entity<Carrito>().Property(u => u.FechaCreacion).HasColumnName("FechaCreacion");
            modelBuilder.Entity<Carrito>().Property(u => u.Estado).HasColumnName("Estado");

            // Tabla Pedido

            modelBuilder.Entity<Pedido>().ToTable("Pedido");
            modelBuilder.Entity<Pedido>().HasKey(u => u.IdPedido);
            modelBuilder.Entity<Pedido>().Property(u => u.IdPedido).HasColumnName("IdPedido").ValueGeneratedOnAdd();
            modelBuilder.Entity<Pedido>().Property(u => u.FechaPedido).HasColumnName("FechaPedido");
            modelBuilder.Entity<Pedido>().Property(u => u.EstadoPedido).HasColumnName("EstadoPedido");
            modelBuilder.Entity<Pedido>().Property(u => u.TotalPedido).HasColumnName("TotalPedido");
            modelBuilder.Entity<Pedido>().Property(u => u.IdUsuario).HasColumnName("IdUsuario");

            // Tabla Pago

            modelBuilder.Entity<Pago>().ToTable("Pago");
            modelBuilder.Entity<Pago>().HasKey(u => u.IdPago);
            modelBuilder.Entity<Pago>().Property(u => u.IdPago).HasColumnName("IdPago").ValueGeneratedOnAdd();
            modelBuilder.Entity<Pago>().Property(u => u.IdPedido).HasColumnName("IdPedido");
            modelBuilder.Entity<Pago>().Property(u => u.MetodoPago).HasColumnName("MetodoPago");
            modelBuilder.Entity<Pago>().Property(u => u.ReferenciaPago).HasColumnName("ReferenciaPago");
            modelBuilder.Entity<Pago>().Property(u => u.FechaPago).HasColumnName("FechaPago");
            modelBuilder.Entity<Pago>().Property(u => u.Monto).HasColumnName("Monto");
            modelBuilder.Entity<Pago>().Property(u => u.EstadoPago).HasColumnName("EstadoPago");

            // Tabla Envio

            modelBuilder.Entity<Envio>().ToTable("Envio");
            modelBuilder.Entity<Envio>().HasKey(u => u.IdEnvio);
            modelBuilder.Entity<Envio>().Property(u => u.IdPedido).HasColumnName("IdPedido");
            modelBuilder.Entity<Envio>().Property(u => u.IdDireccion).HasColumnName("IdDireccion");
            modelBuilder.Entity<Envio>().Property(u => u.IdEnvio).HasColumnName("IdEnvio").ValueGeneratedOnAdd();
            modelBuilder.Entity<Envio>().Property(u => u.EmpresaTransportadora).HasColumnName("EmpresaTransportadora");
            modelBuilder.Entity<Envio>().Property(u => u.NumeroGuia).HasColumnName("NumeroGuia");
            modelBuilder.Entity<Envio>().Property(u => u.FechaEnvio).HasColumnName("FechaEnvio");
            modelBuilder.Entity<Envio>().Property(u => u.FechaEntrega).HasColumnName("FechaEntrega");
            modelBuilder.Entity<Envio>().Property(u => u.EstadoEnvio).HasColumnName("EstadoEnvio");

            // Tabla Devolucion

            modelBuilder.Entity<Devolucion>().ToTable("Devolucion");
            modelBuilder.Entity<Devolucion>().HasKey(u => u.IdDevolucion);
            modelBuilder.Entity<Devolucion>().Property(u => u.IdDetallePedido).HasColumnName("IdDetallePedido");
            modelBuilder.Entity<Devolucion>().Property(u => u.IdDevolucion).HasColumnName("IdDevolucion").ValueGeneratedOnAdd();
            modelBuilder.Entity<Devolucion>().Property(u => u.Motivo).HasColumnName("Motivo");
            modelBuilder.Entity<Devolucion>().Property(u => u.FechaSolicitud).HasColumnName("FechaSolicitud");
            modelBuilder.Entity<Devolucion>().Property(u => u.EstadoDevolucion).HasColumnName("EstadoDevolucion");
            modelBuilder.Entity<Devolucion>().Property(u => u.Comentarios).HasColumnName("Comentarios");

            // Tabla Notificacion

            modelBuilder.Entity<Notificacion>().ToTable("Notificacion");
            modelBuilder.Entity<Notificacion>().HasKey(u => u.IdNotificacion);
            modelBuilder.Entity<Notificacion>().Property(u => u.IdNotificacion).HasColumnName("IdNotificacion").ValueGeneratedOnAdd();
            modelBuilder.Entity<Notificacion>().Property(u => u.Titulo).HasColumnName("Titulo");
            modelBuilder.Entity<Notificacion>().Property(u => u.Mensaje).HasColumnName("Mensaje");
            modelBuilder.Entity<Notificacion>().Property(u => u.TipoNotificacion).HasColumnName("TipoNotificacion");
            modelBuilder.Entity<Notificacion>().Property(u => u.FechaNotificacion).HasColumnName("FechaNotificacion");
            modelBuilder.Entity<Notificacion>().Property(u => u.Leido).HasColumnName("Leida");
            modelBuilder.Entity<Notificacion>().Property(u => u.IdUsuario).HasColumnName("IdUsuario");

            // Tabla ListaDeseos

            modelBuilder.Entity<ListaDeseos>().ToTable("ListaDeseos");
            modelBuilder.Entity<ListaDeseos>().HasKey(u => u.IdListaDeseos);
            modelBuilder.Entity<ListaDeseos>().Property(u => u.IdListaDeseos).HasColumnName("IdListaDeseos").ValueGeneratedOnAdd();
            modelBuilder.Entity<ListaDeseos>().Property(u => u.IdUsuario).HasColumnName("IdUsuario");


            // Tabla ListaDeseosProducto

            modelBuilder.Entity<ListaDeseosProducto>().ToTable("ListaDeseosProducto");
            modelBuilder.Entity<ListaDeseosProducto>().HasKey(u => u.IdListaDeseosProducto);
            modelBuilder.Entity<ListaDeseosProducto>().Property(u => u.IdListaDeseosProducto).HasColumnName("IdListaDeseosProducto").ValueGeneratedOnAdd();
            modelBuilder.Entity<ListaDeseosProducto>().Property(u => u.IdListaDeseos).HasColumnName("IdListaDeseos");
            modelBuilder.Entity<ListaDeseosProducto>().Property(u => u.IdProducto).HasColumnName("IdProducto");

            // Tabla ImagenProducto

            modelBuilder.Entity<ImagenProducto>().ToTable("ImagenProducto");
            modelBuilder.Entity<ImagenProducto>().HasKey(u => u.IdImagenProducto);
            modelBuilder.Entity<ImagenProducto>().Property(u => u.IdProducto).HasColumnName("IdProducto");
            modelBuilder.Entity<ImagenProducto>().Property(u => u.IdImagenProducto).HasColumnName("IdImagenProducto").ValueGeneratedOnAdd();
            modelBuilder.Entity<ImagenProducto>().Property(u => u.UrlImagen).HasColumnName("UrlImagen");
            modelBuilder.Entity<ImagenProducto>().Property(u => u.Descripcion).HasColumnName("Descripcion");

            // Tabla Color

            modelBuilder.Entity<Color>().ToTable("Color");
            modelBuilder.Entity<Color>().HasKey(u => u.IdColor);
            modelBuilder.Entity<Color>().Property(u => u.IdColor).HasColumnName("IdColor").ValueGeneratedOnAdd();
            modelBuilder.Entity<Color>().Property(u => u.NombreColor).HasColumnName("NombreColor");

            // Tabla MovimientoInventario

            modelBuilder.Entity<MovimientoInventario>().ToTable("MovimientoInventario");
            modelBuilder.Entity<MovimientoInventario>().HasKey(u => u.IdMovimientoInventario);
            modelBuilder.Entity<MovimientoInventario>().Property(u => u.IdMovimientoInventario).HasColumnName("IdMovimientoInventario").ValueGeneratedOnAdd();
            modelBuilder.Entity<MovimientoInventario>().Property(u => u.TipoMovimiento).HasColumnName("TipoMovimiento");
            modelBuilder.Entity<MovimientoInventario>().Property(u => u.Cantidad).HasColumnName("Cantidad");
            modelBuilder.Entity<MovimientoInventario>().Property(u => u.FechaMovimiento).HasColumnName("FechaMovimiento");
            modelBuilder.Entity<MovimientoInventario>().Property(u => u.Observacion).HasColumnName("Observacion");
            modelBuilder.Entity<MovimientoInventario>().Property(u => u.IdInventario).HasColumnName("IdInventario");

            // Tabla Ajuste3D

            modelBuilder.Entity<Ajuste3D>().ToTable("Ajuste3D");
            modelBuilder.Entity<Ajuste3D>().HasKey(u => u.IdAjuste3D);
            modelBuilder.Entity<Ajuste3D>().Property(u => u.IdAjuste3D).HasColumnName("IdAjuste3D").ValueGeneratedOnAdd();
            modelBuilder.Entity<Ajuste3D>().Property(u => u.FechaAjuste).HasColumnName("FechaAjuste");
            modelBuilder.Entity<Ajuste3D>().Property(u => u.PorcentajeAjuste).HasColumnName("PorcentajeAjuste");
            modelBuilder.Entity<Ajuste3D>().Property(u => u.TallaRecomendada).HasColumnName("TallaRecomendada");
            modelBuilder.Entity<Ajuste3D>().Property(u => u.Observaciones).HasColumnName("Observaciones");


            // Tabla Proveedor

            modelBuilder.Entity<Proveedor>().ToTable("Proveedor");
            modelBuilder.Entity<Proveedor>().HasKey(u => u.IdProveedor);
            modelBuilder.Entity<Proveedor>().Property(u => u.IdProveedor).HasColumnName("IdProveedor").ValueGeneratedOnAdd();
            modelBuilder.Entity<Proveedor>().Property(u => u.NombreProveedor).HasColumnName("NombreProveedor");
            modelBuilder.Entity<Proveedor>().Property(u => u.Empresa).HasColumnName("Empresa");
            modelBuilder.Entity<Proveedor>().Property(u => u.Correo).HasColumnName("Correo");
            modelBuilder.Entity<Proveedor>().Property(u => u.Telefono).HasColumnName("Telefono");
            modelBuilder.Entity<Proveedor>().Property(u => u.Direccion).HasColumnName("Direccion");

            // Tabla DetalleCarrito

            modelBuilder.Entity<DetalleCarrito>().ToTable("DetalleCarrito");
            modelBuilder.Entity<DetalleCarrito>().HasKey(u => u.IdDetalleCarrito);
            modelBuilder.Entity<DetalleCarrito>().Property(u => u.IdDetalleCarrito).HasColumnName("IdDetalleCarrito").ValueGeneratedOnAdd();
            modelBuilder.Entity<DetalleCarrito>().Property(u => u.Cantidad).HasColumnName("Cantidad");
            modelBuilder.Entity<DetalleCarrito>().Property(u => u.PrecioUnitario).HasColumnName("PrecioUnitario");

            // Tabla DetallePedido

            modelBuilder.Entity<DetallePedido>().ToTable("DetallePedido");
            modelBuilder.Entity<DetallePedido>().HasKey(u => u.IdDetallePedido);
            modelBuilder.Entity<DetallePedido>().Property(u => u.IdDetalleProducto).HasColumnName("IdDetalleProducto");
            modelBuilder.Entity<DetallePedido>().Property(u => u.IdDetallePedido).HasColumnName("IdDetallePedido").ValueGeneratedOnAdd();
            modelBuilder.Entity<DetallePedido>().Property(u => u.Cantidad).HasColumnName("Cantidad");
            modelBuilder.Entity<DetallePedido>().Property(u => u.PrecioUnitario).HasColumnName("PrecioUnitario");

            // Tabla Direccion

            modelBuilder.Entity<Direccion>().ToTable("Direccion");
            modelBuilder.Entity<Direccion>().HasKey(u => u.IdDireccion);
            modelBuilder.Entity<Direccion>().Property(u => u.IdDireccion).HasColumnName("IdDireccion").ValueGeneratedOnAdd();
            modelBuilder.Entity<Direccion>().Property(u => u.Departamento).HasColumnName("Departamento");
            modelBuilder.Entity<Direccion>().Property(u => u.Ciudad).HasColumnName("Ciudad");
            modelBuilder.Entity<Direccion>().Property(u => u.Barrio).HasColumnName("Barrio");
            modelBuilder.Entity<Direccion>().Property(u => u.DireccionCompleta).HasColumnName("DireccionCompleta");
            modelBuilder.Entity<Direccion>().Property(u => u.Complemento).HasColumnName("Complemento");
            modelBuilder.Entity<Direccion>().Property(u => u.CodigoPostal).HasColumnName("CodigoPostal");
            modelBuilder.Entity<Direccion>().Property(u => u.TipoDireccion).HasColumnName("TipoDireccion");
            // Tabla DetalleProducto

            modelBuilder.Entity<DetalleProducto>().ToTable("DetalleProducto");
            modelBuilder.Entity<DetalleProducto>().Property(u => u.IdProducto).HasColumnName("IdProducto");
            modelBuilder.Entity<DetalleProducto>().Property(u => u.IdTalla).HasColumnName("IdTalla");
            modelBuilder.Entity<DetalleProducto>().Property(u => u.IdColor).HasColumnName("IdColor");
            modelBuilder.Entity<DetalleProducto>().HasKey(u => u.IdDetalleProducto);
            modelBuilder.Entity<DetalleProducto>().Property(u => u.IdDetalleProducto).HasColumnName("IdDetalleProducto").ValueGeneratedOnAdd();
      




        }
    }
}