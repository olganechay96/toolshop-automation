using Toolshop.Core.Dto;

namespace Toolshop.Core.TestData;


public static class UserFactory
{
    public static RegisterUserRequest NewCustomer()
    {
        var id = Guid.NewGuid().ToString("N")[..8];

        return new RegisterUserRequest
        {
            FirstName = "Test",
            LastName = "Customer",
            DateOfBirth = new DateOnly(1990, 1, 1),
            Phone = "48123456789",
            Email = $"test_{id}@example.com",
            Password = $"Test@1{id}",
            Address = new AddressDto
            {
                Street = "Test Street 1",
                City = "Testville",
                State = "Test State",
                Country = "PL",
                PostalCode = "00-001"
            }
        };
    }
}