using Application.Dtos;

namespace Application.UseCases.Customers.CreateCustomer
{
    public class PostCustomerResponse
    {
        public CustomerDto Customer { get; set; } = default!;

    }
}
