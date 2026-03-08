using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Proyectocatering.AplicacionWeb.Models
{
    public class PlatoViewModel
    {
        public int IdPlato { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre del plato")]
        [StringLength(100, ErrorMessage = "El nombre no debe superar los 100 caracteres")]
        [Display(Name = "Nombre del Plato")]
        public string Nombre { get; set; } = "";

        [StringLength(300, ErrorMessage = "La descripción no debe superar los 300 caracteres")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "Ingrese el precio")]
        [Range(0.01, 9999.99, ErrorMessage = "Precio inválido (debe estar entre 0.01 y 9999.99)")]
        [DataType(DataType.Currency)]
        [Display(Name = "Precio")]
        public decimal Precio { get; set; }

        [Display(Name = "¿Activo?")]
        public bool Activo { get; set; } = true;

        [Required(ErrorMessage = "Seleccione un tipo de plato")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un tipo válido")]
        [Display(Name = "Tipo de Plato")]
        public int IdTipoPlato { get; set; }

        // Propiedad solo para mostrar el nombre del tipo en vistas
        [Display(Name = "Tipo de Plato")]
        public string? NombreTipoPlato { get; set; }

        // Ruta relativa de la imagen
        [Display(Name = "Imagen Actual")]
        public string? ImagenUrl { get; set; }

        // Imagen cargada desde formulario
        [DataType(DataType.Upload)]
        [Display(Name = "Nueva Imagen")]
        [MaxFileSize(5 * 1024 * 1024, ErrorMessage = "El tamaño máximo permitido es 5MB")]
        [AllowedExtensions(new string[] { ".jpg", ".jpeg", ".png" },
            ErrorMessage = "Solo se permiten archivos JPG, JPEG o PNG")]
        public IFormFile? Imagen { get; set; }
    }

    // Atributos personalizados para validación de archivos
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly int _maxFileSize;

        public MaxFileSizeAttribute(int maxFileSize)
        {
            _maxFileSize = maxFileSize;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is IFormFile file)
            {
                if (file.Length > _maxFileSize)
                {
                    return new ValidationResult(ErrorMessage);
                }
            }
            return ValidationResult.Success;
        }
    }

    public class AllowedExtensionsAttribute : ValidationAttribute
    {
        private readonly string[] _extensions;

        public AllowedExtensionsAttribute(string[] extensions)
        {
            _extensions = extensions;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is IFormFile file)
            {
                var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
                if (string.IsNullOrEmpty(extension) || !_extensions.Contains(extension))
                {
                    return new ValidationResult(ErrorMessage);
                }
            }
            return ValidationResult.Success;
        }
    }
}