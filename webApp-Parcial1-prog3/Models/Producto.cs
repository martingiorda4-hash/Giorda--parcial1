using System.ComponentModel.DataAnnotations;

namespace webApp_Parcial1_prog3.Models
{
    public class Producto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
        public string Nombre { get; set; } = string.Empty;
        [Required]
        public int CategoriaId { get; set; }
        [Required(ErrorMessage = "El precio del producto es obligatorio.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal Precio { get; set; }
        [Required(ErrorMessage = "La marca del producto es obligatoria.")]
        public string Marca { get; set; }
        
        public bool Favorito { get; set; }  
        public Categoria? Categoria { get; set; }
    }
}
