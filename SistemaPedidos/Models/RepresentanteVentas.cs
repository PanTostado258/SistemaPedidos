using System.ComponentModel.DataAnnotations;

namespace SistemaPedidos.Models
{
    public class RepresentanteVentas
    {
        [Required(ErrorMessage = "El número de empleado es obligatorio")]
        [Display(Name = "Número de Empleado")]
        [StringLength(10, ErrorMessage = "El número de empleado no puede exceder 10 caracteres")]
        public string NumEmpl { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [Display(Name = "Nombre Completo")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La edad es obligatoria")]
        [Range(18, 120, ErrorMessage = "La edad debe ser mayor o igual a 18 años")]
        [Display(Name = "Edad")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "El cargo es obligatorio")]
        [StringLength(50, ErrorMessage = "El cargo no puede exceder 50 caracteres")]
        [Display(Name = "Cargo")]
        public string Cargo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de contrato es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de Contrato")]
        public DateTime FechaContrato { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "La cuota es obligatoria")]
        [Range(0.01, 9999999.99, ErrorMessage = "La cuota debe ser mayor a 0")]
        [DataType(DataType.Currency)]
        [Display(Name = "Cuota")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
        public decimal Cuota { get; set; }

        [Required(ErrorMessage = "Las ventas son obligatorias")]
        [Range(0, 9999999.99, ErrorMessage = "Las ventas no pueden ser negativas")]
        [DataType(DataType.Currency)]
        [Display(Name = "Ventas")]
        [DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
        public decimal Ventas { get; set; }
    }
}