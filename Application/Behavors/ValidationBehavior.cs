using Application.Base;
using FluentValidation;
using MediatR;
using System.Net;

namespace Application.Behaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!_validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);

            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            if (!failures.Any())
                return await next();

            var errorMessage = string.Join(" | ",
                failures.Select(x => x.ErrorMessage));

            var responseType = typeof(TResponse);

            if (responseType.IsGenericType &&
                responseType.GetGenericTypeDefinition() == typeof(ResponseBase<>))
            {
                var response = Activator.CreateInstance(responseType);

                responseType.GetProperty(nameof(ResponseBase<object>.StatusCode))
                    ?.SetValue(response, HttpStatusCode.BadRequest);

                responseType.GetProperty(nameof(ResponseBase<object>.Message))
                    ?.SetValue(response, errorMessage);

                responseType.GetProperty(nameof(ResponseBase<object>.Data))
                    ?.SetValue(response, null);

                return (TResponse)response!;
            }

            throw new InvalidOperationException(
                $"El tipo de respuesta {responseType.Name} no hereda de ResponseBase<T>.");
        }
    }
}
