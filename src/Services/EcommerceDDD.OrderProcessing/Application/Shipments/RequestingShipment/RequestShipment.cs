namespace EcommerceDDD.OrderProcessing.Application.Shipments.RequestingShipment;

/// <summary>
/// Asks the shipment service for the shipment of an order.
/// </summary>
[MessageIdentity(nameof(RequestShipment))]
public record class RequestShipment : ICommand
{
	public Guid OrderId { get; set; }
	public Guid CustomerId { get; set; }
	public List<ShipmentItem> ProductItems { get; set; } = [];
}

public record ShipmentItem(Guid ProductId, int Quantity);
