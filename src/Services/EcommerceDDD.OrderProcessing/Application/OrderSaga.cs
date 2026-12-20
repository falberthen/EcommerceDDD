namespace EcommerceDDD.OrderProcessing.Application;

/// <summary>
/// Coordinates the order fulfilment.
/// </summary>
public partial class OrderSaga : Saga
{
	/// <summary>
	/// Saga identity. It correlates to every OrderId in the messages flow.
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Built from the processed order and sent once the order is paid.
	/// </summary>
	public RequestShipment? ShipmentRequest { get; set; }

	public Guid? PaymentId { get; set; }
	public Guid? ShipmentId { get; set; }
	public bool IsShipped { get; set; }
	public bool IsCanceling { get; set; }

	/// <summary>
	/// Processing placed order
	/// </summary>
	public static (OrderSaga, ProcessOrder) Start(OrderPlaced @domainEvent) =>
	(
		new OrderSaga { Id = @domainEvent.OrderId },
		ProcessOrder.Create(
			CustomerId.Of(@domainEvent.CustomerId),
			OrderId.Of(@domainEvent.OrderId),
			QuoteId.Of(@domainEvent.QuoteId))
	);

	/// <summary>
	/// Requesting payment, which has a deadline
	/// </summary>
	public (RequestPayment, PaymentTimeout) Handle(OrderProcessed @domainEvent)
	{
		ShipmentRequest = new RequestShipment
		{
			OrderId = @domainEvent.OrderId,
			CustomerId = @domainEvent.CustomerId,
			ProductItems = @domainEvent.OrderLines
				.Select(ol => new ShipmentItem(ol.ProductId, ol.Quantity))
				.ToList()
		};

		var requestPayment = new RequestPayment
		{
			CustomerId = @domainEvent.CustomerId,
			OrderId = @domainEvent.OrderId,
			TotalAmount = @domainEvent.TotalPrice,
			CurrencyCode = @domainEvent.CurrencyCode,
			ProductItems = @domainEvent.OrderLines
				.Select(ol => new PaymentItem(ol.ProductId, ol.Quantity))
				.ToList()
		};

		return (requestPayment, new PaymentTimeout(@domainEvent.OrderId));
	}

	/// <summary>
	/// Recording payment, or refunding it when the order is already being canceled
	/// </summary>
	public OutgoingMessages Handle(PaymentFinalized @integrationEvent)
	{
		PaymentId = @integrationEvent.PaymentId;

		if (IsCanceling)
			return [RefundLatePayment(@integrationEvent)];

		return [RecordPayment.Create(
			OrderId.Of(@integrationEvent.OrderId),
			Domain.PaymentId.Of(@integrationEvent.PaymentId),
			Money.Of(@integrationEvent.TotalAmount, @integrationEvent.CurrencyCode))];
	}

	/// <summary>
	/// Requesting shipment once the payment is recorded on the order. From here on the order is never canceled by a timeout
	/// </summary>
	public (RequestShipment, ShipmentTimeout) Handle(OrderPaid @domainEvent) =>
	(
		ShipmentRequest
			?? throw new InvalidOperationException($"Order {@domainEvent.OrderId} was paid before it was processed."),
		new ShipmentTimeout(@domainEvent.OrderId, Attempt: 1)
	);

	/// <summary>
	/// Recording shipment
	/// </summary>
	public RecordShipment Handle(ShipmentFinalized @integrationEvent)
	{
		ShipmentId = @integrationEvent.ShipmentId;

		return RecordShipment.Create(
			OrderId.Of(@integrationEvent.OrderId),
			Domain.ShipmentId.Of(@integrationEvent.ShipmentId));
	}

	/// <summary>
	/// Shipment recorded. Order awaits customer for delivery confirmation
	/// </summary>
	public void Handle(OrderShipped @domainEvent) =>
		IsShipped = true;

	/// <summary>
	/// Order delivered. End of the flow, so the saga state can be deleted
	/// </summary>
	public void Handle(OrderDelivered @domainEvent) =>
		MarkCompleted();
}
