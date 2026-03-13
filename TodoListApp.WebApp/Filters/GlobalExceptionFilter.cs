using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace TodoListApp.WebApp.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> logger;
    private readonly IModelMetadataProvider modelMetadataProvider;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger, IModelMetadataProvider modelMetadataProvider)
    {
        this.logger = logger;
        this.modelMetadataProvider = modelMetadataProvider;
    }

    public void OnException(ExceptionContext context)
    {
        var controllerName = context.RouteData.Values["controller"];
        var actionName = context.RouteData.Values["action"];

        this.logger.LogError(context.Exception, "Unhandled exception in {Controller}/{Action}. Message: {Message}",
            controllerName, actionName, context.Exception.Message);

        if (context.HttpContext.Request.Method == "GET")
        {
            context.Result = new RedirectToActionResult("Error", "Home", null);
        }
        else
        {
            var result = new ViewResult { ViewName = actionName?.ToString() };

            var viewData = new ViewDataDictionary(this.modelMetadataProvider, context.ModelState);
            viewData.ModelState.AddModelError(string.Empty, "An unexpected error occurred while communicating with the server. Please try again.");

            result.ViewData = viewData;
            context.Result = result;
        }

        context.ExceptionHandled = true;
    }
}
