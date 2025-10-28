# Guía de Contribución - Jireh.Finance

¡Gracias por tu interés en contribuir a Jireh.Finance! ??

Esta biblioteca es un proyecto de código abierto y valoramos toda contribución, ya sea reportando bugs, sugiriendo nuevas funcionalidades, mejorando la documentación o enviando código.

---

## ?? Reportar Bugs

Si encuentras un bug, por favor:

1. Verifica que no haya sido reportado previamente en [Issues](https://github.com/joshuaf26/Jireh.Finance/issues)
2. Crea un nuevo issue con:
   - Título descriptivo
   - Pasos para reproducir el problema
   - Comportamiento esperado vs comportamiento actual
   - Versión de la biblioteca y .NET
   - Ejemplo de código si es posible

**Template:**
```
### Descripción
[Descripción breve del problema]

### Pasos para Reproducir
1. [Primer paso]
2. [Segundo paso]
3. [...]

### Comportamiento Esperado
[Qué debería ocurrir]

### Comportamiento Actual
[Qué ocurre en realidad]

### Entorno
- Jireh.Finance: v1.0.0
- .NET: 8.0
- OS: Windows 11 / Linux / macOS
```

---

## ?? Sugerir Nuevas Funcionalidades

Para proponer nuevas funcionalidades:

1. Abre un Issue con la etiqueta `enhancement`
2. Describe:
   - El problema que resuelve
   - La funcionalidad propuesta
   - Casos de uso específicos
   - API sugerida (si aplica)

---

## ?? Contribuir con Código

### 1. Fork y Clone

```bash
# Fork el repositorio desde GitHub
# Luego clona tu fork
git clone https://github.com/tu-usuario/Jireh.Finance.git
cd Jireh.Finance
```

### 2. Crear una Rama

```bash
git checkout -b feature/mi-nueva-funcionalidad
# o
git checkout -b fix/correccion-bug
```

Convención de nombres de ramas:
- `feature/descripcion` - Nuevas funcionalidades
- `fix/descripcion` - Corrección de bugs
- `docs/descripcion` - Mejoras en documentación
- `refactor/descripcion` - Refactorización sin cambios de funcionalidad

### 3. Realizar Cambios

#### Estándares de Código

- **Idioma:** Código y comentarios en **español** (mantener consistencia)
- **Estilo:** Seguir las convenciones de C# y .NET
- **Naming:**
  - PascalCase para clases, métodos, propiedades públicas
  - camelCase para variables locales y parámetros
  - Nombres descriptivos en español
  
- **Documentación XML:** Todos los métodos públicos deben tener documentación XML

```csharp
/// <summary>
/// Calcula el valor presente de un flujo de caja futuro.
/// </summary>
/// <param name="valorFuturo">Valor futuro a descontar.</param>
/// <param name="tasa">Tasa de descuento anual.</param>
/// <param name="periodos">Número de períodos.</param>
/// <returns>Valor presente calculado.</returns>
public static decimal CalcularValorPresente(decimal valorFuturo, decimal tasa, int periodos)
{
    // Implementación
}
```

- **Validaciones:** Siempre validar parámetros de entrada
- **Precisión:** Usar `decimal` para cálculos financieros
- **Inmutabilidad:** Preferir modelos inmutables cuando sea posible

### 4. Pruebas

**IMPORTANTE:** Todo código nuevo debe incluir pruebas unitarias.

```bash
# Si no existe, crear proyecto de pruebas
dotnet new xunit -n Jireh.Finance.Tests

# Ejecutar pruebas
dotnet test
```

Ejemplo de test:

```csharp
[Fact]
public void Calculate_DeberiaGenerarTablaCon12Periodos_CuandoSeEspecifican12Meses()
{
    // Arrange
    var principal = 10000m;
    var tasa = 12m;
    var meses = 12;

    // Act
    var resultado = AmortizationCalculator.Calculate(principal, tasa, meses);

    // Assert
    Assert.Equal(12, resultado.Schedule.Count);
    Assert.True(resultado.TotalPaid > principal);
}
```

### 5. Compilar y Validar

```bash
# Compilar
dotnet build

# Verificar que no haya warnings
dotnet build --configuration Release

# Ejecutar pruebas
dotnet test

# Empaquetar (opcional)
dotnet pack --configuration Release
```

### 6. Commit

Usa mensajes de commit descriptivos en español:

```bash
git add .
git commit -m "feat: agregar cálculo de TIR"
# o
git commit -m "fix: corregir redondeo en última cuota del sistema alemán"
# o
git commit -m "docs: actualizar ejemplos en README"
```

Convención de prefijos:
- `feat:` - Nueva funcionalidad
- `fix:` - Corrección de bug
- `docs:` - Cambios en documentación
- `refactor:` - Refactorización
- `test:` - Agregar o modificar tests
- `style:` - Cambios de formato (no afectan funcionalidad)
- `chore:` - Tareas de mantenimiento

### 7. Push y Pull Request

```bash
git push origin feature/mi-nueva-funcionalidad
```

Luego crea un Pull Request en GitHub con:

- Título descriptivo
- Descripción de los cambios realizados
- Referencias a issues relacionados (si aplica)
- Checklist completado (ver abajo)

**Template de PR:**

```markdown
## Descripción
[Descripción breve de los cambios]

## Tipo de Cambio
- [ ] Bug fix
- [ ] Nueva funcionalidad
- [ ] Breaking change
- [ ] Documentación

## ¿Cómo se ha Probado?
[Describe las pruebas realizadas]

## Checklist
- [ ] El código compila sin errores ni warnings
- [ ] Se agregaron/actualizaron pruebas unitarias
- [ ] Todas las pruebas pasan exitosamente
- [ ] Se actualizó la documentación (README, XML comments)
- [ ] Se siguieron los estándares de código
- [ ] Los commits siguen la convención de mensajes
```

---

## ?? Mejorar Documentación

La documentación es tan importante como el código:

- **README.md:** Ejemplos, guías de uso
- **CHANGELOG.md:** Documentar cambios en cada versión
- **XML Comments:** Documentación IntelliSense
- **Ejemplos:** Casos de uso prácticos en `/Examples`

---

## ?? Proceso de Revisión

1. Tu PR será revisado por los mantenedores
2. Puede haber comentarios o solicitudes de cambios
3. Una vez aprobado, será merged al branch principal
4. Los cambios se incluirán en la próxima release

---

## ?? Proceso de Release

Las releases siguen [Versionamiento Semántico](https://semver.org/lang/es/):

- **MAJOR** (X.0.0): Cambios incompatibles con versiones anteriores
- **MINOR** (0.X.0): Nueva funcionalidad compatible hacia atrás
- **PATCH** (0.0.X): Correcciones de bugs compatibles

---

## ?? Áreas de Contribución Prioritarias

Algunas áreas donde se necesita ayuda:

### Funcionalidades Deseadas (v1.1+)
- [ ] Cálculo de TIR (Tasa Interna de Retorno)
- [ ] Valor Presente Neto (VPN)
- [ ] Anualidades y perpetuidades
- [ ] Conversión entre tipos de tasas
- [ ] Proyectos de pruebas unitarias (xUnit/NUnit)

### Documentación
- [ ] Traducir README al inglés
- [ ] Crear video tutoriales
- [ ] Ejemplos adicionales
- [ ] Documentación de casos reales

### Tooling
- [ ] CI/CD con GitHub Actions
- [ ] Análisis de código estático
- [ ] Benchmarks de rendimiento
- [ ] Plantillas de proyecto

---

## ?? Contacto

- **Issues:** [GitHub Issues](https://github.com/joshuaf26/Jireh.Finance/issues)
- **Discussions:** [GitHub Discussions](https://github.com/joshuaf26/Jireh.Finance/discussions)
- **Email:** [Contacto directo]

---

## ?? Código de Conducta

Este proyecto adhiere a un código de conducta. Al participar, te comprometes a:

- Ser respetuoso con otros contribuidores
- Aceptar críticas constructivas
- Enfocarse en lo mejor para la comunidad
- Mostrar empatía hacia otros miembros

---

## ?? Agradecimientos

Gracias a todos los que han contribuido o planean contribuir a Jireh.Finance. ¡Tu ayuda hace que este proyecto sea mejor!

---

**¡Feliz codificación! ??**

