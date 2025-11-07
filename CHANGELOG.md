# Historial de Cambios - Jireh.Finance

Todos los cambios notables de este proyecto serán documentados en este archivo.

El formato está basado en [Keep a Changelog](https://keepachangelog.com/es-ES/1.0.0/),
y este proyecto adhiere a [Versionamiento Semántico](https://semver.org/lang/es/).

---

## [1.0.0] - 2025-01-28

### ✨ Agregado

#### Funcionalidades Principales
- **Sistema Francés de Amortización**
  - Cuotas mensuales fijas durante toda la vida del préstamo
  - Fórmula matemática corregida y validada
  - Ajuste automático en la última cuota para eliminar residuos de redondeo

- **Sistema Alemán de Amortización**
  - Amortización constante de capital
  - Cuotas decrecientes período a período
  - Menor costo total de intereses comparado con sistema francés

- **Sistema Americano de Amortización (Bullet Loan)**
  - Pago de solo intereses durante la vida del préstamo
  - Capital pagado íntegramente al vencimiento
  - Ideal para inversiones con retorno al final del período

#### Cálculos Financieros
- `Calculate()` - Método principal para generar tabla de amortización completa
- `CalculateMonthlyPayment()` - Calcula cuota mensual para sistema francés
- `CalculateLoanAmount()` - Cálculo inverso: determina monto máximo según cuota disponible
- `Generate()` - Método legacy para retrocompatibilidad

#### Modelos de Datos
- `LoanResult` - Contenedor completo del resultado del préstamo
  - Propiedades calculadas: TotalPaid, TotalInterest, TotalPrincipal
  - Metadata del préstamo: principal, tasa, períodos, tipo
  - Tabla de amortización completa
  
- `AmortizationRow` - Fila individual de tabla de amortización
  - Inmutable (usando `init` en propiedades)
  - Formato ToString() mejorado con formato de moneda
  
- `AmortizationType` - Enumeración de sistemas disponibles
  - French (Francés)
  - German (Alemán)
  - American (Americano)

#### Características Técnicas
- ✅ Manejo de préstamos sin interés (tasa 0%)
- ✅ Uso exclusivo de `decimal` para máxima precisión financiera
- ✅ Validaciones robustas de parámetros con excepciones descriptivas
- ✅ Documentación XML completa en todos los métodos públicos
- ✅ Soporte para corto y largo plazo (cualquier cantidad de períodos)
- ✅ Sin dependencias externas

### 📚 Documentación
- README completo con:
  - Instrucciones de instalación
  - 7 ejemplos prácticos de uso
  - API Reference completa
  - Casos de uso reales
  - Roadmap de futuras funcionalidades
  - FAQ
  
- Proyecto de ejemplos (`Examples/Program.cs`) con:
  - Demostración de los 3 sistemas de amortización
  - Comparación lado a lado de sistemas
  - Casos de uso: préstamo personal, hipoteca, sin interés
  - Cálculos avanzados
  
- Archivo LICENSE (MIT)
- Documentación XML IntelliSense en todo el código

### 🔧 Mejoras Técnicas
- Refactorización completa del código original
- Corrección de fórmulas matemáticas
- Eliminación de conversiones innecesarias double/decimal
- Arquitectura extensible para futuras funcionalidades
- Manejo correcto de casos extremos y redondeos

### 🎯 Compatibilidad
- .NET 8.0+
- Nullable reference types habilitado
- Implicit usings habilitado
- Ready for NuGet packaging

---

## [0.1.0-alpha] - Versión Inicial (Pre-release)

### Incluido
- Implementación básica de sistema francés
- Modelo AmortizationRow
- Clase AmortizationCalculator básica

### Problemas Conocidos (Resueltos en v1.0.0)
- ❌ Fórmula de cálculo incorrecta
- ❌ Conversiones double/decimal inconsistentes
- ❌ No manejaba tasa 0%
- ❌ Sin documentación
- ❌ Un solo sistema de amortización

---

## Roadmap Futuro

### [1.1.0] - Planeado
- Cálculo de TIR (Tasa Interna de Retorno)
- Valor Presente Neto (VPN)
- Período de recuperación

### [1.2.0] - Planeado
- Anualidades ordinarias y anticipadas
- Perpetuidades
- Gradientes aritméticos y geométricos

### [2.0.0] - Visión a Largo Plazo
- Bonos y valores de renta fija
- Conversión entre tasas (nominal, efectiva, continua)
- Flujos de caja irregulares
- Análisis de sensibilidad
- Exportación a Excel/CSV/PDF
- Generación de gráficos de amortización

---

## Créditos

**Desarrollador:** Joshua Flores  
**Organización:** Jireh Sabaoth Solotions SRL  
**Licencia:** MIT License  
**Repositorio:** https://github.com/joshuaf26/Jireh.Finance