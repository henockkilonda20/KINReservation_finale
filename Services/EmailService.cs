using System.Threading.Tasks;

namespace KINReservation.Web.Services
{
    public class EmailService
    {
            public Task SendEmailAsync(
            string email, 
            string sujet, 
            string message, 
            string? cheminFichierAttache = null) // Type nullable
        {
            // Validation anti-null
            ArgumentNullException.ThrowIfNull(email);
            ArgumentNullException.ThrowIfNull(sujet);
            ArgumentNullException.ThrowIfNull(message);

            // Gestion sécurisée du fichier joint
            var pieceJointe = cheminFichierAttache ?? "Aucun fichier joint";
            
            Console.WriteLine($"Pièce jointe: {pieceJointe}");
            
            return Task.CompletedTask;
        }
    }    
}
   