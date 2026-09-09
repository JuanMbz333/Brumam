    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace Brumam.Entidades
    {
        [Table("DetalleCarrito")]
        public class DetalleCarrito
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int IdDetalleCarrito { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "El IdCarrito debe ser mayor a 0.")]
            public int IdCarrito { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "El IdDetalleProducto debe ser mayor a 0.")]
            public int IdDetalleProducto { get; set; }

            [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
            public int Cantidad { get; set; }

            [Range(0.01, 999999999.99, ErrorMessage = "El precio unitario debe ser mayor a 0.")]
            [Column(TypeName = "decimal(18,2)")]
            public decimal PrecioUnitario { get; set; }
        }
    }
