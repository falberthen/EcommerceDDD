namespace EcommerceDDD.PaymentProcessing.Application.CancelingPayment;

/// <summary>
/// Asks for the cancellation of an order's payment.
/// </summary>
[MessageIdentity(nameof(CancelPayment))]
public record class CancelPayment : ICommand
{
	public Guid OrderId { get; set; }
	public Guid PaymentId { get; set; }
	public PaymentCancellationReason PaymentCancellationReason { get; set; }
}
