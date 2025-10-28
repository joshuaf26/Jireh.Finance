# Jireh.Finance

**Biblioteca C# para cálculos financieros y generación de tablas de amortización de préstamos.**

[![Build and Test](https://github.com/joshuaf26/Jireh.Finance/actions/workflows/build-and-test.yml/badge.svg)](https://github.com/joshuaf26/Jireh.Finance/actions/workflows/build-and-test.yml)
[![NuGet](https://img.shields.io/nuget/v/Jireh.Finance.svg)](https://www.nuget.org/packages/Jireh.Finance/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)
[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/download)

Desarrollado por **Joshua Flores** | Jireh Sabaoth Solotions SRL  

---

## 📦 Instalación

### Vía NuGet Package Manager
```bash
dotnet add package Jireh.Finance
```

### Vía Package Manager Console
```powershell
Install-Package Jireh.Finance
```

---

## 🚀 Características

- ✅ **Sistema Francés** - Cuotas fijas (el más común)
- ✅ **Sistema Alemán** - Cuotas decrecientes con amortización constante
- ✅ **Sistema Americano** - Solo intereses, capital al final
- ✅ **Cálculo inverso** - Determina monto máximo según cuota disponible
- ✅ **Métricas completas** - Total pagado, intereses, capital
- ✅ **Préstamos sin interés** - Manejo de tasa 0%
- ✅ **Alta precisión** - Uso de `decimal` para cálculos financieros
- ✅ **Corto y largo plazo** - Cualquier cantidad de períodos

---

## 📖 Uso Básico

### 1. Sistema Francés (Cuotas Fijas)

El sistema más utilizado en préstamos personales e hipotecas. La cuota mensual es constante durante toda la vida del préstamo.

```csharp
using Jireh.Finance.Services;
using Jireh.Finance.Models;

// Préstamo de $10,000 al 12% anual a 12 meses
var resultado = AmortizationCalculator.Calculate(
    principal: 10000m,
    annualRate: 12m,
    months: 12,
    type: AmortizationType.French
);

Console.WriteLine($"Cuota mensual: {resultado.Schedule[0].Payment:C2}");
Console.WriteLine($"Total a pagar: {resultado.TotalPaid:C2}");
Console.WriteLine($"Intereses totales: {resultado.TotalInterest:C2}");

// Imprimir tabla completa
foreach (var row in resultado.Schedule)
{
    Console.WriteLine(row);
}
```

**Salida:**
```
Cuota mensual: $888.49
Total a pagar: $10,661.85
Intereses totales: $661.85

Período 1: Pago=$888.49, Interés=$100.00, Capital=$788.49, Saldo=$9,211.51
Período 2: Pago=$888.49, Interés=$92.12, Capital=$796.37, Saldo=$8,415.14
...
```

### 2. Sistema Alemán (Cuotas Decrecientes)

Amortización constante del capital. Las cuotas disminuyen con el tiempo.

```csharp
var resultado = AmortizationCalculator.Calculate(
    principal: 10000m,
    annualRate: 12m,
    months: 12,
    type: AmortizationType.German
);

Console.WriteLine($"Primera cuota: {resultado.Schedule[0].Payment:C2}");
Console.WriteLine($"Última cuota: {resultado.Schedule[^1].Payment:C2}");
Console.WriteLine($"Intereses totales: {resultado.TotalInterest:C2}");
```

**Salida:**
```
Primera cuota: $933.33
Última cuota: $841.67
Intereses totales: $650.00
```

### 3. Sistema Americano (Bullet Loan)

Solo se pagan intereses cada período. El capital completo se paga al final.

```csharp
var resultado = AmortizationCalculator.Calculate(
    principal: 10000m,
    annualRate: 12m,
    months: 12,
    type: AmortizationType.American
);

Console.WriteLine($"Cuota mensual: {resultado.Schedule[0].Payment:C2}");
Console.WriteLine($"Última cuota: {resultado.Schedule[^1].Payment:C2}");
```

**Salida:**
```
Cuota mensual: $100.00
Última cuota: $10,100.00  (capital + interés)
```

---

## 🔧 Funciones Avanzadas

### Calcular Monto Máximo de Préstamo

Si sabes cuánto puedes pagar mensualmente, calcula el monto máximo que puedes solicitar:

```csharp
// ¿Cuánto puedo pedir si puedo pagar $500 mensuales?
var montoMaximo = AmortizationCalculator.CalculateLoanAmount(
    monthlyPayment: 500m,
    annualRate: 15m,
    months: 24
);

Console.WriteLine($"Monto máximo: {montoMaximo:C2}");
// Salida: Monto máximo: $10,633.96
```

### Calcular Cuota Mensual

```csharp
var cuotaMensual = AmortizationCalculator.CalculateMonthlyPayment(
    principal: 15000m,
    annualRate: 10m,
    months: 36
);

Console.WriteLine($"Cuota mensual: {cuotaMensual:C2}");
// Salida: Cuota mensual: $484.01
```

### Préstamos Sin Interés

La biblioteca maneja correctamente préstamos con tasa 0%:

```csharp
var resultado = AmortizationCalculator.Calculate(
    principal: 12000m,
    annualRate: 0m,
    months: 12
);

Console.WriteLine($"Cuota mensual: {resultado.Schedule[0].Payment:C2}");
// Salida: Cuota mensual: $1,000.00
```

---

## 📊 Ejemplos Prácticos

### Préstamo Personal (Corto Plazo)

```csharp
// Préstamo personal de $5,000 a 18 meses
var prestamo = AmortizationCalculator.Calculate(5000m, 18m, 18);

Console.WriteLine(prestamo);
// Préstamo de $5,000.00 a 18% anual en 18 meses. 
// Total a pagar: $5,707.42 (Intereses: $707.42)
```

### Préstamo Hipotecario (Largo Plazo)

```csharp
// Hipoteca de $150,000 a 30 años (360 meses)
var hipoteca = AmortizationCalculator.Calculate(150000m, 7.5m, 360);

Console.WriteLine($"Cuota mensual: {hipoteca.Schedule[0].Payment:C2}");
Console.WriteLine($"Total de intereses: {hipoteca.TotalInterest:C2}");
// Cuota mensual: $1,048.82
// Total de intereses: $227,576.00
```

### Comparar Sistemas de Amortización

```csharp
var monto = 20000m;
var tasa = 12m;
var plazo = 24;

var frances = AmortizationCalculator.Calculate(monto, tasa, plazo, AmortizationType.French);
var aleman = AmortizationCalculator.Calculate(monto, tasa, plazo, AmortizationType.German);
var americano = AmortizationCalculator.Calculate(monto, tasa, plazo, AmortizationType.American);

Console.WriteLine($"Francés - Total: {frances.TotalPaid:C2}, Intereses: {frances.TotalInterest:C2}");
Console.WriteLine($"Alemán - Total: {aleman.TotalPaid:C2}, Intereses: {aleman.TotalInterest:C2}");
Console.WriteLine($"Americano - Total: {americano.TotalPaid:C2}, Intereses: {americano.TotalInterest:C2}");

/*
Francés - Total: $22,645.20, Intereses: $2,645.20
Alemán - Total: $22,500.00, Intereses: $2,500.00
Americano - Total: $24,800.00, Intereses: $4,800.00
*/
```

---

## 📚 API Reference

### `AmortizationCalculator`

#### Métodos Principales

| Método | Descripción |
|--------|-------------|
| `Calculate(principal, annualRate, months, type)` | Calcula tabla de amortización completa |
| `Generate(principal, annualRate, months)` | Genera tabla (Sistema Francés) - retrocompatible |
| `CalculateMonthlyPayment(principal, annualRate, months)` | Calcula cuota mensual |
| `CalculateLoanAmount(monthlyPayment, annualRate, months)` | Calcula monto máximo del préstamo |

### Modelos

#### `LoanResult`
- `Principal` - Monto del préstamo
- `AnnualRate` - Tasa anual (%)
- `Periods` - Cantidad de períodos
- `AmortizationType` - Sistema utilizado
- `Schedule` - Tabla de amortización
- `TotalPaid` - Total pagado (propiedad calculada)
- `TotalInterest` - Total intereses (propiedad calculada)
- `TotalPrincipal` - Total capital (propiedad calculada)

#### `AmortizationRow`
- `Period` - Número del período
- `Payment` - Pago total
- `Interest` - Interés del período
- `Principal` - Capital amortizado
- `Balance` - Saldo restante

#### `AmortizationType` (Enum)
- `French` - Cuotas fijas
- `German` - Cuotas decrecientes
- `American` - Solo intereses

---

## 🎯 Casos de Uso

### 🏦 Entidades Financieras
- Calcular cuotas para cotizaciones
- Generar tablas de amortización para clientes
- Comparar diferentes opciones de préstamo

### 💼 Aplicaciones de Finanzas Personales
- Calculadoras de préstamos
- Planificación financiera
- Análisis de capacidad de pago

### 🏢 Software Empresarial (ERP/CRM)
- Módulos de crédito
- Gestión de carteras de préstamos
- Reportes financieros

---

## ⚙️ Requisitos

- **.NET 8.0** o superior
- Ninguna dependencia externa

---

## 🤝 Contribuir

Las contribuciones son bienvenidas. Por favor:

1. Haz fork del repositorio
2. Crea una rama para tu feature (`git checkout -b feature/nueva-funcionalidad`)
3. Commit tus cambios (`git commit -am 'Agregar nueva funcionalidad'`)
4. Push a la rama (`git push origin feature/nueva-funcionalidad`)
5. Crea un Pull Request

---

## 📄 Licencia

Este proyecto está licenciado bajo la Licencia MIT. Consulta el archivo LICENSE para más detalles.

---

## 👨‍💻 Autor

**Joshua Flores**  
Jireh Sabaoth Solotions SRL  
📧 Contacto: [GitHub](https://github.com/joshuaf26)

---

## 🔮 Roadmap (Futuras Versiones)

- [ ] Cálculo de TIR (Tasa Interna de Retorno)
- [ ] Valor Presente Neto (VPN)
- [ ] Anualidades y perpetuidades
- [ ] Bonos y valores de renta fija
- [ ] Conversión entre tasas (nominal, efectiva, continua)
- [ ] Flujos de caja irregulares
- [ ] Exportación a Excel/PDF
- [ ] Gráficos de amortización

---

## ❓ FAQ

**¿Puedo usar esto en proyectos comerciales?**  
Sí, la licencia MIT permite uso comercial sin restricciones.

**¿Funciona para préstamos en cualquier moneda?**  
Sí, los cálculos son independientes de la moneda. Los resultados son valores numéricos.

**¿Cómo maneja los errores de redondeo?**  
La última cuota se ajusta automáticamente para eliminar residuos de redondeo.

**¿Puedo usar períodos distintos a meses?**  
Los cálculos son genéricos. Asegúrate de ajustar la tasa al período correspondiente.

---

<div align="center">

**⭐ Si te resulta útil, considera darle una estrella al proyecto ⭐**

[Reportar Bug](https://github.com/joshuaf26/Jireh.Finance/issues) · [Solicitar Feature](https://github.com/joshuaf26/Jireh.Finance/issues)

</div>
