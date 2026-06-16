# Módulo 6 — Gestión de Gastos

## Propósito

Administrar los gastos del condominio clasificados como Ordinarios (distribución por alícuota entre todos los apartamentos) y Extraordinarios (cuota fija o por alícuota). Incluye la gestión de categorías de gasto, proveedores, el cierre de mes para el cálculo de la cuota ordinaria del próximo mes, el fondo de reserva (10% automático) y la distribución en cuotas para gastos extraordinarios grandes.

## Actores

| Actor | Descripción |
|---|---|
| Admin | Gestiona gastos ordinarios y extraordinarios, categorías, proveedores, cierra el mes y configura la distribución de cuotas. |
| Sistema | Calcula automáticamente el fondo de reserva, distribuye gastos ordinarios por alícuota y genera las cuotas mensuales de cada apartamento. |

## Reglas de Negocio

| ID | Regla |
|---|---|
| RN-GAS-01 | Un gasto Ordinario se distribuye entre todos los apartamentos activos del condominio proporcionalmente a su alícuota. |
| RN-GAS-02 | Un gasto Extraordinario puede distribuirse como cuota fija (mismo monto para cada apartamento) o por alícuota. |
| RN-GAS-03 | Las categorías de gasto son una tabla maestra con IsActive. Ejemplos predefinidos: "Personal", "Mantenimiento", "Servicios Públicos", "Administrativos", "Seguros", "Fondo de Reserva", "Otros". |
| RN-GAS-04 | Los proveedores son opcionales y se relacionan con los gastos. Un proveedor puede tener múltiples gastos. |
| RN-GAS-05 | Todo gasto ordinario tiene un 10% adicional automático destinado al Fondo de Reserva (calculado sobre el monto del gasto). |
| RN-GAS-06 | El cierre de mes ejecuta: (a) suma de todos los gastos ordinarios del mes + gastos extraordinarios del mes; (b) cálculo de cuota ordinaria base; (c) determinación de la cuota del próximo mes (base + fondo de reserva); (d) generación de cuotas por apartamento. |
| RN-GAS-07 | Un gasto extraordinario cuyo monto total supere un límite configurable (ej: $1,000 USD) puede distribuirse en cuotas mensuales (2, 3, 6, 12 cuotas). |
| RN-GAS-08 | La distribución de gastos extraordinarios en cuotas comienza en el mes siguiente al cierre actual. |
| RN-GAS-09 | El Fondo de Reserva es un gasto ordinario con categoría "Fondo de Reserva" y no genera un nuevo cálculo de 10%. |
| RN-GAS-10 | No se puede cerrar un mes si ya existe un cierre para ese mismo período. |
| RN-GAS-11 | La cuota mensual de un apartamento incluye: cuota ordinaria (gastos ordinarios × alícuota + fondo de reserva) + cuotas de gastos extraordinarios activas. |
| RN-GAS-12 | Un gasto creado por el Módulo 7 (Personal) se registra automáticamente como gasto ordinario con categoría "Personal". |

## Pantallas

| ID | Pantalla | Descripción | Acceso |
|---|---|---|---|
| PAN-GAS-01 | Listado de Gastos | Grid paginado con filtros por tipo (Ordinario/Extraordinario), categoría, mes, proveedor. | Admin |
| PAN-GAS-02 | Formulario de Gasto | Crear/editar gasto: descripción, tipo (Ordinario/Extraordinario), categoría, monto total, proveedor (opcional), mes, notas. Si es Extraordinario: tipo de distribución (fija/alícuota), número de cuotas (si aplica). | Admin |
| PAN-GAS-03 | Gestión de Categorías | CRUD de categorías de gasto (maestra con IsActive). | Admin |
| PAN-GAS-04 | Gestión de Proveedores | CRUD de proveedores: nombre, RIF/Jurídico, teléfono, email, dirección. | Admin |
| PAN-GAS-05 | Cierre de Mes | Pantalla para ejecutar el cierre del mes actual: muestra resumen de gastos del mes, cálculo de cuota ordinaria base, fondo de reserva, cuota resultante. Confirmación antes de ejecutar. | Admin |
| PAN-GAS-06 | Historial de Cierres | Lista de meses cerrados con indicadores: total gastos, cuota ordinaria base, fondo de reserva. | Admin |
| PAN-GAS-07 | Distribución de Extraordinarios | Vista que muestra cómo se distribuye un gasto extraordinario en cuotas (si aplica). | Admin |

## API / Endpoints

| Método | Ruta | Función |
|---|---|---|
| GET | `/Admin/Gastos` | Listado paginado de gastos. |
| GET | `/Admin/Gastos/Create` | Formulario de nuevo gasto. |
| POST | `/Admin/Gastos/Create` | Crea un gasto y genera su distribución. |
| GET | `/Admin/Gastos/Edit/{id}` | Formulario de edición de gasto. |
| POST | `/Admin/Gastos/Edit/{id}` | Actualiza un gasto. |
| POST | `/Admin/Gastos/Delete/{id}` | Elimina un gasto (solo si no tiene cuotas generadas). |
| GET | `/Admin/CategoriasGasto` | CRUD de categorías de gasto. |
| GET | `/Admin/Proveedores` | CRUD de proveedores. |
| GET | `/Admin/Gastos/CierreMes` | Pantalla de cierre de mes con resumen. |
| POST | `/Admin/Gastos/CierreMes/Ejecutar` | Ejecuta el cierre del mes, genera cuotas. |
| GET | `/Admin/Gastos/CierreMes/Historial` | Historial de cierres de mes. |
| GET | `/Admin/Gastos/Distribucion/{gastoId}` | Muestra la distribución de un gasto. |

## Validaciones

| ID | Validación | Mensaje |
|---|---|---|
| VAL-GAS-01 | El monto del gasto debe ser mayor a 0. | "El monto del gasto debe ser mayor a 0." |
| VAL-GAS-02 | La descripción del gasto es obligatoria (max 500 caracteres). | "La descripción del gasto es obligatoria." |
| VAL-GAS-03 | La categoría del gasto debe existir y estar activa. | "La categoría seleccionada no existe o no está activa." |
| VAL-GAS-04 | No se puede cerrar un mes que ya fue cerrado. | "El mes {mes}/{anio} ya fue cerrado." |
| VAL-GAS-05 | No se puede eliminar un gasto que tiene cuotas generadas. | "No se puede eliminar el gasto porque ya se generaron cuotas a partir de él." |
| VAL-GAS-06 | El número de cuotas para un gasto extraordinario debe ser 2, 3, 6 o 12. | "Las opciones de cuotas son: 2, 3, 6 o 12." |
| VAL-GAS-07 | El monto de un gasto extraordinario debe superar el límite configurable para habilitar cuotas. | "El monto del gasto no supera el límite para distribución en cuotas. ¿Desea continuar con pago único?" |

## Casos Borde

| ID | Caso | Comportamiento |
|---|---|---|
| CB-GAS-01 | Admin cierra el mes sin haber registrado gastos. | El sistema muestra advertencia: "No hay gastos registrados en este mes. Se generará una cuota ordinaria de $0.00 más fondo de reserva ($0.00). ¿Desea continuar?" |
| CB-GAS-02 | Un gasto extraordinario de $5,000 se distribuye en 6 cuotas; se paga la cuota 3 y luego se elimina el gasto. | No se puede eliminar porque ya tiene cuotas generadas. Debe finalizar el ciclo de cuotas o anularlas manualmente. |
| CB-GAS-03 | Admin intenta crear un gasto ordinario con categoría inactiva. | El dropdown de categorías solo muestra categorías activas. Si se intenta enviar un valor manipulado, el servidor rechaza con mensaje de validación. |
| CB-GAS-04 | El cierre de mes genera cuotas para apartamentos que no tienen residentes asignados. | Las cuotas se generan igualmente. El apartamento queda con deuda. El Admin puede gestionar el cobro manualmente. |
| CB-GAS-05 | Se agrega un gasto ordinario después del cierre de mes. | El gasto se registra en el mes actual (siguiente período). No afecta el mes ya cerrado. |

## Consideraciones Técnicas

- Tabla `CategoriaGasto`: `CategoriaGastoId`, `Nombre`, `Descripcion`, `IsActive`, campos de auditoría. Tabla maestra con IsActive.
- Tabla `Proveedor`: `ProveedorId`, `Nombre`, `Rif`, `Telefono`, `Email`, `Direccion`, `IsActive`, campos de auditoría.
- Tabla `Gasto`: `GastoId`, `Tipo` (Ordinario/Extraordinario), `CategoriaGastoId` (FK), `ProveedorId` (FK, nullable), `Descripcion`, `MontoTotal`, `Mes`, `Anio`, `TipoDistribucion` (Fija/PorAlícuota), `NumeroCuotas` (nullable), `FechaGasto`, `EsFondoReserva` (bool), campos de auditoría.
- Tabla `DistribucionGasto`: `DistribucionGastoId`, `GastoId`, `ApartamentoId`, `Monto`, `MesInicio`, `MesFin` (para cuotas múltiples).
- Tabla `CuotaMensual`: `CuotaMensualId`, `ApartamentoId`, `Mes`, `Anio`, `MontoOrdinario`, `MontoFondoReserva`, `MontoExtraordinario`, `MontoTotal`, `Estado` (Pendiente/Pagada/ParciamentePagada).
- Tabla `CierreMes`: `CierreMesId`, `Mes`, `Anio`, `TotalGastosOrdinarios`, `TotalGastosExtraordinarios`, `FondoReserva`, `CuotaBase`, `FechaCierre`, `CerradoPorUserId`.
- El Fondo de Reserva se calcula como 10% del total de gastos ordinarios (antes de distribución). Ej: si gastos ordinarios suman $10,000, el fondo de reserva es $1,000. La cuota base a distribuir es $10,000 + $1,000 = $11,000.
- El gasto por "Personal" se crea automáticamente desde el Módulo 7 (ver RN-GAS-12). Tiene categoría "Personal" predefinida.
- Ver Módulo 7 para la integración automática de gastos de personal.
