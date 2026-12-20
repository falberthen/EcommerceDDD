namespace EcommerceDDD.OrderProcessing.Application;

/// <summary>
/// Handles failure/compensation events
/// </summary>
public partial class OrderSaga
{
	public CancelOrder Handle(CustomerReachedStoreCreditLimit @integrationEvent)
	{
		IsCanceling = true;
		return CancelOrder.Create(
			OrderId.Of(@integrationEvent.OrderId),
			OrderCancellationReason.CustomerReachedStoreCreditLimit);
	}

	public CancelOrder Handle(ShipmentNotDelivered @integrationEvent)
	{
		IsCanceling = true;
		return CancelOrder.Create(
			OrderId.Of(@integrationEvent.OrderId),
			OrderCancellationReason.ShipmentNotDelivered);
	}

	/// <summary>
	/// A canceled order ends the flow. If the order was already paid before cancellation,
	/// ask the payment service to cancel the payment on the way out.
	/// </summary>
	public CancelPayment? Handle(OrderCanceled @domainEvent)
	{
		MarkCompleted();

		return @domainEvent.PaymentId is null
			? null
			: new CancelPayment
			{
				OrderId = @domainEvent.OrderId,
				PaymentId = @domainEvent.PaymentId.Value,
				PaymentCancellationReason = PaymentCancellationReason.OrderCanceled
			};
	}

	/// <summary>
	/// A payment finalized after its order was canceled is refunded.
	/// </summary>
	public static async Task NotFound(PaymentFinalized @integrationEvent,
		IQuerySession querySession, IMessageBus messageBus, CancellationToken cancellationToken)
	{
		var order = await querySession
			.LoadAsync<OrderDetails>(@integrationEvent.OrderId, cancellationToken);

		if (order?.OrderStatus == OrderStatus.Canceled)
			await messageBus.PublishAsync(RefundLatePayment(@integrationEvent));
	}

	private static CancelPayment RefundLatePayment(PaymentFinalized @integrationEvent) =>
		new()
		{
			OrderId = @integrationEvent.OrderId,
			PaymentId = @integrationEvent.PaymentId,
			PaymentCancellationReason = PaymentCancellationReason.OrderCanceled
		};
}
