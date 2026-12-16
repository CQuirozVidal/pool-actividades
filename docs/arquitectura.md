# Arquitectura

Clean Architecture: las dependencias apuntan hacia adentro, hacia el Domain.

## Capas
| Capa | Responsabilidad | Ejemplos |
|---|---|---|
| Domain | Reglas del negocio, C# puro | `Postulacion`, `EvaluadorAntiguedad` |
| Application | Casos de uso e interfaces | `Postular`, `IRrhhService`, `INotificacionService` |
| Infrastructure | Hablar con el mundo externo | `DbContext`, `RrhhServiceHttp`, `CorreoNotificacionService` |
| Api | Recibir peticiones HTTP | `POST /postulaciones` |
| Web | Pantallas para el usuario | `MisPostulaciones.razor` |
| Tests | Verificar las reglas | Tests xUnit |

## ¿En qué capa va? (preguntar en orden)
1. ¿Es una regla que existiría sin computador? → Domain
2. ¿Coordina pasos o declara lo que necesita (interfaz)? → Application
3. ¿Sale a hablar con algo externo (BD, API, correo)? → Infrastructure
4. ¿Recibe peticiones HTTP? → Api
5. ¿Es una pantalla? → Web

## Por qué esta arquitectura
Las reglas de negocio son el corazón del sistema. Separarlas permite
testearlas sin base de datos ni RR.HH., y cambiar la tecnología externa
sin tocar las reglas.

## ¿"API" nuestra o de otro?
| | Nuestra Api | API de otro sistema (RR.HH., correo) |
|---|---|---|
| Qué hace | Recibe peticiones de nuestra Web | Entrega datos o servicios |
| Dirección | Algo entra a nuestro sistema | Nuestro sistema sale a buscarla |
| Capa | Api | Infrastructure |

## Viaje de una petición
1. Web: muestra la pantalla y pide datos a la Api por HTTP.
2. Api: recibe la petición y llama al caso de uso. No conoce SQL.
3. Application: coordina y pide los datos a una interfaz (`IPostulacionRepository`).
4. Infrastructure: implementa la interfaz y consulta SQL Server.
5. SQL Server: responde.

## Si cambia la tecnología externa
- Cambio de base de datos: Infrastructure (+ 1 línea de configuración en Api).
- Cambio de URL de RR.HH.: `appsettings.json` (la clase que la usa está en Infrastructure).
- Domain y Application no cambian.