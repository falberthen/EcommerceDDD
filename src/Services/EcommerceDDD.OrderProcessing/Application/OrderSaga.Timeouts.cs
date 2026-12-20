namespace EcommerceDDD.OrderProcessing.Application;

/// <summary>
/// Handles the deadlines of the steps that wait on another service.
/// </summary>
public partial class OrderSaga
{
	public static readonly TimeSpan StepTimeout = TimeSpan.FromMinutes(5);
	public const int MaxShipmentAttempts = 3;

	/// <summary>
	/// Before the pivot, so an unanswered payment cancels the order.
	/// </summary>
	public CancelOrder? Handle(PaymentTimeout timeout)
	{
		if (PaymentId is not null || IsCanceling)
			return null;

		IsCanceling = true;
		return CancelOrder.Create(OrderId.Of(timeout.OrderId), OrderCancellationReason.PaymentTimedOut);
	}

	/// <summary>
	/// The shipment may already exist, so the order is never canceled here.
	/// The pending step is sent again until the attempts run out, then an error is logged.
	/// </summary>
	public OutgoingMessages Handle(ShipmentTimeout timeout, ILogger<OrderSaga> logger)
	{
		if (IsShipped || IsCanceling)
			return [];

		if (timeout.Attempt >= MaxShipmentAttempts)
		{
			logger.LogError("Order {OrderId} was not shipped after {Attempts} attempts.",
				timeout.OrderId, timeout.Attempt);
			return [];
		}

		// Both steps are idempotent, so sending one again is safe.
		object pendingStep = ShipmentId is null
			? ShipmentRequest!
			: RecordShipment.Create(OrderId.Of(timeout.OrderId), Domain.ShipmentId.Of(ShipmentId.Value));

		return [pendingStep, new ShipmentTimeout(timeout.OrderId, timeout.Attempt + 1)];
	}
}

public record PaymentTimeout(Guid OrderId) : TimeoutMessage(OrderSaga.StepTimeout);

public record ShipmentTimeout(Guid OrderId, int Attempt) : TimeoutMessage(OrderSaga.StepTimeout);
