using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace HalloDoc.Controllers
{
    public class CheckAccess : ActionFilterAttribute, IAuthorizationFilter
    {
        public string _role;

        public CheckAccess(string role)
        {
            _role = role;
        }
        #region CheckAccessOrNot
        public void OnAuthorization(AuthorizationFilterContext filterContext)
        {
            var rd = filterContext.RouteData;

            string currentAction = rd.Values["action"].ToString();
            string currentController = rd.Values["controller"].ToString();

            if (filterContext.HttpContext.Session.GetString("UserID") == null)
            {
                filterContext.Result = new RedirectResult("~/Login/PatientLoginPage");
            }

            if (filterContext.HttpContext.Session.GetString("role") != null)
            {
                if (_role != filterContext.HttpContext.Session.GetString("role").ToString())
                {
                    filterContext.Result = new RedirectResult("~/Home/AccessDenied");
                }
            }
        }
        #endregion

        #region cache

        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            filterContext.HttpContext.Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            filterContext.HttpContext.Response.Headers["Expires"] = "-1";
            filterContext.HttpContext.Response.Headers["Pragma"] = "no-cache";
            base.OnResultExecuting(filterContext);
        }   
        #endregion
    }
}
