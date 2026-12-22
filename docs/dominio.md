# Dominio: Pool de Actividades

## Glosario
- **Pool:** convocatoria con fecha de apertura y cierre que agrupa varias actividades.
- **Actividad:** curso o taller dentro de un pool, con cupos (10 a 15), fecha de inicio, fecha de término y requisitos.
- **Requisito:** condición para postular. Tiene tipo (Antigüedad o Unidad), operador y valor. Es inmutable una vez usado.
- **Postulación:** solicitud de un funcionario a una actividad. Pasa por los estados de [estados.md](estados.md).
- **Borrador:** postulación guardada que aún no se envía. Se puede editar todas las veces que se quiera.
- **Evaluación de requisito:** resultado automático (cumple o no cumple) con su motivo, calculado por el sistema al enviar.
- **Historial de estado:** registro de cada cambio: quién, cuándo, de qué estado a cuál y por qué.
- **Desistir:** el funcionario retira voluntariamente su postulación.

## Actores
| Actor | Tipo | Qué hace |
|---|---|---|
| Funcionario | Persona | Guarda borradores, envía, corrige, desiste y consulta su estado |
| Revisor | Persona | Crea pools y revisa postulaciones |
| Administrador | Persona | Gestiona unidades y asigna revisores |
| Sistema RR.HH. | Sistema externo | Entrega antigüedad, estamento y unidad |
| Servicio de correo | Sistema externo | Envía avisos (simulado en v1) |
| Tiempo | Proceso programado | Cierra pools y vence plazos (v2) |

## Reglas de negocio
- **RN-01 (Guardar y Enviar):** la postulación nace como Borrador y se puede guardar y editar sin límite. Al Enviar deja de ser editable. Un borrador descartado se elimina sin dejar historial.
- **RN-02:** no se puede postular 2 veces a la misma actividad. Se protege en tres niveles: la pantalla (actividad en gris), el dominio y una restricción única en la base de datos (funcionario y actividad).
- **RN-03:** se puede postular a actividades del mismo horario indicando prioridad. *(v2)* En v1, los choques con el horario laboral se resuelven con un requisito "No pertenecer a la unidad X".
- **RN-04:** si el Revisor observa, el funcionario recibe un aviso (correo simulado en v1) y tiene 1 última corrección. Una postulación Corregida no vuelve a ser Observada.
- **RN-05:** los cupos se asignan por orden de llegada (fecha de envío); si se llena, pasa a su siguiente prioridad. *(v2)*
- **RN-06:** lista de espera: si se libera un cupo, el Revisor acepta al siguiente. La confirmación en 24 h queda para v2.
- **RN-07:** la antigüedad se mide en la fecha de envío. Si el funcionario corrige tras una observación, se mide de nuevo al reenviar.
- **RN-08 (decisión híbrida):** el sistema evalúa los requisitos y deja un resultado automático. El Revisor decide, pero si contradice al sistema debe dejar un comentario obligatorio y la decisión queda marcada para revisión de caso.
- **RN-09 (desistir):** el funcionario puede desistir desde cualquier estado en trámite y también desde Aceptada, caso en el que se libera el cupo. Desistida es un estado final.
- **RN-10:** las fechas de envío, evaluación e historial las pone el sistema, nunca el usuario.

## Alcance
### Versión 1 (MVP)
- Pool con varias actividades, fechas y cupos
- Guardar borrador y enviar (RN-01)
- Evaluación automática de requisitos (antigüedad y unidad)
- RN-02, RN-04, RN-06 (lista de espera simple), RN-07, RN-08 y RN-09
- Estado visible e historial para auditoría

### Versión 2 (backlog)
- Confirmación en 24 h con expiración automática
- Prioridades con cascada (RN-03, RN-05)
- Horario laboral por unidad
- Envío de correo real
- Roles con JWT