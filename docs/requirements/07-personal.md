# Módulo 7 — Gestión de Personal (v1 simplificada)

## Propósito

Gestionar los pagos de personal del condominio en una versión simplificada (v1). El Admin registra manualmente los montos finales calculados externamente. Existen dos tipos de personal: Nómina (monto fijo ingresado manualmente) y Outsourcing (días trabajados × tarifa diaria, cálculo automático). Cada pago de personal crea automáticamente un gasto ordinario en el Módulo 6. El motor completo de LOTTT (Ley Orgánica del Trabajo) queda diferido a v2.

## Actores

| Actor | Descripción |
|---|---|
| Admin | Registra pagos de personal, edita y elimina registros de personal. |
| Sistema | Calcula automáticamente pagos de Outsourcing (días × tarifa), crea gastos ordinarios en Módulo 6 al registrar un pago, y mantiene la cascada de edición/eliminación. |

## Reglas de Negocio

| ID | Regla |
|---|---|
| RN-PER-01 | En v1, el Admin ingresa manualmente el monto final del pago para personal tipo "Nómina". No hay cálculo de sueldos, deducciones, ni prestaciones sociales. |
| RN-PER-02 | Para personal tipo "Outsourcing", el sistema calcula automáticamente el monto como: `días trabajados × tarifa diaria`. |
| RN-PER-03 | Cada vez que se registra un pago de personal, el sistema crea automáticamente un gasto ordinario en el Módulo 6 con categoría "Personal" y monto igual al pago registrado. |
| RN-PER-04 | La edición de un pago de personal actualiza en cascada el gasto ordinario asociado en el Módulo 6. |
| RN-PER-05 | La eliminación de un pago de personal elimina en cascada el gasto ordinario asociado en el Módulo 6. |
| RN-PER-06 | El motor LOTTT completo (cálculo de prestaciones, utilidades, vacaciones, etc.) NO se implementa en v1. Se difiere a v2. |
| RN-PER-07 | Un registro de personal puede estar Activo o Inactivo (IsActive). Un trabajador inactivo no puede recibir nuevos pagos. |
| RN-PER-08 | El trabajador registrado tiene un tipo: Nómina o Outsourcing. Este tipo no puede cambiarse después de creado. |
| RN-PER-09 | El gasto ordinario creado automáticamente hereda el mes y año del pago de personal. |

## Pantallas

| ID | Pantalla | Descripción | Acceso |
|---|---|---|---|
| PAN-PER-01 | Listado de Personal | Grid paginado con filtros por nombre, tipo (Nómina/Outsourcing), estado (Activo/Inactivo). | Admin |
| PAN-PER-02 | Formulario de Trabajador | Crear/editar trabajador: nombre, apellido, tipo (Nómina/Outsourcing), tarifa diaria (solo Outsourcing), cargo, fecha de ingreso, número de contacto, IsActive. | Admin |
| PAN-PER-03 | Registro de Pago | Formulario para registrar un pago: seleccionar trabajador, mes, año, días trabajados (solo Outsourcing, readonly si Nómina), monto calculado/ingresado, observaciones. | Admin |
| PAN-PER-04 | Historial de Pagos por Trabajador | Lista de pagos registrados a un trabajador específico con montos, meses, fecha de registro. | Admin |

## API / Endpoints

| Método | Ruta | Función |
|---|---|---|
| GET | `/Admin/Personal` | Listado paginado de trabajadores. |
| GET | `/Admin/Personal/Create` | Formulario de nuevo trabajador. |
| POST | `/Admin/Personal/Create` | Crea un trabajador. |
| GET | `/Admin/Personal/Edit/{id}` | Formulario de edición de trabajador. |
| POST | `/Admin/Personal/Edit/{id}` | Actualiza un trabajador. |
| POST | `/Admin/Personal/Deactivate/{id}` | Desactiva un trabajador (IsActive=false). |
| GET | `/Admin/Personal/Pagos/{trabajadorId}` | Historial de pagos del trabajador. |
| GET | `/Admin/Personal/Pagos/Create/{trabajadorId}` | Formulario de nuevo pago. |
| POST | `/Admin/Personal/Pagos/Create` | Crea un pago y genera el gasto ordinario asociado. |
| GET | `/Admin/Personal/Pagos/Edit/{id}` | Formulario de edición de pago. |
| POST | `/Admin/Personal/Pagos/Edit/{id}` | Actualiza el pago y el gasto asociado en cascada. |
| POST | `/Admin/Personal/Pagos/Delete/{id}` | Elimina el pago y el gasto asociado en cascada. |

## Validaciones

| ID | Validación | Mensaje |
|---|---|---|
| VAL-PER-01 | El nombre del trabajador es obligatorio (max 100 caracteres). | "El nombre del trabajador es obligatorio." |
| VAL-PER-02 | El tipo de trabajador (Nómina/Outsourcing) es obligatorio. | "Debe seleccionar el tipo de trabajador." |
| VAL-PER-03 | Para tipo Outsourcing, la tarifa diaria es obligatoria y debe ser > 0. | "La tarifa diaria es obligatoria y debe ser mayor a 0." |
| VAL-PER-04 | Para tipo Outsourcing, los días trabajados deben ser > 0 y ≤ 31. | "Los días trabajados deben ser entre 1 y 31." |
| VAL-PER-05 | Para tipo Nómina, el monto del pago es obligatorio y debe ser > 0. | "El monto del pago es obligatorio y debe ser mayor a 0." |
| VAL-PER-06 | No se puede cambiar el tipo de trabajador (Nómina/Outsourcing) después de creado. | "No se puede cambiar el tipo de trabajador después de creado." |
| VAL-PER-07 | No se puede registrar un pago para un trabajador inactivo. | "No se puede registrar un pago para un trabajador inactivo." |
| VAL-PER-08 | No se puede eliminar un trabajador que tiene pagos registrados (solo desactivar). | "No se puede eliminar el trabajador porque tiene pagos registrados. Puede desactivarlo." |
| VAL-PER-09 | El mes y año del pago no pueden ser futuros. | "No puede registrar un pago en un mes futuro." |

## Casos Borde

| ID | Caso | Comportamiento |
|---|---|---|
| CB-PER-01 | Admin edita el monto de un pago de personal cuyo gasto ordinario asociado ya fue incluido en un cierre de mes. | El sistema permite la edición, pero muestra advertencia: "El gasto asociado a este pago ya fue cerrado en el mes. Los cambios afectarán el próximo cierre." |
| CB-PER-02 | Admin elimina un pago de personal cuyo gasto ordinario asociado ya fue cerrado. | El sistema bloquea la eliminación: "No se puede eliminar el pago porque el gasto asociado al mes {mes}/{anio} ya fue cerrado." |
| CB-PER-03 | Admin intenta crear un pago para un trabajador tipo Nómina pero ingresa días trabajados. | El formulario para Nómina oculta/deshabilita el campo de días trabajados. Solo se habilita para tipo Outsourcing. |
| CB-PER-04 | Se desactiva un trabajador que tiene pagos pendientes de conciliación. | Se permite la desactivación. Los pagos pendientes se mantienen como están. No se pueden crear nuevos pagos para el trabajador. |

## Consideraciones Técnicas

- Tabla `Trabajador`: `TrabajadorId`, `Nombre`, `Apellido`, `Tipo` (Nomina/Outsourcing), `TarifaDiaria` (decimal 18,2, nullable), `Cargo`, `FechaIngreso`, `Telefono`, `IsActive`, campos de auditoría.
- Tabla `PagoPersonal`: `PagoPersonalId`, `TrabajadorId` (FK), `Mes`, `Anio`, `DiasTrabajados` (nullable), `TarifaDiariaUsada` (nullable, copia al momento del pago), `Monto`, `Observaciones`, `GastoId` (FK a Gasto, nullable), campos de auditoría.
- Al crear un `PagoPersonal`, el servicio:
  1. Calcula el monto (si es Outsourcing: `días × tarifa`; si es Nómina: monto ingresado manualmente).
  2. Crea un `Gasto` ordinario con categoría "Personal" automáticamente.
  3. Asigna el `GastoId` al `PagoPersonal`.
- Al editar un `PagoPersonal`, el servicio:
  1. Actualiza el monto del `PagoPersonal`.
  2. Actualiza en cascada el `MontoTotal` del `Gasto` asociado.
- Al eliminar un `PagoPersonal`, el servicio:
  1. Elimina el `Gasto` asociado.
  2. Elimina el `PagoPersonal`.
  3. Si el gasto ya fue cerrado, bloquea la eliminación (ver CB-PER-02).
- El motor LOTTT completo (Ley Orgánica del Trabajo, Trabajadores y Trabajadoras) se difiere a v2. En v1 no se calculan: sueldo base por cargo, deducciones (paro forzoso, FAOV, IVSS, LPH), utilidades, vacaciones, prestaciones sociales (antigüedad), bono vacacional, recargos por horas extras, ni liquidaciones.
- Ver Módulo 6 para la integración automática del gasto ordinario con categoría "Personal".
