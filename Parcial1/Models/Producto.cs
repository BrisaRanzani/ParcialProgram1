using System.ComponentModel.DataAnnotations;

namespace Parcial1.Models
{
    public class Producto
    {
        public Producto() { }

        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; }

        public int IdCategoria { get; set; }

        public Categoria? Categoria { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public double Precio { get; set; }

        [Required(ErrorMessage = "La marca es obligatoria")]
        public string Marca { get; set; } = string.Empty;

        public bool Favorito { get; set; }
    }
}
