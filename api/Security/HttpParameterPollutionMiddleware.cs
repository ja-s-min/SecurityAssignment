using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;

namespace api.Security;

public class HttpParameterPollutionMiddleware
{
    private readonly RequestDelegate _next;
    public HttpParameterPollutionMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext context)
    {
        
        var qs = QueryHelpers.ParseQuery(context.Request.QueryString.Value ?? "");
        foreach (var kvp in qs)
        {
            if (kvp.Value.Count > 1)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = $"Duplicate parameter '{kvp.Key}' is not allowed."
                });
                return;
            }
        }



        await _next(context);
    }
}
