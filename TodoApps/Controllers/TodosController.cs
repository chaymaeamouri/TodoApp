using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text.Json;
using TodoApps.mappers;
using TodoApps.Models;
using TodoApps.services;
using TodoApps.ViewModels;
using TodoApps.Filters;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace TodoApps.Controllers
{
    [FileLoggingFilter]
    
    public class TodosController : Controller
    {
        ISessionManagerService session;// injection de dep
        public TodosController(ISessionManagerService session)
        {
            this.session = session;
        }
        
        public IActionResult Index()
        {
            
            List<Todo> list = session.Get<List<Todo>>("todos", HttpContext);
            ViewBag.count = list.Count;
            return View();
        }
        public IActionResult Add()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Add(TodoAddVm vm)
        {
            if (!ModelState.IsValid) 
            {
                return View();
            }
            List<Todo> list;
            if (HttpContext.Session.GetString("todos") == null)
            {
                list = new List<Todo>();

            }
            else 
            {
                //j'ai deja des todos dans la list 
                list = session.Get<List<Todo>>("todos", HttpContext);
            }


            Todo todo = TodoMapper.GetTodoFromTodoAddVM(vm);
            list.Add(todo);

            //Couplage faible ---> une classe x doit etre capable d'utiliser une classe y sans l'appeler ,sans utiliser sans nom
            //D= injection de dep + liaison avec les abstraction
            session.Add("todos",list, HttpContext);

            return RedirectToAction(nameof(Index));
        }
        
        
    }
}
