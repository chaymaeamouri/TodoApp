using System.ComponentModel.DataAnnotations;
using TodoApps.Enums;
using TodoApps.ViewModels;

namespace TodoApps.Models
{
    public class Todo
    {
        public String Libelle { get; set; }
        public String Description { get; set; }
        public DateTime DateLimite { get; set; }
        public State Statut { get; set; }
       // public DateTime CreatedAt { get; set; }
    }
}
