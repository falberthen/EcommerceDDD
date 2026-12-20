namespace EcommerceDDD.PaymentProcessing.Tests.Application;

public class RequestPaymentHandlerTests
{
    [Fact]
    public async Task RequestPayment_WithCommand_ShouldCreatePayment()
    {
        // Given
        var orderId = OrderId.Of(Guid.NewGuid());
        var customerId = CustomerId.Of(Guid.NewGuid());
        var currency = Currency.OfCode(Currency.USDollar.Code);
        var totalAmount = Money.Of(100, currency.Code);
		var productItems = new List<ProductItem>() {
			new ProductItem(ProductId.Of(Guid.NewGuid()), 5),
			new ProductItem(ProductId.Of(Guid.NewGuid()), 1),
			new ProductItem(ProductId.Of(Guid.NewGuid()), 1)
		};

		var paymentWriteRepository = new DummyEventStoreRepository<Payment>();

        var requestPayment = BuildRequestPayment(customerId, orderId, totalAmount, productItems);
        var requestPaymentHandler = new RequestPaymentHandler(_orderPaymentLookup, paymentWriteRepository);

        // When
        await requestPaymentHandler.HandleAsync(requestPayment, CancellationToken.None);

        // Then
        var payment = paymentWriteRepository.AggregateStream.First().Aggregate;        
		Assert.NotNull(payment);
		Assert.Equal(payment.OrderId, orderId);
		Assert.NotNull(payment.CreatedAt);
		Assert.Null(payment.CompletedAt);
		Assert.Equal(payment.TotalAmount.Amount, totalAmount.Amount);
		Assert.Equal(PaymentStatus.Pending, payment.Status);
		var paymentCreated = Assert.IsType<PaymentCreated>(Assert.Single(paymentWriteRepository.PublishedMessages));
		Assert.Equal(payment.Id.Value, paymentCreated.PaymentId);
	}

	[Fact]
	public async Task RequestPayment_WhenOrderAlreadyHasPayment_ShouldNotCreateAnother()
	{
		// Given
		var orderId = OrderId.Of(Guid.NewGuid());
		var customerId = CustomerId.Of(Guid.NewGuid());
		var currency = Currency.OfCode(Currency.USDollar.Code);
		var totalAmount = Money.Of(100, currency.Code);
		var productItems = new List<ProductItem>() {
			new ProductItem(ProductId.Of(Guid.NewGuid()), 1)
		};
		_orderPaymentLookup.HasPaymentAsync(orderId, Arg.Any<CancellationToken>())
			.Returns(true);

		var paymentWriteRepository = new DummyEventStoreRepository<Payment>();
		var requestPayment = BuildRequestPayment(customerId, orderId, totalAmount, productItems);
		var requestPaymentHandler = new RequestPaymentHandler(_orderPaymentLookup, paymentWriteRepository);

		// When
		await requestPaymentHandler.HandleAsync(requestPayment, CancellationToken.None);

		// Then
		Assert.Empty(paymentWriteRepository.AggregateStream);
		Assert.Empty(paymentWriteRepository.PublishedMessages);
	}

	private static RequestPayment BuildRequestPayment(CustomerId customerId, OrderId orderId,
		Money totalAmount, List<ProductItem> productItems) =>
		new()
		{
			CustomerId = customerId.Value,
			OrderId = orderId.Value,
			TotalAmount = totalAmount.Amount,
			CurrencyCode = totalAmount.Currency.Code,
			ProductItems = productItems
				.Select(p => new PaymentItem(p.ProductId.Value, p.Quantity))
				.ToList()
		};

	private IOrderPaymentLookup _orderPaymentLookup = Substitute.For<IOrderPaymentLookup>();
}