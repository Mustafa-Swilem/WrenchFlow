using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using WrenchFlow.API.Extensions;
using WrenchFlow.BLL.Services.Interfaces;

namespace WrenchFlow.API.Filters;

public class ActivityLogFilter : IAsyncActionFilter
{
    private readonly IActivityLogService _logs;

    public ActivityLogFilter(IActivityLogService logs) => _logs = logs;

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executed = await next();

        var http = context.HttpContext;
        var method = http.Request.Method;

        
        if (HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method))
            return;

        
        if (executed.Exception != null)
            return;

       
        if (executed.Result is IStatusCodeActionResult { StatusCode: >= 400 })
            return;

       
        if (http.User.Identity?.IsAuthenticated != true)
            return;

        try
        {
            var controller = context.RouteData.Values["controller"];
            var action = context.RouteData.Values["action"];

            await _logs.LogAsync(
                http.User.GetUserId(),
                $"{controller}.{action}",
                $"{method} {http.Request.Path}");
        }
        catch
        {
            
        }
    }
}