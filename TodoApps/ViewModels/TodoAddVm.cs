using System.ComponentModel.DataAnnotations;
using TodoApps.Enums;

namespace TodoApps.ViewModels
{
    public class TodoAddVm// singl resp
    {
        [Required (ErrorMessage ="libelle est obligatoire")]
        public String Libelle {  get; set; }
        [Required]
        public String Description { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateLimite { get; set; }
        [Required]
        public State Statut { get; set; }//todo , done, doing

    }
}
