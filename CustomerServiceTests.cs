using BankApi.Implementation;
using BankApi.IntegrationTests.TestData;
using BankApi.Interfaces;
using BankApi.Models;
using BankApi.Service;
using FluentAssertions;
using MongoDB.Driver;
using Moq;
using Xunit;
namespace BankApi.IntegrationTests;

public class CustomerRepositoryTests
    : IClassFixture<MongoFixture>
{
    private readonly CustomerRepository _repo;

    private readonly IMongoCollection<Customer>
        _customers;

    public CustomerRepositoryTests(
        MongoFixture fixture)
    {
        _repo =
            new CustomerRepository(
                fixture.Database);

        _customers =
            fixture.Database
                .GetCollection<Customer>(
                    "Customers");
    }

    [Fact]
    public async Task Create_Should_Save_Customer()
    {
        var customer = CustomerFactory.CreateCustomer();

        await _repo.Create(customer);

        var saved =
            await _customers
                .Find(x =>
                    x.Id == customer.Id)
                .FirstOrDefaultAsync();

        saved.Should()
            .NotBeNull();

        saved.Should()
            .BeEquivalentTo(
                customer,
                options => options
                    .Excluding(
                        x => x.CreatedDate));

        saved!.CreatedDate.Should()
            .BeCloseTo(
                customer.CreatedDate,
                TimeSpan.FromMilliseconds(10));
    }

    [Fact]
    public async Task GetById_Should_Return_Customer()
    {
        // Arrange
        var customer =
            CustomerFactory.CreateCustomer();

        await _repo.Create(customer);

        // Act
        var result =
            await _repo.GetById(customer.Id!);

        // Assert
        result.Should().NotBeNull();

        result.Should()
            .BeEquivalentTo(
                customer,
                options => options
                    .Excluding(x => x.CreatedDate));
    }



    [Fact]
    public void CanWithdraw_Should_Return_False_When_Insufficient_Funds()
    {
        var customer =
            new Customer
            {
                Balance = 100
            };

        var result =
            _repo.CanWithdraw(
                customer,
                200);

        result.Should().BeFalse();
    }




}