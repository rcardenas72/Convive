# Módulo 2 — Gestión de Condominio, Torres, Apartamentos y Residentes

## Propósito

Permitir la configuración inicial y mantenimiento de la estructura física y social del condominio: el condominio mismo, las torres (edificios), los apartamentos con sus alícuotas, y los residentes (propietarios e inquilinos) asociados a los apartamentos.

## Actores

| Actor | Descripción |
|---|---|
| Super-Admin | Crea y configura el condominio inicial (nombre, dirección, moneda, etc.). |
| Admin | Gestiona torres, apartamentos y residentes del condominio. |

## Reglas de Negocio

| ID | Regla |
|---|---|
| RN-CON-01 | Un condominio tiene cero o más torres. Una torre pertenece a un solo condominio. |
| RN-CON-02 | Una torre tiene cero o más apartamentos. Un apartamento pertenece a una sola torre. |
| RN-CON-03 | Un residente puede asociarse a uno o más apartamentos (relación N:N). Ejemplo: un propietario con 3 apartamentos. |
| RN-CON-04 | Un apartamento puede tener uno o más residentes asociados. Ejemplo: propietario + inquilino. |
| RN-CON-05 | Cada residente tiene un tipo: Propietario o Inquilino. Un residente puede tener un tipo diferente por cada apartamento al que está asociado. |
| RN-CON-06 | La alícuota de cada apartamento es un valor decimal con precisión (6,4) — 6 dígitos totales, 4 decimales (ej: 1.2500). |
| RN-CON-07 | La suma de las alícuotas de todos los apartamentos de un condominio NO puede exceder 100.0000. |
| RN-CON-08 | Torres, Apartamentos y Residentes usan el patrón IsActive (borrado lógico). Solo los registros activos se consideran en dropdowns y cálculos. |
| RN-CON-09 | No se puede eliminar físicamente una torre, apartamento o residente. Solo se desactivan (IsActive = false). |
| RN-CON-10 | No se puede desactivar una torre si tiene apartamentos activos asociados. |
| RN-CON-11 | No se puede desactivar un apartamento si tiene residentes activos asociados. |
| RN-CON-12 | El código de apartamento debe ser único dentro de una torre (ej: "A-101", "PB-01"). |
| RN-CON-13 | El email del residente debe ser único en el sistema. |
| RN-CON-14 | La configuración inicial del condominio solo la realiza el Super-Admin. El Admin no puede modificar los datos del condominio. |

## Pantallas

| ID | Pantalla | Descripción | Acceso |
|---|---|---|---|
| PAN-CON-01 | Configuración del Condominio | Formulario para crear/editar datos del condominio (nombre, dirección, teléfono, email, moneda principal, país, ciudad). | Super-Admin |
| PAN-CON-02 | Listado de Torres | Grid con paginación que muestra torres del condominio activo. Con filtro por nombre. | Admin, Super-Admin |
| PAN-CON-03 | Formulario de Torre | Crear/editar torre: nombre, código (ej: "A", "B"), dirección (opcional), cantidad de pisos, cantidad de aptos por piso. | Admin, Super-Admin |
| PAN-CON-04 | Listado de Apartamentos | Grid paginado con filtros por torre, piso, código, estado (activo/inactivo). Muestra código, torre, piso, alícuota, residentes. | Admin, Super-Admin |
| PAN-CON-05 | Formulario de Apartamento | Crear/editar apartamento: torre, piso, código, alícuota, área (m² opcional). | Admin, Super-Admin |
| PAN-CON-06 | Listado de Residentes | Grid paginado con filtros por nombre, email, tipo (propietario/inquilino), estado. | Admin, Super-Admin |
| PAN-CON-07 | Formulario de Residente | Crear/editar residente: nombre, apellido, email, teléfono, observaciones. | Admin, Super-Admin |
| PAN-CON-08 | Asignación Apartamento-Residente | Pantalla para asociar/desasociar residentes a apartamentos. Incluye selección de tipo (Propietario/Inquilino) por cada asociación. | Admin, Super-Admin |

## API / Endpoints

| Método | Ruta | Función |
|---|---|---|
| GET | `/Admin/Condominio/Config` | Muestra formulario de configuración del condominio. |
| POST | `/Admin/Condominio/Config` | Guarda configuración del condominio. |
| GET | `/Admin/Torres` | Listado paginado de torres. |
| GET | `/Admin/Torres/Create` | Formulario de nueva torre. |
| POST | `/Admin/Torres/Create` | Crea una torre. |
| GET | `/Admin/Torres/Edit/{id}` | Formulario de edición de torre. |
| POST | `/Admin/Torres/Edit/{id}` | Actualiza una torre. |
| POST | `/Admin/Torres/Deactivate/{id}` | Desactiva una torre (IsActive=false). |
| GET | `/Admin/Apartamentos` | Listado paginado de apartamentos. |
| GET | `/Admin/Apartamentos/Create` | Formulario de nuevo apartamento. |
| POST | `/Admin/Apartamentos/Create` | Crea un apartamento. |
| GET | `/Admin/Apartamentos/Edit/{id}` | Formulario de edición de apartamento. |
| POST | `/Admin/Apartamentos/Edit/{id}` | Actualiza un apartamento. |
| POST | `/Admin/Apartamentos/Deactivate/{id}` | Desactiva un apartamento. |
| GET | `/Admin/Residentes` | Listado paginado de residentes. |
| GET | `/Admin/Residentes/Create` | Formulario de nuevo residente. |
| POST | `/Admin/Residentes/Create` | Crea un residente. |
| GET | `/Admin/Residentes/Edit/{id}` | Formulario de edición de residente. |
| POST | `/Admin/Residentes/Edit/{id}` | Actualiza un residente. |
| POST | `/Admin/Residentes/Deactivate/{id}` | Desactiva un residente. |
| GET | `/Admin/Apartamentos/{apartamentoId}/Residentes` | Muestra residentes asociados a un apartamento. |
| POST | `/Admin/Apartamentos/{apartamentoId}/Residentes/Assign` | Asocia un residente a un apartamento con tipo. |
| POST | `/Admin/Apartamentos/{apartamentoId}/Residentes/Unassign` | Desasocia un residente de un apartamento. |

## Validaciones

| ID | Validación | Mensaje |
|---|---|---|
| VAL-CON-01 | El nombre del condominio es obligatorio (max 200 caracteres). | "El nombre del condominio es obligatorio." |
| VAL-CON-02 | El código de torre es obligatorio (max 10 caracteres). | "El código de torre es obligatorio." |
| VAL-CON-03 | El código de apartamento es obligatorio y único dentro de la torre. | "Ya existe un apartamento con ese código en la torre seleccionada." |
| VAL-CON-04 | La alícuota debe ser un número positivo con hasta 4 decimales. | "La alícuota debe ser un número positivo." |
| VAL-CON-05 | La suma de alícuotas de todos los apartamentos activos del condominio no puede exceder 100.0000. | "La suma de alícuotas no puede exceder 100.0000. Si modifica esta alícuota, la suma total sería {suma}." |
| VAL-CON-06 | El email del residente debe tener formato válido y ser único. | "Ya existe un residente con ese email." |
| VAL-CON-07 | El nombre del residente es obligatorio (max 100 caracteres). | "El nombre del residente es obligatorio." |
| VAL-CON-08 | No se puede desactivar una torre con apartamentos activos. | "No se puede desactivar la torre porque tiene apartamentos activos asociados." |
| VAL-CON-09 | No se puede desactivar un apartamento con residentes activos. | "No se puede desactivar el apartamento porque tiene residentes activos asociados." |
| VAL-CON-10 | Un residente no puede asociarse al mismo apartamento más de una vez. | "El residente ya está asociado a este apartamento." |

## Casos Borde

| ID | Caso | Comportamiento |
|---|---|---|
| CB-CON-01 | Admin intenta crear un apartamento cuya alícuota, sumada a las existentes, supera 100%. | El sistema rechaza la operación con el mensaje de validación correspondiente y muestra la suma actual + la nueva propuesta. |
| CB-CON-02 | Se desactiva un residente que es el único propietario de un apartamento. | El sistema permite la desactivación pero muestra una advertencia: "Este residente es el único propietario de X apartamento(s)." |
| CB-CON-03 | Admin edita la alícuota de un apartamento reduciéndola, dejando "espacio" para nuevos apartamentos. | El sistema recalcula y permite la operación si la suma total sigue siendo ≤ 100.0000. |
| CB-CON-04 | Se intenta crear un apartamento sin que existan torres. | El sistema bloquea la creación: "Debe crear al menos una torre antes de agregar apartamentos." |
| CB-CON-05 | Se reactiva (IsActive=true) una torre que fue desactivada. | El sistema permite la reactivación. Los apartamentos que estaban activos antes de la desactivación conservan su estado. |
| CB-CON-06 | Se asocia un residente como inquilino a un apartamento donde ya existe un propietario. | El sistema lo permite. No hay restricción de "un propietario por apartamento". |

## Consideraciones Técnicas

- La alícuota se almacena como `decimal(6,4)` en la base de datos.
- La relación N:N entre residentes y apartamentos se implementa con una tabla intermedia `ApartamentoResidente` que incluye:
  - `ApartamentoId` (FK)
  - `ResidenteId` (FK)
  - `Tipo` (enum: Propietario/Inquilino)
  - `IsActive` (para desasociación lógica)
  - Campos de auditoría (`InsUser`, `InsDate`, `UpdUser`, `UpdDate`)
- Torres, Apartamentos y Residentes heredan de `AuditableEntity`.
- El patrón IsActive sigue las reglas de la sección "Tablas maestras con IsActive" de `docs/ARCHITECTURE.md`.
- El Super-Admin tiene su propia interfaz separada para la configuración del condominio, con permisos específicos.
- El condominio se almacena en una tabla `Condominio` con un solo registro activo (Singleton). El Super-Admin puede modificarlo.
- Al crear un nuevo condominio, se inicializan datos maestros por defecto (categorías de gasto, rol Admin, etc.).
