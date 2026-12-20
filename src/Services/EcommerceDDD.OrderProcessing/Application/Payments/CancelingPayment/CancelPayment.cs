namespace EcommerceDDD.OrderProcessing.Application.Payments.CancelingPayment;

/// <summary>
/// Asks the payment service to cancel the payment of an order.
/// </summary>
[MessageIdentity(nameof(CancelPayment))]
public record class CancelPayment : ICommand
{
	public Guid OrderId { get; set; }
	public Guid PaymentId { get; set; }
	public PaymentCancellationReason PaymentCancellationReason { get; set; }
}
