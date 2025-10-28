namespace Jireh.Finance.Models;

/// <summary>
/// Define los tipos de sistemas de amortización disponibles para préstamos.
/// </summary>
public enum AmortizationType
{
	/// <summary>
	/// Sistema Francés: Cuotas fijas durante todo el préstamo.
	/// También conocido como sistema de anualidades.
	/// </summary>
	French,

	/// <summary>
	/// Sistema Alemán: Amortización constante de capital, cuotas decrecientes.
	/// El capital se divide en partes iguales, los intereses disminuyen cada período.
	/// </summary>
	German,

	/// <summary>
	/// Sistema Americano: Solo se pagan intereses durante el préstamo,
	/// el capital se paga completo al final.
	/// </summary>
	American
}
