using Ambev.DeveloperEvaluation.Application.Sales.Commands.CreateSale;
using Ambev.DeveloperEvaluation.Application.Sales.Profiles;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using Bogus;
using FluentAssertions;
using MediatR;
using NSubstitute;

namespace Ambev.DeveloperEvaluation.Unit.Application;

public class CreateSaleHandlerTests
{
    private readonly ISaleWriter _writer = Substitute.For<ISaleWriter>();
    private readonly IPublisher _publisher = Substitute.For<IPublisher>();
    private readonly IMapper _mapper;
    private readonly Faker _faker = new("pt_BR");

    public CreateSaleHandlerTests()
    {
        _mapper = new MapperConfiguration(
            cfg => cfg.AddMaps(typeof(SaleProfile).Assembly),
            Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance
        ).CreateMapper();
        _writer.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(ci => ci.Arg<Sale>());
    }

    [Fact]
    public async Task Handle_WithValidCommand_ReturnsSaleDto()
    {
        var handler = new CreateSaleHandler(_writer, _publisher, _mapper);
        var command = BuildValidCommand(quantity: 5);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.SaleNumber.Should().NotBeNullOrEmpty();
        result.Items.Should().HaveCount(1);
        result.Items[0].DiscountPercentage.Should().Be(10);
    }

    [Fact]
    public async Task Handle_WithValidCommand_PersistsSale()
    {
        var handler = new CreateSaleHandler(_writer, _publisher, _mapper);
        var command = BuildValidCommand(quantity: 1);

        await handler.Handle(command, CancellationToken.None);

        await _writer.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WithValidCommand_PublishesDomainEvents()
    {
        var handler = new CreateSaleHandler(_writer, _publisher, _mapper);
        var command = BuildValidCommand(quantity: 1);

        await handler.Handle(command, CancellationToken.None);

        await _publisher.Received().Publish(Arg.Any<INotification>(), Arg.Any<CancellationToken>());
    }

    private CreateSaleCommand BuildValidCommand(int quantity = 1) =>
        new(
            CustomerId: Guid.NewGuid(),
            CustomerName: _faker.Company.CompanyName(),
            BranchId: Guid.NewGuid(),
            BranchName: _faker.Address.City(),
            SaleDate: DateTime.UtcNow,
            Items: new[]
            {
                new CreateSaleItemCommand(
                    Guid.NewGuid(),
                    _faker.Commerce.ProductName(),
                    quantity,
                    _faker.Random.Decimal(10, 500))
            });
}
