using Jireh.Finance.Services;
using Jireh.Finance.Models;

namespace Jireh.Finance.Examples;

/// <summary>
/// Ejemplos de uso de la biblioteca Jireh.Finance
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("???????????????????????????????????????????????");
        Console.WriteLine("     JIREH.FINANCE - EJEMPLOS DE USO");
        Console.WriteLine("???????????????????????????????????????????????\n");

        // Ejemplo 1: Sistema Francés (Préstamo Personal)
        EjemploSistemaFrances();

        // Ejemplo 2: Sistema Alemán
        EjemploSistemaAleman();

        // Ejemplo 3: Sistema Americano
        EjemploSistemaAmericano();

        // Ejemplo 4: Comparación de Sistemas
        ComparacionSistemas();

        // Ejemplo 5: Cálculo de Monto Máximo
        CalculoMontoMaximo();

        // Ejemplo 6: Préstamo Hipotecario (Largo Plazo)
        PrestamoHipotecario();

        // Ejemplo 7: Préstamo Sin Interés
        PrestamoSinInteres();

        Console.WriteLine("\n???????????????????????????????????????????????");
        Console.WriteLine("Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    static void EjemploSistemaFrances()
    {
        Console.WriteLine("?? EJEMPLO 1: SISTEMA FRANCÉS (Cuotas Fijas)");
        Console.WriteLine("?????????????????????????????????????????????");

        var resultado = AmortizationCalculator.Calculate(
            principal: 10000m,
            annualRate: 12m,
            months: 12,
            type: AmortizationType.French
        );

        Console.WriteLine($"Préstamo: {resultado.Principal:C2}");
        Console.WriteLine($"Tasa anual: {resultado.AnnualRate}%");
        Console.WriteLine($"Plazo: {resultado.Periods} meses");
        Console.WriteLine($"Cuota mensual: {resultado.Schedule[0].Payment:C2}");
        Console.WriteLine($"\nTotal a pagar: {resultado.TotalPaid:C2}");
        Console.WriteLine($"Total intereses: {resultado.TotalInterest:C2}");

        Console.WriteLine("\nPrimeros 3 períodos:");
        foreach (var row in resultado.Schedule.Take(3))
        {
            Console.WriteLine($"  Mes {row.Period}: Pago={row.Payment:C2} | Interés={row.Interest:C2} | Capital={row.Principal:C2} | Saldo={row.Balance:C2}");
        }

        Console.WriteLine($"  ...");
        var ultimo = resultado.Schedule.Last();
        Console.WriteLine($"  Mes {ultimo.Period}: Pago={ultimo.Payment:C2} | Interés={ultimo.Interest:C2} | Capital={ultimo.Principal:C2} | Saldo={ultimo.Balance:C2}");
        Console.WriteLine();
    }

    static void EjemploSistemaAleman()
    {
        Console.WriteLine("?? EJEMPLO 2: SISTEMA ALEMÁN (Cuotas Decrecientes)");
        Console.WriteLine("?????????????????????????????????????????????");

        var resultado = AmortizationCalculator.Calculate(
            principal: 10000m,
            annualRate: 12m,
            months: 12,
            type: AmortizationType.German
        );

        Console.WriteLine($"Primera cuota: {resultado.Schedule[0].Payment:C2}");
        Console.WriteLine($"Última cuota: {resultado.Schedule[^1].Payment:C2}");
        Console.WriteLine($"Total intereses: {resultado.TotalInterest:C2}");
        Console.WriteLine($"Ahorro vs Francés: {(10661.85m - resultado.TotalPaid):C2}\n");
    }

    static void EjemploSistemaAmericano()
    {
        Console.WriteLine("?? EJEMPLO 3: SISTEMA AMERICANO (Bullet Loan)");
        Console.WriteLine("?????????????????????????????????????????????");

        var resultado = AmortizationCalculator.Calculate(
            principal: 10000m,
            annualRate: 12m,
            months: 12,
            type: AmortizationType.American
        );

        Console.WriteLine($"Cuota mensual (solo intereses): {resultado.Schedule[0].Payment:C2}");
        Console.WriteLine($"Última cuota (capital + interés): {resultado.Schedule[^1].Payment:C2}");
        Console.WriteLine($"Total intereses: {resultado.TotalInterest:C2}\n");
    }

    static void ComparacionSistemas()
    {
        Console.WriteLine("?? EJEMPLO 4: COMPARACIÓN DE SISTEMAS");
        Console.WriteLine("?????????????????????????????????????????????");
        Console.WriteLine("Préstamo: $20,000 | Tasa: 12% anual | Plazo: 24 meses\n");

        var frances = AmortizationCalculator.Calculate(20000m, 12m, 24, AmortizationType.French);
        var aleman = AmortizationCalculator.Calculate(20000m, 12m, 24, AmortizationType.German);
        var americano = AmortizationCalculator.Calculate(20000m, 12m, 24, AmortizationType.American);

        Console.WriteLine("???????????????????????????????????????????????????????????????");
        Console.WriteLine("? Sistema        ? Total Pagado ? Intereses    ? 1ra Cuota    ?");
        Console.WriteLine("???????????????????????????????????????????????????????????????");
        Console.WriteLine($"? Francés        ? {frances.TotalPaid,12:C2} ? {frances.TotalInterest,12:C2} ? {frances.Schedule[0].Payment,12:C2} ?");
        Console.WriteLine($"? Alemán         ? {aleman.TotalPaid,12:C2} ? {aleman.TotalInterest,12:C2} ? {aleman.Schedule[0].Payment,12:C2} ?");
        Console.WriteLine($"? Americano      ? {americano.TotalPaid,12:C2} ? {americano.TotalInterest,12:C2} ? {americano.Schedule[0].Payment,12:C2} ?");
        Console.WriteLine("???????????????????????????????????????????????????????????????\n");
    }

    static void CalculoMontoMaximo()
    {
        Console.WriteLine("?? EJEMPLO 5: CÁLCULO DE MONTO MÁXIMO");
        Console.WriteLine("?????????????????????????????????????????????");
        Console.WriteLine("¿Cuánto puedo pedir si puedo pagar $500 mensuales?\n");

        var cuota = 500m;
        var tasa = 15m;
        var plazo = 24;

        var montoMaximo = AmortizationCalculator.CalculateLoanAmount(cuota, tasa, plazo);

        Console.WriteLine($"Cuota disponible: {cuota:C2}");
        Console.WriteLine($"Tasa: {tasa}% anual");
        Console.WriteLine($"Plazo: {plazo} meses");
        Console.WriteLine($"\n? Monto máximo del préstamo: {montoMaximo:C2}\n");
    }

    static void PrestamoHipotecario()
    {
        Console.WriteLine("?? EJEMPLO 6: PRÉSTAMO HIPOTECARIO (Largo Plazo)");
        Console.WriteLine("?????????????????????????????????????????????");

        var hipoteca = AmortizationCalculator.Calculate(150000m, 7.5m, 360);

        Console.WriteLine($"Monto: {hipoteca.Principal:C2}");
        Console.WriteLine($"Plazo: 30 años (360 meses)");
        Console.WriteLine($"Tasa: {hipoteca.AnnualRate}% anual");
        Console.WriteLine($"\nCuota mensual: {hipoteca.Schedule[0].Payment:C2}");
        Console.WriteLine($"Total a pagar: {hipoteca.TotalPaid:C2}");
        Console.WriteLine($"Total intereses: {hipoteca.TotalInterest:C2}");
        Console.WriteLine($"Intereses/Capital: {(hipoteca.TotalInterest / hipoteca.Principal * 100):F1}%\n");
    }

    static void PrestamoSinInteres()
    {
        Console.WriteLine("?? EJEMPLO 7: PRÉSTAMO SIN INTERÉS");
        Console.WriteLine("?????????????????????????????????????????????");

        var resultado = AmortizationCalculator.Calculate(12000m, 0m, 12);

        Console.WriteLine($"Monto: {resultado.Principal:C2}");
        Console.WriteLine($"Tasa: 0% (sin interés)");
        Console.WriteLine($"Plazo: 12 meses");
        Console.WriteLine($"\nCuota mensual: {resultado.Schedule[0].Payment:C2}");
        Console.WriteLine($"Total a pagar: {resultado.TotalPaid:C2}");
        Console.WriteLine($"Total intereses: {resultado.TotalInterest:C2}\n");
    }
}
