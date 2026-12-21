## ARK Manager 6.4.4 · Cambios desde la 6.4.2

Esta versión reúne el control individual de BattlEye de la 6.4.3 y el editor de parámetros de lanzamiento de la 6.4.4.

### 6.4.3 · BattlEye por servidor

- **Servidor → Activar BattlEye** permite elegir la protección antitrampas de cada mapa de forma independiente. Las instalaciones nuevas y los perfiles anteriores sin preferencia guardada mantienen la protección activada.
- Para cambiarla, detén el servidor, cambia el interruptor y pulsa **Guardar ajustes**. Al desactivarlo se añade `-NoBattlEye` al próximo inicio de ese mapa. Al reactivarlo se retira el parámetro.
- La preferencia se aplica al iniciar manualmente, reiniciar, ejecutar tareas automáticas, arrancar en grupo e iniciar el mapa de destino del clúster. Se conservan los mods, la plataforma y la lista exclusiva.
- **Diagnóstico** muestra qué opción está guardada para el próximo inicio. El panel también detecta cambios pendientes en el interruptor.

### 6.4.4 · Parámetros de lanzamiento

- **Servidor → Parámetros de lanzamiento** abre el editor del servidor seleccionado dentro de la ventana del panel.
- **Vista previa** muestra el ejecutable y los argumentos previstos para el próximo arranque desde el panel. Se actualiza al escribir e incluye mapa, nombre, plazas, puerto, plataforma, mods, consola, BattlEye y opciones del clúster según la configuración. El arranque de destino desde Clúster usa la consola integrada.
- **Copiar comando** copia la línea completa, incluidas las rutas locales. Revísala antes de compartirla.
- Añade opciones con el formato `-Opcion` o `-Clave=valor`, separadas por espacios o saltos de línea. El límite es de 2048 caracteres. Los valores no admiten espacios ni comillas.
- El editor detecta formatos incorrectos, duplicados sin distinguir mayúsculas y parámetros reservados. Para cambiar el puerto, los mods, el modo PvE, BattlEye o el clúster, usa sus controles habituales. La validación de formato no garantiza que ASA admita cada opción.
- **Guardar parámetros** guarda solo las opciones adicionales del servidor elegido. Detén ese mapa y espera a que termine SteamCMD. Guarda por separado los demás cambios de Servidor. Las opciones se aplican en los siguientes arranques, incluidos los automáticos y de clúster.
- **Restablecer** vacía las opciones adicionales. Pulsa Guardar parámetros para confirmar. Si cierras el editor con cambios pendientes, se pide confirmación antes de descartarlos.
- Cada instalación utiliza su propio archivo `Launch644.txt` en Panel41. Se almacena en texto plano. Evita introducir credenciales. Si no agregas opciones, se mantiene el comando generado por el panel.

### Actualización y respaldo

Puedes actualizar directamente desde la 6.4.2 o la 6.4.3. Guarda los mundos, detén los servidores y SteamCMD, y cierra el panel desde la bandeja antes de ejecutar **ARKManager_Setup_6.4.4.exe**. El instalador para Windows x64 está sin firmar.

**ARKManager_6.4.4_Respaldo.zip** incluye la aplicación portátil, el código fuente, los archivos de compilación, las pruebas y las huellas SHA-256. La edición pública conserva los fondos de colores de los mapas y la licencia GPL-3.0.

Se superaron 524 comprobaciones de lógica. La interfaz WPF y el arranque real con ASA requieren pruebas interactivas.