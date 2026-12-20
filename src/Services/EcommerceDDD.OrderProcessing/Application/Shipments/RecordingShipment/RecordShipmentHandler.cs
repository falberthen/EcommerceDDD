namespace EcommerceDDD.OrderProcessing.Application.Shipments.RecordingShipment;

public class RecordShipmentHandler(
	IEventStoreRepository<Order> orderWriteRepository
)
{
	private readonly IEventStoreRepository<Order> _orderWriteRepository = orderWriteRepository
		?? throw new ArgumentNullException(nameof(orderWriteRepository));

	public async Task<Result> HandleAsync(RecordShipment command, CancellationToken cancellationToken)
	{
		await Task.Delay(TimeSpan.FromSeconds(5));

		var order = await _orderWriteRepository
			.FetchForWritingAsync(command.OrderId.Value, cancellationToken: cancellationToken);

		if (order is null)
			throw new RecordNotFoundException($"Failed to find the order {command.OrderId}.");

		if (order.Status == OrderStatus.Shipped)
			return Result.Ok();

		order.RecordShipment(command.ShipmentId);

		var orderShippedEvent = order.GetUncommittedEvents()
			.OfType<OrderShipped>()
			.FirstOrDefault();

		// Committed with the order, so the saga is guaranteed to learn the order is shipped.
		await _orderWriteRepository
			.AppendEventsAndCommitAsync(order, cancellationToken, orderShippedEvent!);

		return Result.Ok();
	}
}
