using TodoApps.Enums;
using TodoApps.Models;
using TodoApps.ViewModels;

namespace TodoApps.mappers
{
    public class TodoMapper
    {
        public static Todo GetTodoFromTodoAddVM(TodoAddVm vm)
        {
            return new Todo
            {
                Libelle = vm.Libelle,
                Description = vm.Description,
                DateLimite = vm.DateLimite,
                Statut = vm.Statut

            };




            //deuxieme methode :
            // Todo todo = new Todo();
            // todo.Libelle = vm.Libelle;
            //todo.DateLimite = vm.DateLimite;
            //todo.Statut=vm.Statut;
            //todo.Description=vm.Description;
            //return todo;
        }
    }
}
