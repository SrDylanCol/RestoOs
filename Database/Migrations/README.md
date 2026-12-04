# Migraciones de la base RestoOS

`../RestoOS_SQLServer.sql` es la **versión 0** del esquema y no se modifica. Cada cambio de esquema o de datos
posterior es un archivo nuevo en esta carpeta.

## Cómo agregar una migración

1. Crea `NNNN_descripcion.sql` con el número siguiente al último (por ejemplo `0002_usuario_cambiar_pin.sql`).
   Solo letras sin tildes, números y `_` en la descripción.
2. Escribe el SQL. Puedes separar lotes con `GO`, como en SSMS. No uses `USE`: la app ya está conectada a `RestoOS`.
3. Compila y arranca la app: aplica las migraciones pendientes y las registra en `dbo.SchemaVersion`.

## Reglas

- **Una migración aplicada no se edita.** Si algo salió mal, se corrige con una migración nueva.
- **Cada migración corre en una transacción.** No uses sentencias que SQL Server no permite dentro de una
  transacción (`ALTER DATABASE`, `CREATE FULLTEXT INDEX`, `BACKUP`...).
- **Coordina el número con el responsable del esquema** antes de crear el archivo, para que dos ramas no usen el
  mismo. Si pasa, la app no arranca y avisa qué archivos chocan.
- Si la base tiene una migración que la app no conoce, la app no arranca en esa PC y pide actualizar RestoOS.
