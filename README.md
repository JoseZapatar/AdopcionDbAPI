# AdopcionDbAPI

## Crear la base de datos desde cero

En una base de datos vacia, ejecuta desde la raiz del repositorio:

```powershell
dotnet ef database update --project .\AdopcionDbAPI\AdopcionDbAPI.csproj --startup-project .\AdopcionDbAPI\AdopcionDbAPI.csproj
```

La migracion inicial crea las tablas, indices, relaciones y los objetos SQL de la aplicacion (vistas, funciones, procedimientos y triggers). La migracion siguiente agrega los datos iniciales de catalogos y roles. EF Core registra cada migracion en `__EFMigrationsHistory`.

No ejecutes la migracion inicial sobre una base existente que ya tenga estas tablas: primero hay que verificar que su esquema coincide y registrar el baseline en `__EFMigrationsHistory`. Las bases de datos del servidor, usuarios y objetos internos como `sysdiagrams` no forman parte del esquema de la aplicacion.

## Migracion de imagenes existentes a WebP

Las nuevas imagenes se convierten a WebP antes de guardarse; las columnas binarias existentes no cambian de tipo. Para convertir tambien las imagenes que ya estan en la base de datos, haz primero un respaldo y ejecuta desde la raiz del repositorio:

```powershell
dotnet run --project .\AdopcionDbAPI\AdopcionDbAPI.csproj -- --migrate-images-to-webp=true
```

El comando aplica primero el esquema y los catalogos iniciales si faltan, convierte por lotes las imagenes de mascotas y las cedulas adjuntas a solicitudes de publicador y finalmente registra `20261209011437_TrackImageWebpConversion` en `__EFMigrationsHistory`. Es idempotente: solo procesa registros cuyo tipo MIME aun no sea `image/webp`. La conversion de bytes se realiza en el comando porque EF Core no puede convertir esos formatos por SQL.

Los registros que no contengan una imagen valida se conservan sin cambios y se reportan al final; el resto de la migracion continua.
