# Módulo 4 — Reporte de Pagos del Vecino

## Propósito

Permitir que el Vecino reporte un pago realizado al condominio mediante uno de cuatro métodos: Transferencia Bancaria, Pago Móvil, Efectivo USD o Efectivo Bs. El vecino puede adjuntar capturas de pantalla como comprobante y asignar el pago a un mes específico. Los pagos quedan en estado "Pendiente" hasta que el Admin los concilie (Módulo 5).

## Actores

| Actor | Descripción |
|---|---|
| Vecino | Reporta pagos realizados, adjunta comprobantes y consulta el estado de sus reportes. |
| Sistema | Comprime las capturas de pantalla a ≤300KB, registra el pago en estado Pendiente. |

## Reglas de Negocio

| ID | Regla |
|---|---|
| RN-RPV-01 | El vecino solo puede reportar pagos asociados a su propio `ApartamentoId`. |
| RN-RPV-02 | Los cuatro métodos de pago disponibles son: Transferencia, Pago Móvil, Efectivo USD, Efectivo Bs. |
| RN-RPV-03 | El vecino debe seleccionar el mes al cual desea asignar el pago. |
| RN-RPV-04 | El pago reportado queda en estado "Pendiente" hasta que el Admin lo apruebe o rechace (ver Módulo 5). |
| RN-RPV-05 | El vecino puede cancelar un pago en estado "Pendiente" mientras el Admin no lo haya procesado. |
| RN-RPV-06 | Un pago en estado "Aprobado" o "Rechazado" no puede ser cancelado por el vecino. |
| RN-RPV-07 | Las capturas de pantalla (máximo 3 por pago) se comprimen automáticamente a un tamaño máximo de 300KB cada una. |
| RN-RPV-08 | Los formatos de imagen aceptados son: JPG, PNG, WEBP. No se aceptan PDFs ni otros formatos. |
| RN-RPV-09 | El monto del pago debe ser un valor positivo mayor a 0. |
| RN-RPV-10 | Si el método de pago es Efectivo USD, el monto se registra en USD. Si es Transferencia, Pago Móvil o Efectivo Bs., el monto se registra en Bs. y se convierte a USD usando la tasa BCV vigente al momento del reporte. |
| RN-RPV-11 | No se implementa parser de SMS bancarios en v1. Esta funcionalidad se difiere a v2. |

## Pantallas

| ID | Pantalla | Descripción | Acceso |
|---|---|---|---|
| PAN-RPV-01 | Reportar Pago | Formulario con: método de pago (dropdown), monto, mes/asignación, campo de observaciones, carga de capturas (máx 3). | Vecino |
| PAN-RPV-02 | Mis Pagos | Lista de pagos reportados por el vecino con su estado (Pendiente/Aprobado/Rechazado/Cancelado). | Vecino |
| PAN-RPV-03 | Detalle del Pago | Vista del pago seleccionado con todos sus datos, capturas adjuntas y motivo de rechazo (si aplica). | Vecino |
| PAN-RPV-04 | Cancelar Pago | Confirmación para cancelar un pago pendiente. | Vecino |

## API / Endpoints

| Método | Ruta | Función |
|---|---|---|
| GET | `/Vecino/Pagos/Reportar` | Formulario para reportar un nuevo pago. |
| POST | `/Vecino/Pagos/Reportar` | Guarda el pago reportado con sus capturas comprimidas. |
| GET | `/Vecino/Pagos` | Listado de pagos del vecino con filtros por estado y mes. |
| GET | `/Vecino/Pagos/Detalle/{id}` | Detalle del pago seleccionado. |
| POST | `/Vecino/Pagos/Cancelar/{id}` | Cambia el estado del pago a "Cancelado" (solo si está Pendiente). |
| GET | `/Vecino/Pagos/Captura/{pagoId}/{capturaId}` | Muestra la captura comprimida (imagen redimensionada para vista previa). |

## Validaciones

| ID | Validación | Mensaje |
|---|---|---|
| VAL-RPV-01 | El monto debe ser mayor a 0. | "El monto del pago debe ser mayor a 0." |
| VAL-RPV-02 | Debe seleccionar un mes de asignación. | "Debe seleccionar el mes al que desea asignar este pago." |
| VAL-RPV-03 | El mes de asignación no puede ser futuro. | "No puede reportar un pago para un mes futuro." |
| VAL-RPV-04 | El formato de la captura debe ser JPG, PNG o WEBP. | "Formato de imagen no aceptado. Use JPG, PNG o WEBP." |
| VAL-RPV-05 | El tamaño de cada captura después de comprimir no debe exceder 300KB. | "La imagen no pudo comprimirse a menos de 300KB. Intente con una imagen de menor resolución." |
| VAL-RPV-06 | Máximo 3 capturas por pago. | "Solo puede adjuntar hasta 3 capturas por pago." |
| VAL-RPV-07 | No puede cancelar un pago que ya fue procesado (Aprobado/Rechazado). | "No puede cancelar un pago que ya fue procesado por el administrador." |
| VAL-RPV-08 | Solo puede reportar pagos para su propio apartamento. | (403 Forbidden) |

## Casos Borde

| ID | Caso | Comportamiento |
|---|---|---|
| CB-RPV-01 | Vecino intenta adjuntar un archivo de más de 10MB (antes de compresión). | El servidor rechaza el archivo con mensaje: "El archivo es demasiado grande. Tamaño máximo permitido: 10MB." |
| CB-RPV-02 | Vecino reporta un pago en Bs. y la tasa BCV no está disponible. | El sistema muestra advertencia: "La tasa BCV no está disponible. El pago se registrará en Bs. y se convertirá cuando la tasa esté disponible." El pago queda en estado "Pendiente" con tasa pendiente. |
| CB-RPV-03 | Vecino cancela un pago pendiente y luego quiere revertir la cancelación. | No puede. Una vez cancelado, el pago no puede reactivarse. Debe reportar un nuevo pago. |
| CB-RPV-04 | Vecino intenta reportar un pago para un mes que ya fue cerrado por el Admin. | Se muestra mensaje: "El mes seleccionado ya fue cerrado. Contacte al administrador si necesita realizar un ajuste." |
| CB-RPV-05 | Vecino reporta un pago con monto en USD pero selecciona método "Efectivo Bs." | Validación cruzada: si el método es "Efectivo Bs." o "Transferencia" o "Pago Móvil", el monto se ingresa en Bs. Si es "Efectivo USD", el monto se ingresa en USD. El formulario muestra la moneda correspondiente según el método seleccionado. |

## Consideraciones Técnicas

- La compresión de imágenes se realiza en el servidor usando ImageSharp (SixLabors.ImageSharp) o SkiaSharp. El algoritmo de compresión debe reducir la imagen manteniendo la mayor calidad posible hasta alcanzar ≤300KB. Si la imagen original ya es ≤300KB, no se comprime.
- Los archivos se almacenan en el sistema de archivos del servidor (`wwwroot/uploads/pagos/{pagoId}/`) con nombres generados (GUID + extensión). No se almacenan en la base de datos.
- La tabla `Pago` contiene: `PagoId`, `ApartamentoId`, `VecinoUserId`, `MetodoPago` (enum), `Monto`, `Moneda` (USD/BS), `TasaBcvUsada`, `MontoUsd`, `MesAsignacion`, `AnioAsignacion`, `Estado` (Pendiente/Aprobado/Rechazado/Cancelado), `Observaciones`, `MotivoRechazo`, `FechaReporte`, `FechaProcesamiento`, `AprobadoPorUserId`, campos de auditoría.
- La tabla `PagoCaptura` contiene: `PagoCapturaId`, `PagoId`, `NombreArchivo`, `RutaArchivo`, `ContentType`, `TamañoBytes`.
- Los métodos de pago se almacenan como enum: `Transferencia = 1, PagoMovil = 2, EfectivoUsd = 3, EfectivoBs = 4`.
- No se implementa OCR, parser de SMS ni lectura de imágenes bancarias en v1.
- Se usa `IFormFile` para la carga de archivos en el controlador.
