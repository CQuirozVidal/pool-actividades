# Estados de una postulación

```mermaid
stateDiagram-v2
    [*] --> Borrador : Funcionario crea el borrador
    Borrador --> Enviada : Funcionario envía
    Enviada --> EnRevision : Revisor la toma
    EnRevision --> Observada : Revisor observa
    EnRevision --> Aceptada : Revisor acepta
    EnRevision --> Rechazada : Revisor rechaza
    EnRevision --> EnListaEspera : Sin cupo
    Observada --> Corregida : Funcionario corrige
    Corregida --> Aceptada : Revisor acepta
    Corregida --> Rechazada : Revisor rechaza
    Corregida --> EnListaEspera : Sin cupo
    EnListaEspera --> Aceptada : Se libera un cupo
    EnListaEspera --> Rechazada : Pool cierra sin cupo
    Aceptada --> [*]
    Rechazada --> [*]
```

## Reglas
- Toda transición queda registrada en `HistorialEstado` (quién, cuándo, desde, hacia, motivo).
- Solo en `Borrador` se puede editar, todas las veces que se quiera. Al enviar ya no se edita (RN-01).
- `Corregida` no puede volver a `Observada`: es la última oportunidad (RN-04).
- `Aceptada` y `Rechazada` son estados finales.