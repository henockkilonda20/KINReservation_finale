using KINReservation.Web.Models;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace KINReservation.Web.Services
{
    public class PdfGeneratorService
    {
        // Simule la génération d'un fichier PDF de facture
        public async Task<string> GenererFacturePdf(Facture facture, Reservation reservation)
        {
            // Dans une application réelle, on utiliserait une librairie comme iTextSharp, QuestPDF ou une API de conversion HTML vers PDF.
            // Ici, nous allons simuler le contenu et le chemin du fichier.

            var contenuHtml = new StringBuilder();
            contenuHtml.Append("<html><head><title>Facture KIN Reservation</title>");
            contenuHtml.Append("<style>body { font-family: Arial, sans-serif; } .header { background-color: #9370DB; color: white; padding: 10px; text-align: center; } .details { margin-top: 20px; border: 1px solid #ccc; padding: 15px; } table { width: 100%; border-collapse: collapse; } th, td { border: 1px solid #ccc; padding: 8px; text-align: left; }</style>");
            contenuHtml.Append("</head><body>");
            
            contenuHtml.Append("<div class='header'><h1>FACTURE KIN RESERVATION</h1></div>");
            
            contenuHtml.Append($"<p><strong>Numéro de Facture:</strong> {facture.NumeroFacture}</p>");
            contenuHtml.Append($"<p><strong>Date d'Émission:</strong> {facture.DateEmission.ToShortDateString()}</p>");
            
            contenuHtml.Append("<div class='details'>");
            contenuHtml.Append("<h3>Détails de la Réservation</h3>");
            contenuHtml.Append($"<p><strong>Salle:</strong> {reservation.Salle?.NomSalle}</p>");
            contenuHtml.Append($"<p><strong>Période:</strong> Du {reservation.DateEvenementDebut.ToShortDateString()} au {reservation.DateEvenementFin.ToShortDateString()}</p>");
            contenuHtml.Append("</div>");

            contenuHtml.Append("<div class='details'>");
            contenuHtml.Append("<h3>Montant</h3>");
            contenuHtml.Append("<table>");
            contenuHtml.Append("<tr><th>Description</th><th>Montant (USD)</th></tr>");
            contenuHtml.Append($"<tr><td>Location de Salle</td><td>{facture.MontantTotalUSD:N2}</td></tr>");
            contenuHtml.Append($"<tr><td><strong>TOTAL PAYÉ</strong></td><td><strong>{facture.MontantTotalUSD:N2}</strong></td></tr>");
            contenuHtml.Append("</table>");
            contenuHtml.Append("</div>");

            contenuHtml.Append("<p style='margin-top: 30px; text-align: center;'>Merci d'avoir choisi KIN Reservation.</p>");
            contenuHtml.Append("</body></html>");

            // Simuler l'enregistrement du fichier sur le disque
            var cheminDossier = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "factures");
            Directory.CreateDirectory(cheminDossier);
            var nomFichier = $"Facture_{facture.NumeroFacture}.pdf";
            var cheminComplet = Path.Combine(cheminDossier, nomFichier);

            // Pour la simulation, nous allons créer un fichier texte avec le contenu HTML
            await File.WriteAllTextAsync(cheminComplet.Replace(".pdf", ".html"), contenuHtml.ToString());

            // Le chemin retourné est le chemin relatif pour l'accès web
            return $"/factures/{nomFichier.Replace(".pdf", ".html")}";
        }
    }
}
