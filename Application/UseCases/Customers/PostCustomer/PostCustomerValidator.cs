using Application.UseCases.Customers.CreateCustomer;
using FluentValidation;

namespace Application.UseCases.Customers.PostCustomer
{
    public class PostCustomerValidator : AbstractValidator<PostCustomerRequest>
    {
        public PostCustomerValidator()
        {
            RuleFor(X => X.Nombre)
                .NotEmpty().WithMessage("El nombre es obligatorio")
                .MaximumLength(20).WithMessage("El nombre no puede superar los 20 caracteres")
                .Matches(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$")
                .WithMessage("El nombre no puede contener numeros ni caracteres especiales.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es obligatorio")
                .EmailAddress().WithMessage("El email no tiene un formato valido.");
        }

    }
}
