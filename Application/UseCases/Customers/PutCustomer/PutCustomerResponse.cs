
using Application.Dtos;


namespace Application.UseCases.Customers.PutCustomer
{
    public class PutCustomerResponse 
    {
        public CustomerDto Customer { get; set; } = default!;
    }
}
