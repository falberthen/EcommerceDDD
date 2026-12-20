namespace EcommerceDDD.OrderProcessing.Application.Payments.RequestingPayment;

/// <summary>
/// Asks the payment service for the payment of an order.
/// </summary>
[MessageIdentity(nameof(RequestPayment))]
public record class RequestPayment : ICommand
{
	public Guid CustomerId { get; set; }
	public Guid OrderId { get; set; }
	public decimal TotalAmount { get; set; }
	public required string CurrencyCode { get; set; }
	public List<PaymentItem> ProductItems { get; set; } = [];
}

public record PaymentItem(Guid ProductId, int Quantity);
