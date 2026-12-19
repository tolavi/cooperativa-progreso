# Caso 4 · Cooperativa El Progreso — Cotizador de créditos

Programa de consola en C# que cotiza créditos: calcula el interés según el tipo de crédito y suma los cargos opcionales.
Proyecto de **Programación IV (UPDS) · Valoración 02**: reorganizar un programa que funciona, pero que cuesta cambiar, aplicando patrones de diseño.

## Qué se hizo

| Problema de diseño en el código original | Patrón aplicado |
|---|---|
| `Cotizador.Cotizar` tiene una cadena `if / else if` por tipo de crédito: cada tipo nuevo obliga a modificar el método. | **Strategy** (`ITipoCredito`) |
| Cada cargo opcional es un parámetro `bool` más en `Cotizar` y un `if` más: los cargos no escalan ni se combinan con facilidad. | **Decorator** (`CargoDecorator`) |

Con la solución se agregaron, sin tocar `Cotizador.Cotizar`:

- **Cambio 1:** crédito `EDUCATIVO` (6 % anual) → nueva clase `CreditoEducativo`.
- **Cambio 2:** cargo «seguro contra incendio» (0,5 % del monto) → nueva clase `SeguroIncendio`, combinable con los otros cargos.

## Estructura

```
Caso4/
├── Program.cs                 # llamadas de prueba
├── Cotizador.cs               # arma el texto de la cotización
├── TiposCredito/              # Strategy
│   ├── ITipoCredito.cs
│   ├── CreditoConsumo.cs  CreditoVivienda.cs  CreditoMicrocredito.cs
│   └── CreditoEducativo.cs    # cambio 1
├── Cargos/                    # Decorator
│   ├── ICotizacion.cs  CotizacionBase.cs  CargoDecorator.cs
│   ├── SeguroDesgravamen.cs  ComisionApertura.cs
│   └── SeguroIncendio.cs      # cambio 2
└── docs/                      # código original, diagrama y capturas
```

## Diagrama de clases

![Diagrama de clases](docs/diagrama_clases.png)

## Cómo ejecutarlo

1. Instalar el SDK de .NET (el proyecto apunta a `net11.0`).
2. Clonar el repositorio.
3. Ejecutar `dotnet run` dentro de la carpeta.

## Capturas

Salida del programa original (`docs/Program.original.txt`, primer commit):

![Salida original](docs/ejecucion_original.png)

Salida después de reorganizar: las cuatro primeras líneas son idénticas; las dos últimas prueban los cambios 1 y 2.

![Salida final](docs/ejecucion_final.png)

## Autor

- Nombre Apellido
