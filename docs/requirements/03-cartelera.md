# Módulo 3 — Cartelera Financiera

## Propósito

Proporcionar un dashboard financiero con dos vistas: una para el Vecino (consulta de su situación financiera personal) y otra para el Admin (KPIs globales del condominio). La cartelera es de solo lectura para los vecinos; los montos se muestran en dólares (USD) y bolívares (Bs.) usando la tasa BCV actualizada automáticamente cada 4 horas.

## Actores

| Actor | Descripción |
|---|---|
| Vecino | Consulta su deuda, saldo a favor, historial de pagos y cuota mensual. Solo ve sus propios datos. |
| Admin | Consulta KPIs globales del condominio: morosidad, ingresos vs gastos, cuotas por cobrar, ingresos del mes. |
| Sistema | Actualiza automáticamente la tasa BCV cada 4 horas mediante un `IHostedService`. |

## Reglas de Negocio

| ID | Regla |
|---|---|
| RN-CAR-01 | La cartelera del vecino es de solo lectura. El vecino no puede modificar montos ni conceptos. |
| RN-CAR-02 | Todos los montos se muestran en USD (moneda base) y Bs. (conversión a tasa BCV vigente). |
| RN-CAR-03 | La tasa BCV se actualiza automáticamente cada 4 horas mediante un servicio en segundo plano (`IHostedService`). |
| RN-CAR-04 | Si la tasa BCV no pudo obtenerse en la última actualización programada, se mantiene la última tasa válida y se muestra un indicador visual de "Tasa no actualizada". |
| RN-CAR-05 | La deuda del vecino se calcula como la suma de todas las cuotas (ordinarias + extraordinarias) impagas hasta la fecha, menos el saldo a favor. |
| RN-CAR-06 | El saldo a favor se genera automáticamente cuando un pago en efectivo USD excede el monto de la deuda (ver Módulo 5). |
| RN-CAR-07 | El historial de pagos muestra los últimos 12 meses de pagos registrados (aprobados) del vecino. |
| RN-CAR-08 | La cuota mensual ordinaria se calcula al cierre del mes anterior (ver Módulo 6). |
| RN-CAR-09 | Los KPIs del Admin incluyen: total de cuotas por cobrar del mes actual, % de morosidad (cuotas impagas / cuotas emitidas), ingresos del mes actual, gastos del mes actual, fondo de reserva acumulado, alerta de morosidad por torre/apartamento. |
| RN-CAR-10 | El recibo PDF es descargable por el Vecino y contiene: período, monto en USD, monto en Bs. a tasa BCV, fecha de emisión, datos del apartamento y del condominio. |

## Pantallas

| ID | Pantalla | Descripción | Acceso |
|---|---|---|---|
| PAN-CAR-01 | Dashboard Vecino | Resumen financiero del vecino: deuda total, saldo a favor, últimos pagos, cuota mensual actual, historial de pagos (12 meses). | Vecino |
| PAN-CAR-02 | Dashboard Admin | KPIs globales: morosidad general, cuotas por cobrar, ingresos vs gastos, fondo de reserva, alertas de morosidad. | Admin |
| PAN-CAR-03 | Detalle de Deuda Vecino | Lista desglosada de cuotas impagas por mes y concepto (ordinaria, extraordinaria). | Vecino |
| PAN-CAR-04 | Recibo PDF | Vista previa del recibo del mes actual; botón de descarga PDF. | Vecino |
| PAN-CAR-05 | Historial de Pagos | Tabla paginada con todos los pagos aprobados del vecino (mes, método, monto USD, monto Bs., fecha de aprobación). | Vecino |

## API / Endpoints

| Método | Ruta | Función |
|---|---|---|
| GET | `/Vecino/Cartelera` | Dashboard del vecino con datos financieros personales. |
| GET | `/Vecino/Cartelera/Deuda` | Detalle desglosado de la deuda. |
| GET | `/Vecino/Cartelera/HistorialPagos` | Historial de pagos aprobados (últimos 12 meses). |
| GET | `/Vecino/Cartelera/Recibo/{mes}/{anio}` | Descarga del recibo PDF de un mes específico. |
| GET | `/Admin/Cartelera` | Dashboard de KPIs globales. |
| GET | `/Admin/Cartelera/Morosidad` | Reporte detallado de morosidad por apartamento. |
| GET | `/Admin/Cartelera/IngresosVsGastos` | Reporte de ingresos y gastos del período seleccionado. |
| GET | `/Api/TasaBcv` | Endpoint para que el frontend obtenga la tasa BCV actual (uso en vistas que convierten montos en tiempo real). |

## Validaciones

| ID | Validación | Mensaje |
|---|---|---|
| VAL-CAR-01 | El vecino solo puede acceder a sus propios datos financieros. | (403 Forbidden) |
| VAL-CAR-02 | El recibo PDF solo está disponible para meses con cuota emitida. | "No hay recibo disponible para el período seleccionado." |

## Casos Borde

| ID | Caso | Comportamiento |
|---|---|---|
| CB-CAR-01 | Vecino sin deuda ni pagos registrados. | El dashboard muestra "No tiene deudas pendientes" y "No hay pagos registrados". Los montos aparecen en 0.00. |
| CB-CAR-02 | Tasa BCV no disponible por fallo en el servicio externo. | Se muestra la última tasa válida con un indicador visual amarillo: "Tasa BCV no actualizada desde {fecha_hora}". |
| CB-CAR-03 | Vecino con saldo a favor mayor que la deuda. | La deuda se muestra como 0.00 y el saldo a favor remanente se muestra como "Saldo a favor disponible: $XXX.XX". |
| CB-CAR-04 | Admin consulta KPIs en un mes donde no se ha cerrado el mes anterior. | Se muestra mensaje: "El mes {mes} aún no ha sido cerrado. Los KPIs reflejan datos del último mes cerrado." |
| CB-CAR-05 | Vecino intenta descargar recibo de un mes futuro. | El sistema rechaza: "El período seleccionado no está disponible." |

## Consideraciones Técnicas

- La tasa BCV se obtiene de una fuente externa configurable (ej: API del BCV o servicio terciario). El `IHostedService` se ejecuta cada 4 horas y almacena la tasa en una tabla `TasaBcv` con campos: `TasaBcvId`, `Valor` (decimal 18,4), `FechaObtencion`, `Fuente`.
- La tasa BCV vigente se determina como la última registrada con `FechaObtencion` más reciente.
- El recibo PDF se genera con una librería como QuestPDF o similar (sin costo de licencia). No se usa iTextSharp ni ninguna librería que requiera licencia paga.
- Los KPIs del Admin se calculan mediante consultas agregadas a las tablas de cuotas, pagos, gastos y residentes.
- La cartelera del Vecino usa DTOs de solo lectura. No expone entidades del dominio directamente.
- La conversión USD → Bs. se realiza en la capa de presentación (vistas) usando la tasa BCV vigente. Los montos se almacenan siempre en USD.
- Ver Módulo 5 para el origen del saldo a favor y Módulo 6 para el cálculo de la cuota mensual.
