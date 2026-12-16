# Dominio: Pool de Actividades

## Glosario
- **Pool:** convocatoria con fechas de inicio y término que agrupa varias actividades.
- **Actividad:** curso o taller dentro de un pool, con horario, cupos y requisitos.
- **Requisito:** condición para postular (antigüedad, estamento o unidad).
- **Postulación:** solicitud de un funcionario a una actividad.
- **Evaluación de requisito:** resultado automático (cumple / no cumple) con su motivo.
- **Historial de estado:** registro de cada cambio: quién, cuándo, de qué estado a cuál y por qué.

## Actores
| Actor | Tipo | Qué hace |
|---|---|---|
| Funcionario | Persona | Postula, edita y consulta su estado |
| Revisor | Persona | Crea pools y revisa postulaciones |
| Administrador | Persona | Gestiona unidades y asigna revisores |
| Sistema RR.HH. | Sistema externo | Entrega antigüedad, estamento y unidad |
| Servicio de correo | Sistema externo | Envía avisos (v2) |
| Tiempo | Proceso programado | Cierra pools y vence plazos (v2) |

## Reglas de negocio
- **RN-01:** el funcionario puede editar su postulación 1 vez, solo antes de que el Revisor la tome.
- **RN-02:** no se puede postular 2 veces a la misma actividad.
- **RN-03:** se puede postular a actividades del mismo horario indicando prioridad. *(v2)*
- **RN-04:** si el Revisor observa, el funcionario recibe un aviso y tiene 1 última corrección.
- **RN-05:** los cupos se asignan por orden de llegada; si se llena, pasa a su siguiente prioridad. *(v2)*
- **RN-06:** lista de espera: si se libera un cupo, el Revisor acepta al siguiente. La confirmación en 24 h queda para v2.

## Alcance
### Versión 1 (MVP)
- Pool con varias actividades, fechas y cupos
- Postulación con evaluación automática de requisitos
- RN-01, RN-02, RN-04 y RN-06 (lista de espera simple)
- Estado visible e historial para auditoría

### Versión 2 (backlog)
- Confirmación en 24 h con expiración automática
- Prioridades con cascada (RN-03, RN-05)
- Envío de correo real