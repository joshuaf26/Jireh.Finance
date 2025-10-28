namespace Jireh.Finance.Models;

/// <summary>
/// Representa una fila individual en la tabla de amortización de un préstamo.
/// </summary>
public class AmortizationRow
{
	/// <summary>
	/// Número del período (mes, año, etc.)
	/// </summary>
	public int Period { get; init; }

	/// <summary>
	/// Monto total del pago en este período.
	/// </summary>
	public decimal Payment { get; init; }

	/// <summary>
	/// Monto correspondiente a intereses en este período.
	/// </summary>
	public decimal Interest { get; init; }

	/// <summary>
	/// Monto correspondiente a capital (principal) en este período.
	/// </summary>
	public decimal Principal { get; init; }

	/// <summary>
	/// Saldo restante del préstamo después de este pago.
	/// </summary>
	public decimal Balance { get; init; }

	/// <summary>
	/// Retorna una representación en texto de la fila de amortización.
	/// </summary>
	public override string ToString()
	{
		return $"Período {Period}: Pago={Payment:C2}, Interés={Interest:C2}, Capital={Principal:C2}, Saldo={Balance:C2}";
	}
}
