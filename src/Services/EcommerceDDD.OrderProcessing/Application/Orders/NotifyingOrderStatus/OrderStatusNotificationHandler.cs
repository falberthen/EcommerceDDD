namespace EcommerceDDD.OrderProcessing.Application.Orders.NotifyingOrderStatus;

/// <summary>
/// Pushes every order status change to the customer's screen.
/// </summary>
public class OrderStatusNotificationHandler(
	IOrderNotificationService orderNotificationService,
	IQuerySession querySession
)
{
	private readonly IOrderNotificationService _orderNotificationService = orderNotificationService
		?? throw new ArgumentNullException(nameof(orderNotificationService));
	private readonly IQuerySession _querySession = querySession
		?? throw new ArgumentNullException(nameof(querySession));

	public Task<Result> HandleAsync(OrderPlaced @event, CancellationToken cancellationToken) =>
		NotifyAsync(@event.OrderId, OrderStatus.Placed, cancellationToken);

	public Task<Result> HandleAsync(OrderProcessed @event, CancellationToken cancellationToken) =>
		NotifyAsync(@event.OrderId, OrderStatus.Processed, cancellationToken);

	public Task<Result> HandleAsync(OrderPaid @event, CancellationToken cancellationToken) =>
		NotifyAsync(@event.OrderId, OrderStatus.Paid, cancellationToken);

	public Task<Result> HandleAsync(OrderShipped @event, CancellationToken cancellationToken) =>
		NotifyAsync(@event.OrderId, OrderStatus.Shipped, cancellationToken);

	public Task<Result> HandleAsync(OrderDelivered @event, CancellationToken cancellationToken) =>
		NotifyAsync(@event.OrderId, OrderStatus.Delivered, cancellationToken);

	public Task<Result> HandleAsync(OrderCanceled @event, CancellationToken cancellationToken) =>
		NotifyAsync(@event.OrderId, OrderStatus.Canceled, cancellationToken);

	// The status comes from the event, so a late notification never reports a newer status.
	private async Task<Result> NotifyAsync(Guid orderId, OrderStatus status, CancellationToken cancellationToken)
	{
		var order = await _querySession.LoadAsync<OrderDetails>(orderId, cancellationToken)
			?? throw new RecordNotFoundException($"Failed to find the order {orderId}.");

		await _orderNotificationService.UpdateOrderStatusAsync(
			order.CustomerId,
			orderId,
			status.ToString(),
			(int)status,
			cancellationToken);

		return Result.Ok();
	}
}
