// Valoración 02 - Caso 4: Cooperativa El Progreso (cotización de créditos)
// Reorganizado con patrones de diseño:
//   Strategy  -> tipo de crédito (cómo se calcula el interés)
//   Decorator -> cargos opcionales (seguro de desgravamen, comisión de apertura, ...)
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

var cotizador = new Cotizador();
Console.WriteLine(cotizador.Cotizar(
    new CotizacionBase(new CreditoConsumo(), 10000, 12)));
Console.WriteLine(cotizador.Cotizar(
    new SeguroDesgravamen(new CotizacionBase(new CreditoVivienda(), 60000, 24))));
Console.WriteLine(cotizador.Cotizar(
    new ComisionApertura(new SeguroDesgravamen(new CotizacionBase(new CreditoMicrocredito(), 4000, 10)))));
Console.WriteLine(cotizador.Cotizar(
    new ComisionApertura(new CotizacionBase(new CreditoConsumo(), 6000, 6))));

// Cambio 1: crédito EDUCATIVO (6 % anual) sin modificar el método Cotizar
Console.WriteLine(cotizador.Cotizar(
    new CotizacionBase(new CreditoEducativo(), 12000, 12)));

// Cambio 2: seguro contra incendio (0,5 % del monto) combinado con los otros dos cargos
Console.WriteLine(cotizador.Cotizar(
    new SeguroIncendio(new ComisionApertura(new SeguroDesgravamen(
        new CotizacionBase(new CreditoVivienda(), 60000, 24))))));
