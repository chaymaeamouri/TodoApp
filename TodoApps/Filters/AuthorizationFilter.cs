using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace TodoApps.Filters
{
    public class AuthorizationFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context); // Respecter La L. de Liskow
            
            if (context.HttpContext.Session.GetString("Login") == null)
            {
                context.Result = new RedirectResult("/Todos/add");
            }
        }
    }
}
