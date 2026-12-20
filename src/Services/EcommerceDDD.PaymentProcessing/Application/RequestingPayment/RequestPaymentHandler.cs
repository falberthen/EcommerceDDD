namespace EcommerceDDD.PaymentProcessing.Application.RequestingPayment;

public class RequestPaymentHandler(
	IOrderPaymentLookup orderPaymentLookup,
	IEventStoreRepository<Payment> paymentWriteRepository
)
{
	private readonly IOrderPaymentLookup _orderPaymentLookup = orderPaymentLookup;
	private readonly IEventStoreRepository<Payment> _paymentWriteRepository = paymentWriteRepository;

	public async Task<Result> HandleAsync(RequestPayment command, CancellationToken cancellationToken)
	{
		var orderId = OrderId.Of(command.OrderId);

		// Requested by an earlier attempt.
		if (await _orderPaymentLookup.HasPaymentAsync(orderId, cancellationToken))
			return Result.Ok();

		var paymentData = new PaymentData(
			CustomerId.Of(command.CustomerId),
			orderId,
			Money.Of(command.TotalAmount, command.CurrencyCode),
			command.ProductItems
				.Select(p => new ProductItem(ProductId.Of(p.ProductId), p.Quantity))
				.ToList());

		var payment = Payment.Create(paymentData);

		var paymentCreatedEvent = payment.GetUncommittedEvents()
			.OfType<PaymentCreated>()
			.FirstOrDefault();

		// Committed with the payment, so the payment is guaranteed to be processed.
		await _paymentWriteRepository
			.AppendEventsAndCommitAsync(payment, cancellationToken, paymentCreatedEvent!);

		return Result.Ok();
	}
}
