using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace KINReservation.Web.Services
{
    public class FileService
    {
        private readonly IWebHostEnvironment _env;

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        // Simule l'enregistrement d'un fichier sur le serveur
        public async Task<string?> SaveFileAsync(IFormFile file, string sousDossier)
        {
            if (file == null || file.Length == 0)
                return null;

            var dossierUpload = Path.Combine(_env.WebRootPath, "uploads", sousDossier);
            Directory.CreateDirectory(dossierUpload);

            var nomFichier = Path.GetFileNameWithoutExtension(file.FileName) 
                             + "_" + Guid.NewGuid().ToString().Substring(0, 8) 
                             + Path.GetExtension(file.FileName);
            
            var cheminComplet = Path.Combine(dossierUpload, nomFichier);

            // Simuler l'écriture du fichier
            // Dans un vrai scénario, on utiliserait:
            // using (var stream = new FileStream(cheminComplet, FileMode.Create))
            // {
            //     await file.CopyToAsync(stream);
            // }

            // Pour la simulation, nous allons juste retourner le chemin relatif
            return $"/uploads/{sousDossier}/{nomFichier}";
        }
    }
}
