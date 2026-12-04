using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using project_btvn.Models;

namespace project_btvn.Areas.Admin.Attributes
{
    public class CheckLogin: ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var isLoggedIn = context.HttpContext.Session.GetString("IsLoggedIn");
            if (string.IsNullOrEmpty(isLoggedIn) || isLoggedIn != "true")
            {
                context.Result = new RedirectToActionResult("Login", "Account", new { area = "Admin" });
                return;
            }

            if (!int.TryParse(context.HttpContext.Session.GetString("Id"), out var userId))
            {
                context.Result = new ForbidResult();
                return;
            }

            var controllerName = context.RouteData.Values["controller"]?.ToString();
            var actionName = context.RouteData.Values["action"]?.ToString();
            var isHome = string.Equals(controllerName, "Home", StringComparison.OrdinalIgnoreCase);
            var hasPermission = isHome || HasPermission(userId, controllerName, actionName);
            if (!hasPermission)
            {
                context.Result = new ForbidResult();
                return;
            }
            base.OnActionExecuting(context);
        }

        private static bool HasPermission(int userId, string? controllerName, string? actionName)
        {
            if (string.IsNullOrWhiteSpace(controllerName))
            {
                return false;
            }

            using var db = new MyDbContext();
            var menuController = controllerName;
            if (string.Equals(controllerName, "Products", StringComparison.OrdinalIgnoreCase)
                && string.Equals(actionName, "Categories", StringComparison.OrdinalIgnoreCase))
            {
                return (from menuUser in db.MenuUser
                        join menu in db.Menus on menuUser.MenuId equals menu.Id
                        where menuUser.UserId == userId
                            && (menu.Controller.ToLower() == "products" || menu.Controller.ToLower() == "categories")
                        select menu.Id).Any();
            }

            return (from menuUser in db.MenuUser
                    join menu in db.Menus on menuUser.MenuId equals menu.Id
                    where menuUser.UserId == userId && menu.Controller.ToLower() == menuController.ToLower()
                    select menu.Id).Any();
        }
    }
}
