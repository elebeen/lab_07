using lab_07.Models.Dtos;
using Newtonsoft.Json;

namespace lab_07.Middlewares;

public class ParameterValidation
{
    private readonly RequestDelegate _next;

    public ParameterValidation(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Method == HttpMethods.Post || context.Request.Method == HttpMethods.Put)
        {
            context.Request.EnableBuffering();

            var model = await DeserializeRequestBody(context);

            if (model == null)
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Cuerpo de la solicitud inválido o vacío.");
                return;
            }

            var validationErrors = ValidateModel(model);

            if (validationErrors.Any())
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync(string.Join("\n", validationErrors));
                return;
            }

            context.Request.Body.Position = 0;
        }

        await _next(context);
    }

    private async Task<object> DeserializeRequestBody(HttpContext context)
    {
        if (context.Request.ContentType == null ||
            !context.Request.ContentType.Contains("application/json"))
        {
            return null;
        }

        using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
        var body = await reader.ReadToEndAsync();

        context.Request.Body.Position = 0;

        if (string.IsNullOrWhiteSpace(body))
            return null;
        
        var dtoType = typeof(CreateProductoDto);

        return JsonConvert.DeserializeObject(body, dtoType);
    }

    private static List<string> ValidateModel(object model)
    {
        var errors = new List<string>();
        var properties = model.GetType().GetProperties();

        foreach (var property in properties)
        {
            var value = property.GetValue(model);

            if (value == null)
            {
                errors.Add($"El parámetro '{property.Name}' es obligatorio.");
            }
        }

        return errors;
    }
}