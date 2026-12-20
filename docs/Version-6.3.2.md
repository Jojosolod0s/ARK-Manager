## ARK Manager 6.3.2 · Cambios desde la 6.2

Esta actualización reúne siete versiones. Incorpora el buscador de CurseForge dentro del panel, comparte los nombres de mods entre mapas y mejora la navegación y el ajuste de las ventanas.

**Para actualizar** guarda los mundos, detén los servidores y SteamCMD, y cierra ARK Manager desde la bandeja. Ejecuta **ARKManager_Setup_6.3.2.exe** con tu cuenta habitual de Windows x64. Puedes instalarlo sobre la 6.2 sin pasar por cada versión intermedia. El instalador está sin firmar. **ARKManager_6.3.2_Respaldo.zip** incluye el ejecutable portátil, el código fuente, las pruebas, las huellas SHA-256 y los archivos de compilación. La edición pública conserva los fondos de colores para los mapas.

### 6.3.2 · Restaurar la ventana

- El panel mide el espacio disponible tras maximizar, restaurar, cambiar de sección o contraer el menú lateral.
- Las barras exteriores desaparecen cuando el contenido cabe. Para corregir desbordamientos pequeños la escala puede reducirse hasta un 5 %. Se conserva el desplazamiento interno de listas y consolas y el de páginas que necesitan más espacio.

### 6.3.1 · Tamaño del navegador y varios monitores

- CurseForge aprovecha la ventana disponible y mantiene visibles los controles de búsqueda y de incorporación de mods.
- El zoom automático se adapta al ancho. Los botones **−** y **+** permiten ajustarlo entre el 50 % y el 150 %. **Ajustar** recupera el modo automático.
- La maximización calcula el área de trabajo del monitor activo. El fondo se vuelve opaco al maximizar para reducir las franjas claras junto a la barra de tareas. Al restaurar se recupera el efecto elegido.

### 6.3 · Buscador de CurseForge sin clave API

- **Mods → CurseForge** abre la web oficial de ARK Survival Ascended dentro de la ventana. Permite buscar por nombre, navegar entre fichas, ver imágenes, descripciones y versiones, recargar o abrir en el navegador externo.
- Copia el **Project ID** de la ficha y pégalo en el panel. **Usar título** rellena el nombre editable. Comprueba que el ID corresponda al proyecto, pulsa **Añadir al borrador** y luego **Guardar ajustes** en Mods. ASA gestiona la descarga al iniciarse. El ID se introduce manualmente.
- **Catálogo y colecciones** conserva la búsqueda local y la API opcional. El catálogo local incluye nombres guardados. Si no hay clave ni coincidencias, una búsqueda por nombre abre la web integrada.
- Los nombres conocidos se comparten mediante una caché local entre servidores. Se mantienen los alias propios de cada mapa y la detección desde archivos de mods instalados.
- La vista integrada requiere Internet y [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/). Si no se inicia, usa **Abrir en navegador** y pega el ID en el panel. Se restringen la navegación integrada al catálogo de ASA y las descargas directas.

### 6.2.4 · Sincronización de nombres y alias

- En **Vista general → Sincronizar → Mods, nombres y orden** se copian los nombres y alias por ID, incluso para mods pausados o cuando ambos servidores ya tienen los mismos ID y el mismo orden.
- Los nombres conocidos del origen reemplazan los del destino. Si el origen carece de nombre, se conserva el del destino. No hace falta clave API.
- Guarda los cambios del origen y detén los destinos antes de comparar. La vista previa señala los cambios de nombres y alias. Se guardan los archivos afectados en HistorialINI/Multi62 de cada destino.

### 6.2.3 · Alineación de los menús

- **Crear servidor**, **Panel** y **Servidor** se alinean con el borde izquierdo del botón. Windows puede desplazar el menú si alcanza el borde de la pantalla.
- Los siete botones de gestión usan el mismo espaciado.

### 6.2.2 · Selector superior y desplegables

- El selector global responde al clic en toda su superficie. Se mantiene el arrastre de la ventana desde el resto de la barra y el cambio de servidor con **Ctrl + Tab**.
- Los menús se anclan al botón con una separación fija, independientemente del punto de clic. La 6.2.3 ajustó la alineación final a la izquierda.

### 6.2.1 · Gestión de servidores

- **Crear servidor** agrupa Nuevo con SteamCMD, Vincular existente y Duplicar instalación. **Tarjetas** y **Lista** quedan juntas, con acceso directo a **Vista general** y **Clúster**.
- **Panel** reúne el asistente, inicio y versiones, datos y actualización. **Servidor** reúne las acciones del mapa seleccionado. **Detener todos** se distingue por su color.
- **Vista general** y **Clúster** tienen una **×** en la esquina superior derecha y se adaptan al espacio disponible. Clúster pide confirmación al descartar cambios y espera si hay un apagado en curso.

### Base 6.2

Se conservan la gestión simultánea de mapas, el selector global, la supervisión en segundo plano, las acciones de grupo, la consola y los jugadores globales, los avisos de memoria, Discord individual o combinado, la sincronización selectiva y los accesos de bandeja.

Las pruebas automáticas cubren la lógica y los cálculos de tamaño. La apariencia en cada monitor, la navegación web y las partidas en servidores reales requieren comprobación interactiva.
