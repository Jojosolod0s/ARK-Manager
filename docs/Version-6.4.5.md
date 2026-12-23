## ARK Manager 6.4.5 · Cambios desde la 6.4.4

La 6.4.5 añade dos funciones independientes para Discord. Ambas están desactivadas por defecto. Puedes compartir la actividad del administrador en tu perfil y elegir cuánto tiempo conservar los avisos individuales de cada servidor.

### Presencia en Discord

Abre **Engranaje → Discord Rich Presence**, activa la presencia y pulsa **Guardar presencia**. Necesitas Discord de escritorio abierto en el mismo equipo y permitir que se comparta tu actividad. No necesitas configurar un bot ni introducir credenciales en ARK Manager.

- Logotipo de ARK Manager y estado de conexión en los ajustes.
- Al configurar servidores se muestra el número de instalaciones registradas. Con un mapa activo se puede mostrar su nombre y estado. Con varios activos se muestran los totales y, si todos pertenecen al clúster, su nombre.
- Opciones para mostrar el número de jugadores cuando está disponible, el tiempo desde que se abrió el administrador y el progreso de las descargas de SteamCMD.
- Botón **Ver en GitHub** con enlace al repositorio. Discord lo muestra a otros usuarios. Para comprobarlo, abre tu perfil desde otra cuenta.
- Puedes mantener la presencia al enviar el panel a la bandeja y ocultarla al detectar el juego ARK ASA en el mismo equipo. Ambas opciones vienen marcadas.
- La actividad omite direcciones de conexión, contraseñas y nombres de jugadores. Si compartes el nombre del clúster, elige uno que quieras mostrar en tu perfil.

### Borrado automático de avisos del webhook

En cada servidor, configura el webhook y selecciona los eventos en **Operaciones → Integraciones**. Abre **Borrado automático**, activa el interruptor y pulsa **Guardar tiempos**. Para recibir avisos, usa el modo individual o el resumen global con avisos individuales.

| Aviso | Plazo inicial al activar el borrado |
|---|---|
| Apagado | 2 minutos |
| Iniciando | 1 minuto |
| Listo para jugar | 5 minutos |
| Reiniciando | 2 minutos |
| Caída detectada | Nunca |
| Jugador conectado | 30 segundos |
| Jugador desconectado | 30 segundos |
| Mantenimiento | 5 minutos |
| Copia completada | 1 minuto |
| Mods por revisar | 10 minutos |

- Elige **Nunca**, 15 o 30 segundos, 1, 2, 5, 10 o 30 minutos, 1 hora o un tiempo personalizado entre 1 y 604800 segundos. **Aplicar a todos** permite fijar un plazo común y después ajustar las excepciones.
- Solo se programan avisos individuales nuevos. Se conservan los mensajes de estado, el resumen global, las pruebas y los mensajes de otros usuarios.
- El borrado es irreversible. Cambiar o desactivar los tiempos no cancela los avisos ya programados.
- El panel procesa los vencimientos en segundo plano, incluso en la bandeja. Si se cierra, al volver a abrirlo intenta procesar los avisos vencidos con la misma cuenta de Windows, el mismo servidor y el mismo webhook. Los límites de Discord y la conexión pueden retrasar el borrado.

### Instalación y comprobaciones

Puedes actualizar directamente desde la 6.4.4. Guarda los mundos, detén ASA y SteamCMD y cierra el administrador desde la bandeja. Ejecuta **ARKManager_Setup_6.4.5.exe** para Windows x64, sin firma digital.

**ARKManager_6.4.5_Respaldo.zip** incluye ejecutable portátil, código fuente, pruebas, archivos de compilación, licencias y huellas SHA-256. La edición pública conserva los fondos de colores y la licencia GPL-3.0.

Se superaron 540 comprobaciones de lógica. Las pruebas automáticas no envían ni borran mensajes reales en Discord.