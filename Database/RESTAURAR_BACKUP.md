# Restaurar un respaldo de RestoOS

Guía para soporte e instalación. Sirve para volver a un respaldo después de un problema o para pasar la base a una PC
servidor nueva. El respaldo es un archivo `.bak` completo de la base `RestoOS` (carta, mesas, pedidos, ventas,
inventario, reservas, usuarios y configuración).

> Antes de restaurar, **cierra RestoOS en todas las cajas**. Restaurar reemplaza la base completa: lo que se haya
> registrado después del respaldo se pierde.

## 1. Dónde están los respaldos

| Quién lo creó | Carpeta |
|---|---|
| Botón **Configuración → Respaldo → Crear respaldo ahora** o la tarea diaria | `%LocalAppData%\RestoOS\backups\` del usuario de Windows que corre RestoOS en la PC servidor |
| Lo mismo, pero el servicio de SQL Server Express no tenía permiso en esa carpeta | Carpeta de respaldos de SQL Server, por ejemplo `C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\Backup\` |

- Los archivos se llaman `RestoOS_aaaaMMdd_HHmmss.bak` (fecha y hora del respaldo): el más reciente es el de nombre mayor.
- Cada respaldo (bueno o con error) queda anotado en `%LocalAppData%\RestoOS\backups\backup.log`.
- La tarea diaria se llama `RestoOS_BackupDiario` en el **Programador de tareas** de Windows y ejecuta
  `RestoOS.exe --backup --retain N`. Conserva los últimos N archivos y borra los más viejos.
- Configuración muestra la fecha del último respaldo y una alerta si pasan más de 2 días sin respaldo.
- En un servidor con SQL Server Express conviene una carpeta compartida entre el servicio de SQL Server y el
  usuario de Windows (por ejemplo `C:\ProgramData\RestoOS\backups`, la crea el instalador con
  `RestoOS.exe --install-backup --folder C:\ProgramData\RestoOS\backups`). Si la app entra con un usuario SQL
  (`restoos_app`), ese usuario necesita el rol `db_backupoperator` en la base `RestoOS` para poder respaldar.

Recomendado: copiar de vez en cuando el último `.bak` a un disco externo o a la nube. Un respaldo que solo está en la
misma PC no protege contra un disco dañado o un robo.

## 2. Restaurar con SQL Server Management Studio (SSMS)

1. Cierra RestoOS en todas las PC.
2. Abre SSMS y conéctate al servidor:
   - LocalDB (PC de desarrollo): `(localdb)\MSSQLLocalDB`
   - SQL Server Express (PC servidor del restaurante): `.\SQLEXPRESS` (o `NOMBRE-PC\SQLEXPRESS`)
3. Si el `.bak` está en tu carpeta de usuario, cópialo antes a una carpeta que el servicio de SQL Server pueda leer,
   por ejemplo `C:\RestoOS_Restaurar\`. (El servicio de Express no puede leer `C:\Users\...`.)
4. Clic derecho en **Bases de datos → Restaurar base de datos...**
5. Origen: **Dispositivo** → `...` → **Agregar** → elige el `.bak`.
6. Destino → Base de datos: `RestoOS`.
7. Página **Opciones**:
   - Marca **Sobrescribir la base de datos existente (WITH REPLACE)**.
   - Marca **Cerrar las conexiones existentes con la base de datos de destino**.
8. Página **Archivos**: si la PC es nueva o las carpetas son distintas, marca **Reubicar todos los archivos en la
   carpeta** para que el `.mdf` y el `.ldf` queden en la carpeta de datos de este servidor.
9. **Aceptar** y espera el mensaje "Se restauró correctamente la base de datos RestoOS".

## 3. Restaurar por consola con `sqlcmd` (PC nueva)

Abre una consola (`cmd`) **como administrador**. En los ejemplos el servidor es `.\SQLEXPRESS` y el respaldo está en
`C:\RestoOS_Restaurar\RestoOS_20261204_030000.bak`; cámbialos por los tuyos.

1. Ver los nombres lógicos de los archivos que trae el respaldo (normalmente `RestoOS` y `RestoOS_log`):

   ```bat
   sqlcmd -S .\SQLEXPRESS -E -Q "RESTORE FILELISTONLY FROM DISK = N'C:\RestoOS_Restaurar\RestoOS_20261204_030000.bak'"
   ```

2. Ver la carpeta de datos del servidor (donde quedarán el `.mdf` y el `.ldf`):

   ```bat
   sqlcmd -S .\SQLEXPRESS -E -Q "SELECT SERVERPROPERTY('InstanceDefaultDataPath') AS Datos, SERVERPROPERTY('InstanceDefaultLogPath') AS Log"
   ```

3. Restaurar (una sola línea; cambia las rutas de `MOVE` por las del paso 2):

   ```bat
   sqlcmd -S .\SQLEXPRESS -E -Q "IF DB_ID(N'RestoOS') IS NOT NULL ALTER DATABASE RestoOS SET SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE RestoOS FROM DISK = N'C:\RestoOS_Restaurar\RestoOS_20261204_030000.bak' WITH REPLACE, RECOVERY, MOVE N'RestoOS' TO N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\RestoOS.mdf', MOVE N'RestoOS_log' TO N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\RestoOS_log.ldf'; ALTER DATABASE RestoOS SET MULTI_USER;"
   ```

   - En la misma PC donde se hizo el respaldo se pueden omitir los `MOVE`.
   - Con LocalDB cambia `-S .\SQLEXPRESS` por `-S "(localdb)\MSSQLLocalDB"`.

4. Si en ese servidor las cajas entran con un usuario de SQL Server (no con el de Windows), vuelve a asociar el usuario
   de la base con el login del servidor:

   ```bat
   sqlcmd -S .\SQLEXPRESS -E -d RestoOS -Q "ALTER USER restoos_app WITH LOGIN = restoos_app"
   ```

   (Solo hace falta si existe ese usuario; el nombre puede variar según cómo se instaló.)

## 4. Comprobar después de restaurar

1. Abre `RestoOS.exe` en la PC servidor.
   - Si el respaldo es de una versión anterior de RestoOS, la app aplica sola las migraciones pendientes de
     `Database/Migrations` al arrancar (quedan en la tabla `dbo.SchemaVersion`).
   - Si el respaldo es de una versión **más nueva** que la app instalada, RestoOS avisa y no arranca: instala la
     versión de RestoOS con la que se hizo el respaldo (o una posterior).
2. Entra con un PIN de administrador y revisa: **Menú digital** (platos), **Reportes** (ventas del último día del
   respaldo), **Usuarios** y **Configuración → Datos guardados** (conteo de platos, mesas, ventas...).
3. Abre RestoOS en una caja cliente y confirma que ve los mismos datos.
4. En **Configuración → Respaldo** pulsa **Crear respaldo ahora** para empezar una cadena nueva de respaldos y revisa
   que el respaldo diario siga activo (si la PC es nueva, actívalo y pulsa **Guardar programación**).
