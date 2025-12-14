using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace TodoApps.Filters
{
    public class FileLoggingFilter : ActionFilterAttribute
    {
        private readonly string _logFilePath;

        public FileLoggingFilter()
        {
            // Chemin du fichier de log dans le dossier wwwroot/logs
            var logDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "logs");
            
            // Créer le dossier s'il n'existe pas
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
            
            // Nom du fichier avec la date du jour
            var fileName = $"log_{DateTime.Now:yyyy-MM-dd}.txt";
            _logFilePath = Path.Combine(logDirectory, fileName);
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            base.OnActionExecuted(context);
            
            try
            {
                // Récupérer les informations
                var dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var login = context.HttpContext.Session?.GetString("Login") ?? "Anonymous";
                var controller = context.RouteData.Values["controller"]?.ToString() ?? "Unknown";
                var action = context.RouteData.Values["action"]?.ToString() ?? "Unknown";
                
                // Formater la ligne de log : Date/Heure – Login User – Nom Contrôleur – Nom Action
                var logLine = $"{dateTime} – {login} – {controller} – {action}{Environment.NewLine}";
                
                // Écrire dans le fichier (append mode)
                File.AppendAllText(_logFilePath, logLine, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                // En cas d'erreur, logger dans les logs système
                var logger = context.HttpContext.RequestServices.GetService<ILogger<FileLoggingFilter>>();
                logger?.LogError(ex, "Erreur lors de l'écriture dans le fichier de log");
            }
        }
    }
}

