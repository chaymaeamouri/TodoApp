using System.ComponentModel.DataAnnotations;

namespace TodoApps.ViewModels
{
    public class TodoEditVm
    {
        public String Libelle { get; set; }
        public String Description { get; set; }
        public DateTime DateLimite { get; set; }
        public String Statut { get; set; }
    }
}
