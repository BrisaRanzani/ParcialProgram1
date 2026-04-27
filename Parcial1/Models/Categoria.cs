using System.ComponentModel.DataAnnotations;

namespace Parcial1.Models
{
    public class Categoria
    {
        public Categoria()
        {
        }
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        public string Nombre { get; set; }
    }
}
