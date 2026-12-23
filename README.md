# ARK Manager ASA

Panel de escritorio en español para administrar servidores dedicados de ARK Survival Ascended en Windows. Permite gestionar instalaciones independientes, jugar en red local y compartir la conexión mediante Playit.gg.

[Descargar la última versión](https://github.com/Jojosolod0s/ARK-Manager/releases/latest) · [Informar de un problema](https://github.com/Jojosolod0s/ARK-Manager/issues) · [Contribuir](CONTRIBUTING.md)

[Novedades de la versión 6.4.5](docs/Version-6.4.5.md)

Activa **Discord Rich Presence** desde el engranaje. En **Operaciones → Integraciones → Borrado automático** puedes elegir cuánto tiempo conservar cada aviso individual por servidor. Ambas opciones vienen desactivadas. [Historial de la 6.4.4](docs/Version-6.4.4.md).

En **Servidor** puedes cambiar BattlEye por mapa y abrir **Parámetros de lanzamiento** para revisar el comando, copiarlo y guardar opciones adicionales. [Historial de la 6.4.2](docs/Version-6.4.2.md).

En **Servidores** puedes identificar los mapas del clúster y gestionarlos en grupo. En **Vista general → Discord** puedes habilitar los comandos de Playit para cada mapa listo y autorizado. [Historial de la 6.3.2](docs/Version-6.3.2.md).

En **Mods → CurseForge** puedes buscar sin clave API con WebView2 Runtime. Copia el Project ID desde la ficha para añadir el mod. [Historial de la 6.2](docs/Version-6.2.md).

## Funciones

- Selector de servidor, vista general y gestión simultánea de mapas.
- Clúster bajo demanda, puertos individuales y acciones en grupo.

- Instalación y actualización de ASA con SteamCMD.
- Consola integrada, RCON, jugadores y seguimiento del rendimiento del servidor.
- Editor de INI, mods, multiplicadores y calculadora de crianza e impronta.
- Copias programadas, verificación de archivos y restauración de partidas.
- Integración opcional con Discord, Playit.gg y CurseForge.
- Temas, icono de bandeja y actualizaciones mediante GitHub Releases.

## Uso

Descarga el instalador desde Releases. Para actualizar, guarda el mundo, detén ASA y SteamCMD y cierra el administrador desde la bandeja. Si vienes de la edición portátil, conserva la carpeta anterior hasta verificar la importación de Panel41 y Copias. Antes de restaurar o eliminar un servidor, guarda otra copia del mundo.

## Compilar en Windows x64

Instala el SDK de .NET 8 y abre PowerShell en la raíz del repositorio. La primera compilación necesita acceso a NuGet.

```powershell
dotnet publish .\Codigo\ARKManager.csproj -c Release -r win-x64 --self-contained true -o .\Publicacion
```

Ejecuta `Publicacion\ARKManager.exe` para utilizar la aplicación portátil. También puedes compilar con `Compilar.cmd`.

### Pruebas de lógica

```powershell
dotnet run --project .\Codigo\Check.csproj -c Release
```

Se recomienda probar los cambios de instalación y restauración en un servidor de prueba. Nunca subas credenciales ni partidas al repositorio.

### Instalador

Con .NET Framework 4.8 x64 y su compilador disponibles, ejecuta lo siguiente después de publicar la aplicación.

```powershell
Copy-Item .\Publicacion\ARKManager.exe .\ARKManager.exe
.\Reconstruir_instalador.cmd
```

Se genera `ARKManager_Setup_6.4.5.exe`. El código del asistente y del desinstalador está en `Instalador/Setup.cs`. No se incluye firma digital.

## Edición pública 6.4.5

Esta edición reemplaza las capturas promocionales de los mapas por fondos de colores. El repositorio de actualizaciones está fijado en `Jojosolod0s/ARK-Manager`. Si mantienes una variante independiente, revisa `Codigo/Wpf/Auto601.cs` y el mecanismo de actualización antes de distribuirla.

## Licencia

Copyright (C) 2026 Jojosolod0s y colaboradores.

El código de este proyecto se distribuye bajo la [GNU General Public License, versión 3 únicamente](LICENSE) (SPDX `GPL-3.0-only`), sin garantía. Consulta [los avisos de terceros](THIRD_PARTY.md).

Proyecto independiente de la comunidad, sin afiliación oficial con los desarrolladores de ARK.

[Notas de la versión 6.0](docs/Version-6.0.md)
