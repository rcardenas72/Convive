# Módulo 5 — Conciliación del Administrador

## Propósito

Permitir que el Admin revise, apruebe o rechace los pagos reportados por los vecinos (Módulo 4). Incluye la lógica de saldo a favor automático para pagos en efectivo USD que excedan la deuda, la aplicación FIFO de pagos a deudas, y la generación de notificaciones al vecino vía WhatsApp (Click-to-Share, wa.me).

## Actores

| Actor | Descripción |
|---|---|
| Admin | Revisa los pagos pendientes, los aprueba o rechaza, y envía notificaciones a los vecinos. |
| Sistema | Genera saldo a favor automático, aplica FIFO y determina el estado de notificación. |

## Reglas de Negocio

| ID | Regla |
|---|---|
| RN-CONC-01 | El Admin puede Aprobar, Rechazar (con motivo obligatorio) o Aprobar Parcialmente un pago pendiente. |
| RN-CONC-02 | El motivo de rechazo es obligatorio y debe tener al menos 10 caracteres. |
| RN-CONC-03 | Cuando se aprueba un pago en efectivo USD cuyo monto excede la deuda del vecino, el excedente se convierte automáticamente en "Saldo a Favor" del vecino. |
| RN-CONC-04 | El Saldo a Favor se aplica automáticamente a deudas futuras del mismo vecino. |
| RN-CONC-05 | La aplicación de pagos a deudas sigue el principio FIFO (First In, First Out): el pago se aplica primero a la deuda más antigua. |
| RN-CONC-06 | La Aprobación Parcial permite al Admin aprobar solo una parte del monto reportado. El monto no aprobado se registra como rechazado con un motivo. |
| RN-CONC-07 | Cuando el Admin aprueba o rechaza un pago, el sistema genera automáticamente un enlace de notificación Click-to-Share para WhatsApp (formato `https://wa.me/{telefono_vecino}?text={mensaje}`). |
| RN-CONC-08 | El Admin puede marcar manualmente una notificación como "Enviada" después de hacer clic en el enlace de WhatsApp. |
| RN-CONC-09 | Cada pago conciliado tiene un estado de notificación: Pendiente, Listo, Enviado. |
| RN-CONC-10 | El Admin puede filtrar la bandeja de pagos por: estado (Pendiente/Aprobado/Rechazado), método de pago, torre, apartamento, mes, rango de fechas. |
| RN-CONC-11 | Las notificaciones son Click-to-Share (enlace `wa.me`). No se implementa envío automático de mensajes WhatsApp ni integración con API de WhatsApp Business en v1. |
| RN-CONC-12 | No se puede aprobar un pago que ya fue procesado (aprobado/rechazado previamente). |

## Pantallas

| ID | Pantalla | Descripción | Acceso |
|---|---|---|---|
| PAN-CONC-01 | Bandeja de Pagos Pendientes | Lista paginada de pagos con filtros (estado, método, torre, apto, mes, fechas). Muestra: vecino, método, monto, mes, fecha de reporte. | Admin |
| PAN-CONC-02 | Detalle del Pago para Conciliación | Vista con datos completos del pago, capturas adjuntas, deuda actual del vecino. Acciones: Aprobar, Rechazar, Aprobar Parcialmente. | Admin |
| PAN-CONC-03 | Confirmación de Aprobación | Modal/resumen antes de confirmar la aprobación, mostrando el desglose FIFO y si se genera saldo a favor. | Admin |
| PAN-CONC-04 | Confirmación de Rechazo | Modal con campo obligatorio para el motivo de rechazo (textarea, min 10 caracteres). | Admin |
| PAN-CONC-05 | Panel de Notificaciones | Muestra el estado de notificación de cada pago conciliado y los enlaces Click-to-Share WhatsApp. | Admin |

## API / Endpoints

| Método | Ruta | Función |
|---|---|---|
| GET | `/Admin/Conciliacion` | Bandeja de pagos pendientes con filtros. |
| GET | `/Admin/Conciliacion/Detalle/{id}` | Detalle del pago para conciliación. |
| POST | `/Admin/Conciliacion/Aprobar/{id}` | Aprueba el pago completo. |
| POST | `/Admin/Conciliacion/Rechazar/{id}` | Rechaza el pago con motivo obligatorio. |
| POST | `/Admin/Conciliacion/AprobarParcial/{id}` | Aprueba un monto parcial y rechaza el resto. |
| GET | `/Admin/Conciliacion/SimulacionFifo/{pagoId}` | Muestra previsualización de cómo se aplicaría el pago a las deudas (FIFO). |
| POST | `/Admin/Conciliacion/Notificacion/MarcarEnviado/{pagoId}` | Cambia el estado de notificación a "Enviado". |
| GET | `/Admin/Conciliacion/Notificacion/Link/{pagoId}` | Genera el enlace `wa.me` con el mensaje predefinido para el vecino. |

## Validaciones

| ID | Validación | Mensaje |
|---|---|---|
| VAL-CONC-01 | El motivo de rechazo es obligatorio y debe tener al menos 10 caracteres. | "Debe indicar un motivo de rechazo (mínimo 10 caracteres)." |
| VAL-CONC-02 | El monto de aprobación parcial debe ser mayor a 0 y menor o igual al monto reportado. | "El monto a aprobar debe ser mayor a 0 y no puede exceder el monto reportado." |
| VAL-CONC-03 | No se puede conciliar un pago ya procesado. | "Este pago ya fue procesado por otro administrador." |
| VAL-CONC-04 | El teléfono del vecino debe estar registrado para generar el enlace WhatsApp. | "El vecino no tiene un teléfono registrado. No se puede generar el enlace de notificación." |

## Casos Borde

| ID | Caso | Comportamiento |
|---|---|---|
| CB-CONC-01 | Vecino paga $200 en efectivo USD cuando su deuda total es de $150. | El sistema aprueba $150 y genera Saldo a Favor de $50. El FIFO aplica el pago a la deuda más antigua primero. |
| CB-CONC-02 | Vecino paga $50 cuando tiene deuda de $150 y además tiene Saldo a Favor de $30 de un mes anterior. | El sistema aplica primero el Saldo a Favor ($30), luego el pago ($50), quedando deuda restante de $70. |
| CB-CONC-03 | Admin rechaza un pago sin escribir motivo. | El botón de confirmación permanece deshabilitado hasta que el motivo tenga ≥10 caracteres. |
| CB-CONC-04 | Vecino paga en Bs. por transferencia y el monto convertido a USD (según tasa del momento del reporte) no coincide exactamente con la deuda. | Se aprueba el monto convertido exacto. Cualquier diferencia (por decimales) se maneja como ajuste menor: si la diferencia es < $0.50, se redondea; si es mayor, se genera un ajuste manual. |
| CB-CONC-05 | Admin aprueba un pago pero el vecino cambió de número telefónico. | El enlace WhatsApp se genera con el teléfono registrado en el perfil del vecino al momento de generar el enlace. Si no hay teléfono, se muestra indicación al Admin de que debe solicitar el número al vecino. |
| CB-CONC-06 | Dos admins intentan conciliar el mismo pago simultáneamente. | El primero en confirmar bloquea la operación. El segundo recibe el mensaje "Este pago ya fue procesado por otro administrador." |

## Consideraciones Técnicas

- Estado de pago y notificación: se almacenan como columnas separadas en la tabla `Pago`. El campo `EstadoConciliacion` puede ser: `Pendiente, Aprobado, Rechazado, AprobadoParcial`. El campo `EstadoNotificacion` puede ser: `Pendiente, Listo, Enviado`.
- La lógica FIFO se implementa en el servicio de conciliación. Se consultan las deudas del vecino ordenadas por `MesDeuda ASC, AnioDeuda ASC` (más antigua primero). Se aplica el monto del pago contra cada deuda en ese orden hasta agotar el monto.
- El Saldo a Favor se almacena en la tabla `SaldoFavor` con: `SaldoFavorId`, `ApartamentoId`, `MontoUsd`, `Origen` (PagoId que lo generó), `FechaCreacion`, `MontoUsado`, `FechaUltimoUso`. Se descuenta progresivamente al aplicarse a deudas futuras.
- La tabla `Notificacion` contiene: `NotificacionId`, `PagoId`, `TelefonoVecino`, `Mensaje`, `Estado` (Pendiente/Listo/Enviado), `EnlaceWhatsApp`, `FechaGeneracion`, `FechaEnvio`.
- El enlace Click-to-Share sigue el formato: `https://wa.me/{codigo_pais}{telefono}?text={mensaje_urlencoded}`.
- El mensaje de notificación incluye: nombre del condominio, resultado de la conciliación (aprobado/rechazado/aprobado parcial), monto, mes, y motivo de rechazo (si aplica).
- Ver Módulo de Notificaciones Transversales para detalles del enlace Click-to-Share.
- El `TelefonoVecino` en la tabla `Notificacion` se obtiene del campo `Telefono` del `AppUser` al momento de generar la notificación. No se sincroniza automáticamente si el vecino cambia su número (ver CB-CONC-05). El teléfono se captura originalmente en el pre-registro (Módulo 1, PAN-AUT-07).
