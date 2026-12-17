# Modelo de datos

```mermaid
erDiagram
    UNIDAD ||--o{ FUNCIONARIO : "tiene"
    POOL ||--o{ ACTIVIDAD : "agrupa"
    ACTIVIDAD ||--o{ ACTIVIDAD_REQUISITO : "pide"
    REQUISITO ||--o{ ACTIVIDAD_REQUISITO : "se usa en"
    FUNCIONARIO ||--o{ POSTULACION : "realiza"
    ACTIVIDAD ||--o{ POSTULACION : "recibe"
    POSTULACION ||--o{ EVALUACION_REQUISITO : "se evalua en"
    REQUISITO ||--o{ EVALUACION_REQUISITO : "es evaluado en"
    POSTULACION ||--o{ HISTORIAL_ESTADO : "registra"
    FUNCIONARIO |o--o{ HISTORIAL_ESTADO : "realiza cambios"
        UNIDAD {
        int Id PK
        string Nombre
        bool Activa
    }
    FUNCIONARIO {
        int Id PK
        string Nombre
        date FechaIngreso
        date FechaNacimiento
        int UnidadId FK
        string Estamento
        string Correo
        bool Activo
    }
    POOL {
        int Id PK
        string Nombre
        date FechaApertura
        date FechaCierre
    }
    ACTIVIDAD {
        int Id PK
        int PoolId FK
        string Nombre
        int Cupos
        date FechaInicio
        date FechaTermino
    }
    REQUISITO {
        int Id PK
        string Descripcion
        string Tipo
        string Operador
        int Valor
    }
        ACTIVIDAD_REQUISITO {
        int ActividadId PK, FK
        int RequisitoId PK, FK
    }
    POSTULACION {
        int Id PK
        int FuncionarioId FK
        int ActividadId FK
        string Estado
        datetime FechaCreacion
        datetime FechaEnvio "vacío mientras es borrador"
    }
    EVALUACION_REQUISITO {
        int Id PK
        int PostulacionId FK
        int RequisitoId FK
        int ValorObservado
        bool Cumple
        string Motivo
        datetime FechaEvaluacion
    }
    HISTORIAL_ESTADO {
        int Id PK
        int PostulacionId FK
        string EstadoAnterior "vacío al crear"
        string EstadoNuevo
        int FuncionarioId FK "vacío si lo hizo el sistema"
        string Comentario "opcional"
        bool ContradiceEvaluacion
        datetime Fecha
    }
```

## Notas de diseño
- `Postulacion` es única por (`FuncionarioId`, `ActividadId`): un funcionario no postula dos veces a la misma actividad (RN-02).
- `Estado`, `Estamento`, `Tipo` y `Operador` son listas fijas (enum en C#).
- La antigüedad no se guarda: se calcula desde `FechaIngreso`.
- Las fechas de `Postulacion`, `EvaluacionRequisito` e `HistorialEstado` las pone el sistema.
- `HistorialEstado` solo se agrega, nunca se modifica ni se borra.