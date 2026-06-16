# Módulo 1 — Autenticación y Seguridad

## Propósito

Permitir el acceso seguro al sistema "Convive" mediante tres mecanismos de autenticación: OTP generado por el administrador, Google Login (OAuth 2.0) y PIN de 4 dígitos para acceso rápido. El sistema NO utiliza Azure AD. El administrador es responsable de pre-registrar a los vecinos antes de que estos puedan acceder.

## Actores

| Actor | Descripción |
|---|---|
| Super-Admin | Usuario con permisos globales; único rol que puede gestionar usuarios, roles, permisos y la configuración del condominio. |
| Admin | Administrador del condominio; puede pre-registrar vecinos, generar OTPs y gestionar datos del condominio. |
| Vecino | Residente del condominio (propietario o inquilino) con acceso limitado a sus propios datos y los de su apartamento. |
| Usuario Anónimo | Visitante no autenticado; solo ve la pantalla de login. |

## Reglas de Negocio

| ID | Regla |
|---|---|
| RN-AUT-01 | El único registro de usuarios lo realiza el Admin o Super-Admin mediante pre-registro. No existe auto-registro público. |
| RN-AUT-02 | El OTP es un código numérico de 6 dígitos generado por el Admin en pantalla, visible una única vez, con vigencia de 5 minutos. |
| RN-AUT-03 | Un OTP expirado no puede reutilizarse. El Admin debe generar un nuevo OTP. |
| RN-AUT-04 | El Google Login solo está disponible para vecinos que hayan sido pre-registrados con su correo Gmail. |
| RN-AUT-05 | El PIN de 4 dígitos es opcional y lo define el vecino después de su primer inicio de sesión exitoso. |
| RN-AUT-06 | El PIN de 4 dígitos solo se habilita si el navegador del vecino tiene una cookie técnica persistente (`Convive_DeviceToken`) que se establece tras un inicio de sesión exitoso por OTP o Google Login. Esto garantiza que el PIN solo pueda usarse desde navegadores donde el vecino ya se autenticó previamente con un método fuerte. |
| RN-AUT-07 | Un vecino autenticado solo puede ver y operar sobre los datos asociados a su `ApartamentoId`. |
| RN-AUT-08 | El Admin no puede ver datos financieros de otros condominios (aislamiento por condominio). |
| RN-AUT-09 | El Super-Admin puede ver y operar sobre todos los condominios. |
| RN-AUT-10 | Todo intento de autenticación fallido se registra en la auditoría del sistema. |
| RN-AUT-11 | La sesión expira después de 60 minutos de inactividad. El usuario debe autenticarse nuevamente. |
| RN-AUT-12 | No se usa Azure AD bajo ninguna circunstancia. La autenticación es propia del sistema (OTP + Google Login + PIN). |
| RN-AUT-13 | El número de teléfono del vecino es obligatorio en el pre-registro. Se almacena como 11 dígitos numéricos sin código de país (+58) para normalización y se usa para notificaciones WhatsApp (Módulo 5) y conciliación de Pago Móvil (Módulo 4). |
| RN-AUT-14 | La cookie `Convive_DeviceToken` se crea después de un login exitoso por OTP o Google Login. Tiene expiración de 30 días y se renueva automáticamente en cada nuevo inicio de sesión por OTP o Google Login. La cookie es HTTP-only, Secure y SameSite=Lax. No contiene información del usuario; es solo una marca de verificación ("this browser has been authenticated before"). |

## Pantallas

| ID | Pantalla | Descripción | Acceso |
|---|---|---|---|
| PAN-AUT-01 | Login | Formulario con opciones: "Ingresar con OTP", "Ingresar con Google" e "Ingresar con PIN". | Anónimo |
| PAN-AUT-02 | Login OTP | Campo para ingresar el código de 6 dígitos recibido. | Anónimo |
| PAN-AUT-03 | Login Google | Botón de redirección a Google OAuth 2.0. | Anónimo |
| PAN-AUT-04 | Login PIN | Campo para ingresar PIN de 4 dígitos (solo si el vecino ya configuró PIN). | Vecino con PIN |
| PAN-AUT-05 | Configurar PIN | Pantalla donde el vecino establece o cambia su PIN de 4 dígitos después de autenticarse. | Vecino |
| PAN-AUT-06 | Generar OTP | Pantalla del Admin donde genera un OTP para un vecino pre-registrado. El código se muestra en pantalla una única vez. | Admin |
| PAN-AUT-07 | Pre-registro de Vecino | Formulario donde el Admin registra a un nuevo vecino: nombre, apellido, email, teléfono, tipo (Propietario/Inquilino), ApartamentoId. | Admin |
| PAN-AUT-08 | Cerrar Sesión | Acción que destruye la sesión actual y redirige al login. | Todos los autenticados |

## API / Endpoints

| Método | Ruta | Función |
|---|---|---|
| GET | `/Auth/Login` | Muestra la pantalla de login con las 3 opciones. |
| POST | `/Auth/LoginOtp` | Valida el OTP ingresado e inicia sesión. |
| POST | `/Auth/LoginGoogle` | Procesa la respuesta de Google OAuth 2.0 e inicia sesión. |
| POST | `/Auth/LoginPin` | Valida el PIN de 4 dígitos e inicia sesión. |
| GET | `/Auth/Logout` | Cierra la sesión y redirige al login. |
| GET | `/Auth/SetupPin` | Muestra el formulario para configurar/cambiar el PIN. |
| POST | `/Auth/SetupPin` | Guarda el nuevo PIN de 4 dígitos. |
| GET | `/Admin/GenerateOtp` | Muestra el formulario para seleccionar vecino y generar OTP. |
| POST | `/Admin/GenerateOtp` | Genera un nuevo OTP de 6 dígitos para el vecino seleccionado y lo muestra en pantalla. |
| GET | `/Admin/PreRegister` | Muestra el formulario de pre-registro de vecino. |
| POST | `/Admin/PreRegister` | Crea el registro del vecino (nombre, apellido, email, teléfono, tipo, ApartamentoId) y lo habilita para autenticarse. |

## Validaciones

| ID | Validación | Mensaje |
|---|---|---|
| VAL-AUT-01 | El OTP debe ser numérico de exactamente 6 dígitos. | "El código OTP debe ser numérico de 6 dígitos." |
| VAL-AUT-02 | El OTP no debe estar expirado (5 min desde generación). | "El código OTP ha expirado. Solicite uno nuevo al administrador." |
| VAL-AUT-03 | El OTP debe corresponder al vecino que intenta autenticarse. | "Código OTP inválido." |
| VAL-AUT-04 | El email de Google debe coincidir con un vecino pre-registrado. | "No tiene acceso al sistema. Contacte al administrador." |
| VAL-AUT-05 | El PIN debe ser numérico de exactamente 4 dígitos. | "El PIN debe ser numérico de 4 dígitos." |
| VAL-AUT-06 | El PIN debe coincidir con el almacenado para el vecino. | "PIN incorrecto." |
| VAL-AUT-07 | El email del pre-registro no debe estar duplicado. | "Ya existe un vecino registrado con ese email." |
| VAL-AUT-08 | El email del pre-registro debe tener formato válido. | "El formato del email no es válido." |
| VAL-AUT-09 | El ApartamentoId del pre-registro debe existir y estar activo. | "El apartamento seleccionado no existe o no está activo." |
| VAL-AUT-10 | El teléfono debe ser numérico de exactamente 11 dígitos (formato Venezuela: 04121234567). | "El número de teléfono debe tener 11 dígitos (ej: 04121234567)." |
| VAL-AUT-11 | El teléfono no debe estar duplicado entre vecinos activos del mismo condominio. | "Ya existe un vecino registrado con ese número de teléfono." |
| VAL-AUT-12 | El endpoint de Login con PIN debe verificar la existencia de la cookie `Convive_DeviceToken`. Si no existe, se rechaza el login por PIN. | "No puede iniciar sesión con PIN desde este navegador. Inicie sesión con OTP o Google primero." |

## Casos Borde

| ID | Caso | Comportamiento |
|---|---|---|
| CB-AUT-01 | Vecino intenta autenticarse con OTP expirado. | Se muestra mensaje "El código OTP ha expirado. Solicite uno nuevo al administrador." y se redirige al login. |
| CB-AUT-02 | Vecino no pre-registrado intenta Google Login. | Se muestra mensaje "No tiene acceso al sistema. Contacte al administrador." y se redirige al login. |
| CB-AUT-03 | Admin genera OTP para vecino que ya tiene un OTP activo. | Se invalida el OTP anterior y se genera uno nuevo. Se muestra advertencia al Admin. |
| CB-AUT-04 | Vecino con PIN configurado olvida su PIN. | Debe iniciar sesión por OTP o Google Login, luego puede reconfigurar el PIN desde la pantalla de configuración. |
| CB-AUT-05 | Vecino intenta acceder a datos de otro apartamento modificando la URL. | El sistema verifica el ApartamentoId del usuario autenticado contra el recurso solicitado. Si no coincide, retorna 403. |
| CB-AUT-06 | Sesión expirada durante el uso. | El próximo request redirige al login. Se preserva el mensaje "Su sesión ha expirado. Inicie sesión nuevamente." |
| CB-AUT-07 | Admin cierra el navegador antes de copiar/anotar el OTP. | El OTP se perdió. Debe generar uno nuevo. El OTP anterior queda inválido. |
| CB-AUT-08 | Múltiples intentos fallidos de PIN (3 consecutivos). | Se bloquea el acceso por PIN durante 15 minutos y se registra en auditoría. |
| CB-AUT-09 | Vecino con PIN configurado intenta login por PIN desde un navegador/equipo donde nunca se autenticó por OTP o Google (cookie ausente). | El sistema rechaza el login por PIN con mensaje "No puede iniciar sesión con PIN desde este navegador. Inicie sesión con OTP o Google primero." y redirige a PAN-AUT-01 (Login). |
| CB-AUT-10 | Vecino borró las cookies del navegador y luego intenta login por PIN. | Misma lógica que CB-AUT-09. Debe autenticarse nuevamente por OTP o Google para regenerar la cookie. |

## Consideraciones Técnicas

- El OTP se almacena en la tabla `OtpCodes` con los campos: `OtpId`, `UserId`, `Code` (hash SHA256), `ExpiresAt`, `IsUsed`, `CreatedAt`. No se almacena el código en texto plano.
- Google Login usa OAuth 2.0 con el flujo de autorización estándar. Se configuran `ClientId` y `ClientSecret` en `appsettings.json`.
- El PIN se almacena con hash (BCrypt o similar). Nunca en texto plano.
- La sesión se maneja con cookies autenticadas (ASP.NET Core Authentication Middleware) con expiración absoluta de 60 minutos y expiración deslizante de 20 minutos.
- El bloqueo por PIN fallido se maneja en memoria (`IMemoryCache`) con clave `pin_block_{UserId}`.
- NO se implementa Azure AD bajo ninguna circunstancia.
- Todos los endpoints POST deben incluir `[ValidateAntiForgeryToken]`.
- El pre-registro crea un `AppUser` con `IsActive = true` y sin contraseña (solo OTP/Google habilitados).
- El número de teléfono del vecino se almacena en la tabla `AppUser` como `Telefono` (string de 11 caracteres, solo dígitos, sin código de país). El formato interno es 11 dígitos: 04121234567. No se almacena el prefijo +58. El formato de visualización puede incluir máscara (ej: 0412-123.45.67) pero el almacenamiento es normalizado.
- Mecanismo de "mismo dispositivo" para PIN:
  a) Tras un login exitoso por OTP o Google Login, el servidor establece una cookie persistente llamada `Convive_DeviceToken` con las siguientes características:
     - Valor: GUID aleatorio generado por el servidor (no contiene datos del usuario).
     - HTTP-only: true (no accesible desde JavaScript).
     - Secure: true (solo HTTPS).
     - SameSite: Lax.
     - Expiración: 30 días desde la última autenticación fuerte.
     - Renovación: en cada nuevo login OTP/Google exitoso, se regenera el GUID y se extiende la expiración.
  b) El endpoint `POST /Auth/LoginPin` verifica la presencia de esta cookie. Si no existe, retorna error "No puede iniciar sesión con PIN desde este navegador. Inicie sesión con OTP o Google primero." (HTTP 403 con mensaje amigable).
  c) La cookie no reemplaza la autenticación por PIN (el PIN sigue siendo el factor secreto). Solo actúa como "gatekeeper" previo.
  d) El bloqueo de 3 intentos fallidos de PIN (CB-AUT-08) se mantiene independientemente de la cookie. Ambos mecanismos son complementarios.
  e) Si el administrador necesita revocar el acceso por PIN de un vecino en todos los dispositivos, puede hacerlo forzando al vecino a cambiar su PIN o mediante desactivación temporal del PIN en el panel Admin (fuera de alcance v1).
- Código de confirmación de 2FA o MFA está fuera de alcance para v1.
