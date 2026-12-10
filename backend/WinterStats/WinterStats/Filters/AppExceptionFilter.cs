using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using WinterStats.Model.Exceptions;

namespace WinterStats.Filters;

public class AppExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is AppException appEx)
        {
            context.Result = new ObjectResult(new { message = appEx.Message })
            {
                StatusCode = appEx.StatusCode
            };
            context.ExceptionHandled = true;
        }
    }
}
