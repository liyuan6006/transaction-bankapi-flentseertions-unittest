using BankApi.Models;

namespace BankApi.IntegrationTests.TestData;

public static class CustomerFactory
{
    public static Customer CreateCustomer()
    {
        return new Customer
        {
            FirstName = "John",

            LastName = "Smith3",

            Email =
            $"{Guid.NewGuid()}@email.com",

            Balance = 25432.87m,

            Description =
            "Premium checking customer",

            CreatedDate =
            DateTime.UtcNow,

            Addresses =
        [
            new Address
            {
                Type = "Home",

                Street =
                    "1234 N Central Ave",

                City = "Phoenix",

                State = "AZ",

                ZipCode = "85004"
            }
        ],

            Accounts =
        [
            new Account
            {
                AccountNumber =
                    $"CHK-{Random.Shared.Next(100000,999999)}",

                AccountType =
                    "Checking",

                Balance =
                    18432.87m
            },

            new Account
            {
                AccountNumber =
                    $"SAV-{Random.Shared.Next(100000,999999)}",

                AccountType =
                    "Savings",

                Balance =
                    7000.00m
            }
        ]
        };
    }
}