using Application.Base;
using Application.Dtos;
using Domain.Base.Interfaces;
using Domain.Entities;
using MediatR;
using System.Net;


namespace Application.UseCases.Customers.CreateCustomer
{
    public class PostCustomerCommand : IRequestHandler<PostCustomerRequest, ResponseBase<PostCustomerResponse>>
    {
        private readonly IRepositoryGeneric<Customer> _repositoryGeneric;


        public PostCustomerCommand(IRepositoryGeneric<Customer> repositoryGeneric)
        {
            _repositoryGeneric = repositoryGeneric;
        }

        public async Task<ResponseBase<PostCustomerResponse>> Handle(
           PostCustomerRequest request,
           CancellationToken cancellationToken)
        {
            try
            {
                var customersWithSameEmail = await _repositoryGeneric.FindBy(x => x.Email == request.Email);

                if (customersWithSameEmail.Any())
                {
                    return new ResponseBase<PostCustomerResponse>
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Data = null,
                        Message = "Ya existe un cliente con ese email"
                    };
                }

                var customer = new Customer
                {
                    Id = Guid.NewGuid(),
                    Nombre = request.Nombre,
                    Email = request.Email,
                    Activo = request.Active,
                    CreatedAt = DateTime.UtcNow
                };

                _repositoryGeneric.Add(customer);

                var customerDto = new CustomerDto
                {
                    Id = customer.Id,
                    Nombre = customer.Nombre,
                    Email = customer.Email,
                    Activo = customer.Activo
                };

                var response = new PostCustomerResponse
                {
                    Customer = customerDto
                };

                return new ResponseBase<PostCustomerResponse>
                {
                    StatusCode = HttpStatusCode.Created,
                    Data = response,
                    Message = "Cliente creado correctamente"
                };
            }
            catch (Exception ex)
            {
                return new ResponseBase<PostCustomerResponse>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Data = null,
                    Message = $"Error Creando el cliente: {ex.Message}"
                };
            }
        }
    }
}
