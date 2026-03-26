

using Application.Base;
using Application.Dtos;
using Application.UseCases.Customers.CreateCustomer;
using Domain.Base.Interfaces;
using Domain.Entities;
using MediatR;
using System.Net;

namespace Application.UseCases.Customers.PutCustomer
{
    public class PutCustomerCommand : IRequestHandler<PutCustomerRequest, ResponseBase<PutCustomerResponse>>
    {
        private readonly IRepositoryGeneric<Customer> _repositoryGeneric;

        public PutCustomerCommand(IRepositoryGeneric<Customer> repositoryGeneric)
        {
            _repositoryGeneric = repositoryGeneric;
        }

        public async Task<ResponseBase<PutCustomerResponse>> Handle(
            PutCustomerRequest request,CancellationToken cancellationToken)
        {
            try
            {
                var customer = await _repositoryGeneric.Find(request.Id);

                if (customer == null)
                {
                    return new ResponseBase<PutCustomerResponse>
                    {
                        StatusCode = HttpStatusCode.NotFound,
                        Message = "Cliente no encontrado"
                    };
                }

                var emailExist = await _repositoryGeneric.FindBy(x => x.Email == request.Email && x.Id != request.Id);

                if (emailExist.Any())
                {
                    return new ResponseBase<PutCustomerResponse>
                    {
                        StatusCode = HttpStatusCode.BadRequest,
                        Message = "Ya existe un cliente con ese email"
                    };
                }



                customer.Nombre = request.Nombre;
                customer.Email = request.Email;
                customer.Activo = request.Activo;

                
               

                _repositoryGeneric.Update(customer);

                var customerDto = new CustomerDto
                {
                    Id = customer.Id,
                    Nombre = customer.Nombre,
                    Email = customer.Email,
                    Activo = customer.Activo
                };

                return new ResponseBase<PutCustomerResponse>
                {
                    StatusCode = HttpStatusCode.OK,

                    Data = new PutCustomerResponse
                    {
                        Customer = customerDto
                    },
                    Message = "Cliente actualizado correctamente"

                };

            }catch (Exception ex)
            {
                return new ResponseBase<PutCustomerResponse>
                {
                    StatusCode = HttpStatusCode.InternalServerError,
                    Message = $"Error actualizando cliente: {ex.Message}"
                };
            }
        }
    }
}
