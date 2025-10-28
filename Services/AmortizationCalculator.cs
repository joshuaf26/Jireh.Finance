using Jireh.Finance.Models;
using System;
using System.Collections.Generic;

namespace Jireh.Finance.Services;

/// <summary>
/// Proporciona métodos para calcular tablas de amortización de préstamos
/// utilizando diferentes sistemas de amortización.
/// </summary>
public static class AmortizationCalculator
{
	/// <summary>
	/// Genera una tabla de amortización completa para un préstamo.
	/// </summary>
	/// <param name="principal">Monto total del préstamo.</param>
	/// <param name="annualRate">Tasa de interés anual en porcentaje (ej. 10 = 10%).</param>
	/// <param name="months">Cantidad de meses del préstamo.</param>
	/// <param name="type">Tipo de sistema de amortización a utilizar.</param>
	/// <returns>Objeto LoanResult con la tabla completa y métricas del préstamo.</returns>
	/// <exception cref="ArgumentException">Si los parámetros no son válidos.</exception>
	public static LoanResult Calculate(decimal principal, decimal annualRate, int months, AmortizationType type = AmortizationType.French)
	{
		ValidateParameters(principal, annualRate, months);

		var schedule = type switch
		{
			AmortizationType.French => GenerateFrench(principal, annualRate, months),
			AmortizationType.German => GenerateGerman(principal, annualRate, months),
			AmortizationType.American => GenerateAmerican(principal, annualRate, months),
			_ => throw new ArgumentException($"Tipo de amortización no soportado: {type}")
		};

		return new LoanResult
		{
			Principal = principal,
			AnnualRate = annualRate,
			Periods = months,
			AmortizationType = type,
			Schedule = schedule
		};
	}

	/// <summary>
	/// Genera una tabla de amortización tipo francesa (cuotas fijas).
	/// Mantiene compatibilidad con versiones anteriores.
	/// </summary>
	/// <param name="principal">Monto total del préstamo.</param>
	/// <param name="annualRate">Tasa de interés anual en porcentaje (ej. 10 = 10%).</param>
	/// <param name="months">Cantidad de meses del préstamo.</param>
	/// <returns>Lista con los períodos de amortización.</returns>
	public static List<AmortizationRow> Generate(decimal principal, double annualRate, int months)
	{
		return Generate(principal, (decimal)annualRate, months);
	}

	/// <summary>
	/// Genera una tabla de amortización tipo francesa (cuotas fijas).
	/// </summary>
	/// <param name="principal">Monto total del préstamo.</param>
	/// <param name="annualRate">Tasa de interés anual en porcentaje (ej. 10 = 10%).</param>
	/// <param name="months">Cantidad de meses del préstamo.</param>
	/// <returns>Lista con los períodos de amortización.</returns>
	public static List<AmortizationRow> Generate(decimal principal, decimal annualRate, int months)
	{
		return Calculate(principal, annualRate, months, AmortizationType.French).Schedule;
	}

	/// <summary>
	/// Calcula el monto máximo de préstamo que se puede obtener con una cuota mensual específica.
	/// </summary>
	/// <param name="monthlyPayment">Cuota mensual que se puede pagar.</param>
	/// <param name="annualRate">Tasa de interés anual en porcentaje.</param>
	/// <param name="months">Plazo del préstamo en meses.</param>
	/// <returns>Monto máximo del préstamo.</returns>
	public static decimal CalculateLoanAmount(decimal monthlyPayment, decimal annualRate, int months)
	{
		ValidateParameters(monthlyPayment, annualRate, months);

		if (annualRate == 0)
		{
			return monthlyPayment * months;
		}

		var monthlyRate = annualRate / 100 / 12;
		
		// Fórmula: P = PMT × [(1 - (1 + r)^-n) / r]
		var factor = (decimal)Math.Pow((double)(1 + monthlyRate), -months);
		var principal = monthlyPayment * ((1 - factor) / monthlyRate);

		return Math.Round(principal, 2);
	}

	/// <summary>
	/// Calcula la cuota mensual para un préstamo con sistema francés.
	/// </summary>
	/// <param name="principal">Monto del préstamo.</param>
	/// <param name="annualRate">Tasa de interés anual en porcentaje.</param>
	/// <param name="months">Plazo en meses.</param>
	/// <returns>Cuota mensual fija.</returns>
	public static decimal CalculateMonthlyPayment(decimal principal, decimal annualRate, int months)
	{
		ValidateParameters(principal, annualRate, months);

		if (annualRate == 0)
		{
			return Math.Round(principal / months, 2);
		}

		var monthlyRate = annualRate / 100 / 12;
		
		// Fórmula correcta: PMT = P × [r(1+r)^n] / [(1+r)^n - 1]
		var factor = (decimal)Math.Pow((double)(1 + monthlyRate), months);
		var payment = principal * (monthlyRate * factor) / (factor - 1);

		return Math.Round(payment, 2);
	}

	#region Generadores de Sistemas de Amortización

	private static List<AmortizationRow> GenerateFrench(decimal principal, decimal annualRate, int months)
	{
		var schedule = new List<AmortizationRow>();
		var balance = principal;

		// Préstamo sin interés
		if (annualRate == 0)
		{
			var payment = Math.Round(principal / months, 2);
			
			for (int i = 1; i <= months; i++)
			{
				var principalPayment = i == months ? balance : payment;
				balance -= principalPayment;

				schedule.Add(new AmortizationRow
				{
					Period = i,
					Payment = principalPayment,
					Interest = 0,
					Principal = principalPayment,
					Balance = Math.Max(0, balance)
				});
			}

			return schedule;
		}

		var monthlyRate = annualRate / 100 / 12;
		var monthlyPayment = CalculateMonthlyPayment(principal, annualRate, months);

		for (int i = 1; i <= months; i++)
		{
			var interest = Math.Round(balance * monthlyRate, 2);
			var principalPayment = monthlyPayment - interest;
			var currentPayment = monthlyPayment;

			// Ajuste en la última cuota para eliminar residuos de redondeo
			if (i == months)
			{
				principalPayment = balance;
				currentPayment = principalPayment + interest;
			}

			balance -= principalPayment;

			schedule.Add(new AmortizationRow
			{
				Period = i,
				Payment = currentPayment,
				Interest = interest,
				Principal = principalPayment,
				Balance = Math.Max(0, balance)
			});
		}

		return schedule;
	}

	private static List<AmortizationRow> GenerateGerman(decimal principal, decimal annualRate, int months)
	{
		var schedule = new List<AmortizationRow>();
		var balance = principal;
		var principalPayment = Math.Round(principal / months, 2);
		var monthlyRate = annualRate / 100 / 12;

		for (int i = 1; i <= months; i++)
		{
			var interest = Math.Round(balance * monthlyRate, 2);
			
			// Ajuste en la última cuota
			if (i == months)
			{
				principalPayment = balance;
			}

			var payment = principalPayment + interest;
			balance -= principalPayment;

			schedule.Add(new AmortizationRow
			{
				Period = i,
				Payment = payment,
				Interest = interest,
				Principal = principalPayment,
				Balance = Math.Max(0, balance)
			});
		}

		return schedule;
	}

	private static List<AmortizationRow> GenerateAmerican(decimal principal, decimal annualRate, int months)
	{
		var schedule = new List<AmortizationRow>();
		var monthlyRate = annualRate / 100 / 12;
		var interest = Math.Round(principal * monthlyRate, 2);

		for (int i = 1; i <= months; i++)
		{
			var principalPayment = i == months ? principal : 0;
			var payment = interest + principalPayment;
			var balance = i == months ? 0 : principal;

			schedule.Add(new AmortizationRow
			{
				Period = i,
				Payment = payment,
				Interest = interest,
				Principal = principalPayment,
				Balance = balance
			});
		}

		return schedule;
	}

	#endregion

	#region Validaciones

	private static void ValidateParameters(decimal amount, decimal rate, int periods)
	{
		if (amount <= 0)
			throw new ArgumentException("El monto debe ser mayor a cero.", nameof(amount));

		if (rate < 0)
			throw new ArgumentException("La tasa de interés no puede ser negativa.", nameof(rate));

		if (periods <= 0)
			throw new ArgumentException("El número de períodos debe ser mayor a cero.", nameof(periods));
	}

	#endregion
}
