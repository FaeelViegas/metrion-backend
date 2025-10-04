using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ProdM.Api.Auth;

public class ApiKeyAttribute : Attribute, IAsyncActionFilter
{
    private const string ApiKeyName = "apikey";
    private const string ApiKeySocket = "oTrY0ANPgFIQYQULeTUKoZCaxXJIgXNN";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (!context.HttpContext.Request.Query.TryGetValue(ApiKeyName, out var extractedApiKey))
        {
            context.Result = new ContentResult()
            {
                StatusCode = 401,
                Content = "ApiKey não encontrada"
            };
            return;
        }


        if (!ApiKeySocket.Equals(extractedApiKey))
        {
            context.Result = new ContentResult()
            {
                StatusCode = 403,
                Content = "Acesso negado!"
            };
            return;
        }

        await next();
    }

    public static string GetApiKey()
    {
        return ApiKeySocket;
    }
}