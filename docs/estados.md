# Estados de una postulación

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Borrador
    Borrador --> EnTramite : envía
    state EnTramite {
        direction LR
        [*] --> Enviada
        Enviada --> EnRevision : Revisor la toma
        EnRevision --> Observada : observa
        Observada --> Corregida : corrige
        EnRevision --> EnListaEspera : sin cupo
        Corregida --> EnListaEspera : sin cupo
    }
    EnRevision --> Aceptada : acepta
    Corregida --> Aceptada : acepta
    EnListaEspera --> Aceptada : cupo liberado
    EnRevision --> Rechazada : rechaza
    Corregida --> Rechazada : rechaza
    EnListaEspera --> Rechazada : pool cierra
    EnTramite --> Desistida : Funcionario desiste
    Aceptada --> Desistida : desiste y libera cupo
    Aceptada --> [*]
    Rechazada --> [*]
    Desistida --> [*]
```

## Reglas
- Toda transición queda registrada en `HistorialEstado` (quién, cuándo, desde, hacia, motivo).
- Solo en `Borrador` se puede editar, todas las veces que se quiera. Al enviar ya no se edita (RN-01).
- `Corregida` no puede volver a `Observada`: es la última oportunidad (RN-04).
- `EnTramite` agrupa `Enviada`, `EnRevision`, `Observada`, `Corregida` y `EnListaEspera`: desde cualquiera de ellos el funcionario puede desistir.
- `Aceptada`, `Rechazada` y `Desistida` terminan el trámite.
- Desde `Aceptada` todavía se puede desistir; en ese caso se libera el cupo para la lista de espera.
- Un borrador que se descarta se elimina sin dejar historial, porque nunca se envió.