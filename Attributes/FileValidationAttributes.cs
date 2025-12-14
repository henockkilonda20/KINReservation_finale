using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace KINReservation.Web.Attributes
{
    /// <summary>
    /// Valide les extensions de fichier uploadé.
    /// </summary>
    public class AllowedExtensionsAttribute : ValidationAttribute
    {
        private readonly string[] _extensions;

        public AllowedExtensionsAttribute(string[] extensions)
        {
            _extensions = extensions ?? []; // C# 12 / .NET 8
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;

            // Si aucun fichier, on laisse [Required] gérer
            if (file == null)
            {
                return ValidationResult.Success;
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_extensions.Contains(ext))
            {
                var allowed = string.Join(", ", _extensions);
                var msg = ErrorMessage ?? $"Extension non autorisée. Extensions valides : {allowed}";
                return new ValidationResult(msg);
            }

            return ValidationResult.Success;
        }
    }

    /// <summary>
    /// Limite la taille maximale d'un fichier uploadé.
    /// </summary>
    public class MaxFileSizeAttribute : ValidationAttribute
    {
        private readonly long _maxFileSize;

        public MaxFileSizeAttribute(long maxFileSize)
        {
            _maxFileSize = maxFileSize;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;

            // Si aucun fichier, on laisse [Required] gérer
            if (file == null)
            {
                return ValidationResult.Success;
            }

            if (file.Length > _maxFileSize)
            {
                var msg = ErrorMessage ?? $"La taille maximale autorisée est de {_maxFileSize} octets.";
                return new ValidationResult(msg);
            }

            return ValidationResult.Success;
        }
    }
}
