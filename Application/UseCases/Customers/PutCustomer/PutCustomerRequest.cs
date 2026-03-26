

using Application.Base;
using MediatR;
using System.Text.Json.Serialization;

namespace Application.UseCases.Customers.PutCustomer
{
    public class PutCustomerRequest : IRequest<ResponseBase<PutCustomerResponse>>
    {
        [JsonIgnore]
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}
