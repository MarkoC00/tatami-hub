using FluentValidation;

namespace Diplomski.Prezentacija.Endpoints;

public static class ValidationExtensions
{
    public static RouteHandlerBuilder WithValidation<T>(this RouteHandlerBuilder builder)
        => builder.AddEndpointFilter(async (ctx, next) =>
        {
            var validator = ctx.HttpContext.RequestServices.GetService<IValidator<T>>();
            var dto = ctx.Arguments.OfType<T>().FirstOrDefault();
            if (validator != null && dto != null)
            {
                var result = await validator.ValidateAsync(dto);
                if (!result.IsValid)
                    return Results.ValidationProblem(result.ToDictionary());
            }
            return await next(ctx);
        });
}
