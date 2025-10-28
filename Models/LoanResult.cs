namespace Jireh.Finance.Models;

/// <summary>
/// Contiene el resultado completo del cálculo de amortización de un préstamo,
/// incluyendo la tabla de pagos y métricas financieras.
/// </summary>
public class LoanResult
{
	/// <summary>
	/// Monto original del préstamo.
	/// </summary>
	public decimal Principal { get; init; }

	/// <summary>
	/// Tasa de interés anual en porcentaje.
	/// </summary>
	public decimal AnnualRate { get; init; }

	/// <summary>
	/// Número de períodos (meses).
	/// </summary>
	public int Periods { get; init; }

	/// <summary>
	/// Tipo de sistema de amortización utilizado.
	/// </summary>
	public AmortizationType AmortizationType { get; init; }

	/// <summary>
	/// Tabla de amortización con el detalle de cada período.
	/// </summary>
	public List<AmortizationRow> Schedule { get; init; } = new();

	/// <summary>
	/// Monto total pagado durante toda la vida del préstamo.
	/// </summary>
	public decimal TotalPaid => Schedule.Sum(s => s.Payment);

	/// <summary>
	/// Total de intereses pagados durante toda la vida del préstamo.
	/// </summary>
	public decimal TotalInterest => Schedule.Sum(s => s.Interest);

	/// <summary>
	/// Total de capital amortizado (debe ser igual al principal).
	/// </summary>
	public decimal TotalPrincipal => Schedule.Sum(s => s.Principal);

	/// <summary>
	/// Retorna un resumen del préstamo.
	/// </summary>
	public override string ToString()
	{
		return $"Préstamo de {Principal:C2} a {AnnualRate}% anual en {Periods} meses. " +
		       $"Total a pagar: {TotalPaid:C2} (Intereses: {TotalInterest:C2})";
	}
}
