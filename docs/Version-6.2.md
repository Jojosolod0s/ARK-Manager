## ARK Manager 6.2 · Gestión simultánea de servidores

Compilación para Windows x64 basada en 6.1.5. Antes de actualizar guarda los mundos, detén los mapas, espera a que termine SteamCMD y sal del administrador, incluida la bandeja. Ejecuta ARKManager_Setup_6.2.exe con la cuenta habitual. Conserva una copia externa de tus partidas.

1. Selector superior en la ventana principal. Cambia de mapa desde una sección, incluso Consola, Operaciones o Editor INI. Guarda antes los cambios en formularios secundarios. Los diálogos de confirmación bloquean el selector.
2. Supervisión de los mapas activos en segundo plano mientras el administrador siga abierto. Mantiene sus consultas, estadísticas y tareas configuradas. Comprueba las programaciones de cada mapa antes de dejarlos activos.
3. Vista general reúne los estados independientes, jugadores confirmados, CPU y RAM de ASA. Abre el resumen o la consola de un mapa desde su fila.
4. Consola global con filtro por mapa y texto, canales ASA, SteamCMD y Playit.gg, seguimiento y contador de actualizaciones pendientes. Las flechas recorren comandos de la vista. Para enviar RCON elige un único mapa. Consulta la respuesta en su consola.
5. Marca servidores para iniciar, guardar, reiniciar, detener, copiar, anunciar o programar mantenimiento. Revisa Resultados después de la operación. Los inicios se escalonan 30 segundos por defecto. El apagado de grupo comprueba cada mapa por separado.
6. Recursos muestra RAM libre y picos observados desde esta versión. La reserva inicial de 20 GiB es un aviso configurable. No garantiza que haya memoria suficiente al iniciar varios mapas.
7. Jugadores permite buscar por mapa, nombre o EOS, consultar historial y duración, enviar mensajes, expulsar y gestionar permisos de los mapas marcados.
8. Discord conserva el modo individual por defecto. Se puede elegir un resumen global con o sin avisos individuales. El resumen se actualiza aproximadamente cada 30 segundos con el webhook de un mapa. Los nombres requieren autorización global y del mapa.
9. Sincronizar compara los nombres de los ajustes afectados antes de aplicar los grupos elegidos a destinos detenidos. Usa valores guardados. Las claves ausentes en origen pueden quitar ajustes del destino. Revisa especialmente permisos y mods. Guarda los archivos afectados en HistorialINI/Multi62 de cada destino y excluye mundos, puertos, rutas y contraseñas. Cada destino se procesa por separado.
10. Ctrl+Tab y Ctrl+Mayús+Tab recorren los mapas. El selector incluye miniaturas, colores y favoritos. Los perfiles tienen accesos desde la bandeja.

Prueba sugerida con The Island y Scorched Earth

- Abre Consola → ASA y cambia de mapa con Ctrl+Tab. Comprueba nombre, UDP, RCON y registro antes de enviar comandos. Repite en Operaciones y Editor INI.
- Inicia ambos desde Vista general. Comprueba los jugadores, el estado de cada mapa, los dos túneles Playit y los avisos mientras el panel está en la bandeja.
- Con los mapas vacíos, guarda y detén ambos. Prueba primero la comparación de ajustes sin confirmar la escritura.
- Las comprobaciones automáticas se ejecutaron en Linux. Queda pendiente validar la interfaz WPF y las integraciones en Windows con servidores reales.

