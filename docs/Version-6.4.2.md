## ARK Manager 6.4.2 · Cambios desde la 6.3.2

Ahora puedes identificar los mapas vinculados desde Servidores, iniciar o detener el grupo y compartir en Discord el comando de conexión de cada mapa listo para jugar.

### 6.4.0 · Gestión del clúster
- **Nombre editable.** El clúster existente aparece como «Clúster principal». Cambiar el nombre conserva el identificador y la carpeta de transferencias. Se admite un clúster y servidores independientes.
- **Tarjetas y lista.** Una insignia en las tarjetas y una columna en la lista indican la pertenencia. El selector superior distingue los mapas vinculados. Haz clic en la insignia para configurar el clúster.
- **Información al pasar el cursor.** Consulta el nombre, los mapas, su estado, el número de procesos activos y los permisos para transferir personajes, dinosaurios y objetos.
- **Estado del grupo.** Gris indica detenido, el color de acento indica actividad parcial y verde indica que todos los procesos están activos. Naranja advierte de perfiles o ejecutables de ASA ausentes. Espera a «Listo para jugar» antes de viajar.
- **Filtros y agrupación.** Elige Todos, En clúster o Independientes. En Todos, activa Agrupar para separar las tarjetas y mantener los favoritos al principio de cada grupo.
- **Acciones rápidas.** Iniciar clúster actúa sobre los mapas vinculados detenidos, con la confirmación, el intervalo y los avisos de memoria de las acciones grupales. Detener clúster actúa sobre los vinculados en ejecución. Detener todos sigue incluyendo los servidores ocultos por filtros.

### 6.4.1 · Playit.gg en el resumen global
- Cada mapa puede compartir su propia dirección pública y puerto, incluso cuando dos túneles usan la misma IP. La conexión se oculta al iniciar, detener o descargar y se muestra cuando el mapa está listo.
- En **Operaciones → Integraciones** de cada mapa, guarda el webhook, verifica el túnel con su puerto y activa **Mostrar conexión pública de Playit al estar listo**. Se descartan formatos inválidos y direcciones locales comunes.
- En **Vista general → Discord**, elige Solo resumen global o Resumen global y avisos individuales. Selecciona el servidor que aporta el webhook, activa **Mostrar Playit** y guarda el modo. Es opcional y viene desactivado. El canal elegido recibe la información autorizada de todo el catálogo, incluidos los servidores independientes.

### 6.4.2 · Nuevo formato de Discord
- Cada conexión tiene un bloque de código independiente con el comando `open dirección:puerto`. La disponibilidad del botón de copia depende del cliente de Discord.
- El encabezado muestra el nombre del clúster cuando corresponde, el total de servidores activos y los jugadores frente a las plazas del catálogo. Un guion indica datos desconocidos.
- Cada mapa muestra su nombre, servidor, estado, ocupación y nombres de jugadores cuando se permiten tanto en el mapa como en el resumen. Si hay mapas independientes, se distingue cada grupo.
- Se añadieron separadores, iconos, color lateral según el estado general y hora de actualización. El panel actualiza el mismo mensaje cada 30 segundos mientras permanece abierto. Los avisos individuales siguen el modo elegido.
- Los mapas listos aparecen primero. Si falta espacio se omiten primero los nombres de jugadores y después se indica cuántos mapas adicionales quedan. Los comandos se mantienen completos.

### Instalación y respaldo
Puedes actualizar directamente desde la 6.3.2. Guarda los mundos, detén ASA y SteamCMD, cierra el panel desde la bandeja y ejecuta **ARKManager_Setup_6.4.2.exe** con tu cuenta habitual. Instalador para Windows x64 sin firma digital.

**ARKManager_6.4.2_Respaldo.zip** incluye el ejecutable portátil, código fuente, pruebas, archivos de compilación y huellas SHA-256. La edición pública conserva los fondos de colores para los mapas y la licencia GPL-3.0.

Se superaron 507 comprobaciones de lógica. La apariencia en Windows, las acciones sobre servidores reales y la entrega a Discord requieren pruebas interactivas.