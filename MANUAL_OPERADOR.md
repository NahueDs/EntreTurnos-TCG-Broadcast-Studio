## Organización del proyecto — 15/12/2026
83 scripts y recursos de preparación archivados en ../Archivo/Preparacion; cinco documentos iniciales trasladados a ../Documentacion. Registro y hashes en Archivo/MOVIMIENTOS.json. Lanzador actual y datos conservan sus rutas; copia original intacta. No se eliminó contenido. Los scripts históricos requieren recuperar su ubicación antes de ejecutarse.

## PS y reinicio — 15/12/2026
Verde +20 PS / +10 PS cura; rojo −10 PS / −20 PS quita vida. Hacer daño usa el valor personalizado como daño. Reiniciar partida vacía ambos tableros y estadio, cierra presentaciones, restaura las listas, premios y marcador, y deja 50:00 detenido. Conserva nombres y decks. Deshacer restaura el estado anterior con reloj pausado; Juego siguiente conserva el marcador de serie y es una acción distinta.

## Diseño del operador — 15/12/2026
El panel conserva las ubicaciones y acciones habituales. La navegación activa se identifica por subrayado; cada jugador mantiene su borde rojo o azul. El reloj, marcador, PS y contador usan cifras claras. Ctrl+F5 carga el nuevo tema. No requiere conexión a Internet.

## Uso de cartas y energías — 15/12/2026
La cantidad de la lista indica copias disponibles para usar en este juego. Clic en una carta la coloca/anexa/usa y descuenta una; Ver solo presenta. Al llegar a cero no se permite otro uso. +1 devuelve una copia cuando un efecto la recupera o para una corrección manual. Seleccionar un Pokémon y pulsar Quitar junto a la energía en Anexos elimina esa energía de la mesa; no la devuelve a la lista. Deshacer/rehacer restaura también las cantidades. El contador total de mazo sigue siendo manual e independiente. Juego siguiente restablece la lista.

## Cantidades del deck — 15/12/2026
Cada carta de la lista del operador muestra su cantidad importada (por ejemplo Abra ×4). Se suma por ID de carta y se conserva la distinción entre impresiones. La cantidad corresponde a la lista cargada; el contador general del mazo se maneja por separado.

## Búsqueda por deck — 15/12/2026
La mesa muestra únicamente las cartas del deck asignado a cada jugador. El filtro se aplica siempre al buscar y cambiar categorías; se retiró el selector de catálogo general para jugadores con deck. Sin deck se mantiene búsqueda general. El administrador Cartas conserva el catálogo completo.

## Corrección de jugadores y decks — 15/12/2026
Nuevo jugador y Nuevo deck limpian el modo de edición. Tras guardar, el formulario vuelve a nuevo. Editar carga el registro y muestra su nombre. Cambiar dueño mientras se edita un deck crea una copia para el nuevo jugador, conservando el anterior.

## Controles de partida — 14/12/2026
Para finalizar, pulsar Finalizar partida en el centro de la mesa: detiene el reloj y conserva las cartas y el marcador. Deshacer revierte el cierre. Para editar un nombre, pulsar Cambiar nombre junto al jugador, escribir y Guardar o Enter. Cancelar o Escape descarta la edición. El cambio llega al overlay y queda guardado en el encuentro.

## Actualización de imágenes — 14/12/2026
Las 54 cartas que antes no tenían imagen ahora usan su impresión en inglés, disponible sin Internet. Los datos del operador siguen en español. Reiniciar el estudio para cargar los recursos actualizados. El botón de descargar imágenes contempla EN después de ES; los recursos locales ya presentes se conservan.

## Inicio y cierre en la versión 1.0
Abrir EntreTurnos-Studio.exe o INICIAR.bat. Esperar el estado listo y pulsar Abrir panel del operador. Copiar la clave desde el lanzador; Mostrar permite verla. Mantener abierto el lanzador durante la transmisión. Cerrar estudio y guardar genera un respaldo y apaga el servidor; pausar primero el reloj si se desea detenerlo. No finalizar Node desde el Administrador de tareas. Si el puerto ya está ocupado, cerrar la instancia anterior desde su ventana o consola. INICIAR-LAN.bat habilita acceso desde otra PC; el registro indica las IP locales. INICIAR-CONSOLA.bat es la alternativa de diagnóstico.

Fuente Streamlabs/OBS: http://localhost:3891/overlay, 1920 × 1080. Las cámaras se configuran en Streamlabs/OBS. No actualizar catálogo ni descargar imágenes durante una partida. Los recursos faltantes muestran un marcador de posición.

# Manual del operador
## Inicio y preparación
Abrir INICIAR.bat, copiar la clave de consola e ingresar. Se guarda en studio-data/CLAVE_OPERADOR.txt. Usar una sola instancia del servidor; varios controles pueden conectarse. Un conflicto de revisión avisa y sincroniza en lugar de aplicar una acción a estado obsoleto.

Crear jugadores desde Jugadores y decks. Para editar, pulsar Editar junto al jugador. Para cada deck elegir jugador, poner nombre, pegar texto Live EN/ES y Validar lista. Debe sumar 60 cartas. Los nombres importados no se traducen para identificar: se usan código de expansión y número. Las líneas ambiguas/no encontradas muestran su número de línea; buscar carta en Cartas e ingresar su ID en el campo de resolución. También se pueden guardar borradores. La cantidad 60 no acredita legalidad competitiva: ese motor no está incluido.

En Encuentro seleccionar ambos jugadores y sus decks. Elegir BO1/BO3, ronda, minutos, premios 1–6 y capacidad de banca 0–8. Modo de prueba admite decks vacíos. Crear encuentro guarda el anterior y genera respaldo. Guardar configuración permite reutilizar los ajustes. Recuperar abre un encuentro guardado, después de respaldar el actual.

Revisar Precarga. Descarga de imágenes exige Internet y se hace antes de iniciar. El aviso muestra imágenes y efectos pendientes. Se permite iniciar con placeholders: las cartas no desaparecen ni se reemplazan por otra edición.

## Mesa y selección
Dos jugadores permanecen visibles. El borde resaltado señala el espacio seleccionado. Clic en Activo o banca vacía y luego en un Pokémon de la lista lo coloca. Cada colocación crea una instancia distinta aunque sea la misma carta. Los filtros de cada jugador son independientes y se limitan al deck; activar Catálogo general habilita búsqueda de emergencia.

Para cambiar activo seleccionar el Pokémon y elegir Intercambiar/mover a. Elegir un espacio vacío lo mueve; uno ocupado intercambia ambas instancias. Ir a banca quita condiciones especiales del Pokémon movido a esa zona. Reducir banca conserva todos los Pokémon excedidos y los señala; ampliarla recupera los mismos espacios.

## Daño, evolución y anexos
Seleccionar Pokémon y usar −20/−10 para curar, +10/+20 para daño. El campo permite múltiplos de 10; Curar todo deja daño en cero. Llegar a cero PS no retira automáticamente la carta. En PS/condiciones se cambia el modificador manual de PS, sin cambiar PS impresos ni daño.

Evolucionar cambia el modo del buscador: elegir la carta de evolución. Conserva instancia, daño, energías y herramientas; quita condiciones especiales. Involucionar vuelve a la carta anterior conservando esos datos. El operador verifica si la evolución elegida corresponde a la partida; no se ejecutan efectos de cartas.

Para anexar energía o herramienta seleccionar Pokémon, pulsar el botón y elegir carta. Energías básicas y especiales son cartas individuales; el programa no resuelve automáticamente cuántas unidades aporta una energía especial. En Anexos, × retira una carta; Mover permite elegir otro Pokémon del mismo jugador, identificado también por parte de su ID. Las herramientas se anexan a activo o banca.

En condiciones, clic activa/desactiva. Dormido/Paralizado/Confundido son excluyentes; Envenenado/Quemado se combinan. Fuera de combate retira instancia y la conserva en historial; no toma premios. Deshacer corrige cualquier acción reversible.

## Premios y turnos
Clic en premio lo toma o restaura. Identificar/corregir abre controles individuales: Asignar permite elegir la carta desde la lista del jugador. Es privada por defecto. Publicar autoriza explícitamente que aparezca en el overlay; Ocultar vuelve a retirarla del payload público. Restaurar devuelve a desconocido. Tomar no publica la carta. Para reducir posiciones, restaurar antes los premios que se quitarían.

Los tres botones Energía, Partidario y Retirada, debajo de los premios de cada jugador, indican uso durante el turno. Un clic los marca (✓ y color del jugador) y otro los desmarca; el overlay lo muestra inmediatamente. Cambiar turno alterna jugador y reinicia indicadores del jugador que comienza. No anexa energías ni ejecuta acciones de juego.

## Estadio, reloj y marcador
Elegir un estadio desde la lista lo coloca en el centro. Retirar lo quita. El marcador se cambia con −/＋ junto al nombre y respeta el máximo BO1/BO3.

El reloj se inicia/pausa y ajusta con minutos:segundos. Sigue en servidor sin depender del panel abierto. Al recuperar un cierre inesperado continúa el tiempo real transcurrido; ajustar manualmente si correspondiera. Deshacer/rehacer pausa el reloj para evitar saltos sorpresivos. Juego siguiente limpia mesa, conserva participantes/decks/marcador y respalda antes. Finalizar detiene reloj y desbloquea mantenimiento.

## Presentaciones
Ver en cualquier carta la muestra completa sobre su panel del overlay sin incorporarla a la mesa. En el inspector, Ataques y habilidades permite destacar nombre/descripción. Cerrar presentación vuelve al panel normal sin alterar el estado. No se descartan ni toman cartas al presentarlas.

## Atajos configurables
Por defecto: Z deshacer, Y rehacer, T cambiar turno, D daño +10, H curar 10, Espacio reloj, P ver/cerrar carta seleccionada. Se configuran y guardan desde Atajos. No funcionan mientras se escribe en campos y no permiten duplicados.

## Streamlabs / OBS
Agregar fuente de navegador 1920×1080 a http://localhost:3891/overlay. El centro es transparente. Agregar cámara cenital y cámaras de jugadores directamente en la escena, debajo. Fuentes independientes conservan el lienzo 1920×1080: /overlay/player/1, /overlay/player/2, /overlay/timer, /overlay/stadium y /overlay/prizes. No habilitar parámetros para premios privados: solo lo autorizado por el operador se envía al overlay.

Usar Vista previa para revisar composición. Al desconectarse, el overlay conserva el último estado y muestra aviso; al reconectar recibe snapshot completo. No interpretar el indicador de socket como prueba de que el programa está al aire en YouTube.

## Administración y respaldo
Cartas ofrece búsqueda, filtros de pendientes, edición JSON de campos, fuente de corrección y carga PNG/JPEG/WebP. Usar solo datos verificados. Cada corrección/carga genera respaldo previo. Encuadre manual cambia recorte visual de ilustración sin tocar cámaras. Agregar carta solicita JSON con ID, nombre, categoría, set.id y localId y una fuente.

Actualizar TCGdex descarga candidato completo, respalda y activa en transacción conservando correcciones manuales. No elimina registros previos. Una falla de red no activa un catálogo parcial. Descargas pueden repetirse para retomar; recursos ya almacenados se reutilizan. Operaciones de catálogo se bloquean durante encuentro activo.

Historial y acciones permite Crear respaldo y Exportar resultado JSON. Archivos en studio-data/backups; errores en studio-data/logs. Mantener juntos studio-data, sus imágenes y el programa. Para mover o restaurar manualmente una versión, cerrar primero y conservar copia completa del directorio existente. No se elimina automáticamente ningún encuentro/deck/jugador.


## Distribución del overlay 0.1.1
El activo aparece arriba; banca en filas verticales con ilustración, ataques/habilidad y PS. Con siete u ocho Pokémon las filas se compactan; la presentación de carta permite ver los detalles completos. Los premios van sobre el borde interior, los indicadores de turno al pie, el estadio arriba al centro y reloj/etapa abajo al centro. En una ventana pequeña se escala el lienzo completo para mantener visibles ambos jugadores. Streamlabs debe usar ancho 1920 y alto 1080.
Las energías básicas se muestran por símbolo y cantidad, sin etiquetas como “Agua ×1”. Las especiales usan un símbolo diferenciado; su efecto se sigue interpretando manualmente.

## Cartas restantes, KO y evolución — 0.1.2
Arriba de cada jugador está MAZO / Cartas restantes. −1 o −5 descuenta; +1 o +5 devuelve cantidad al contador. También se escribe la cantidad directamente. Es manual y admite deshacer/rehacer; colocar, evolucionar y retirar no descuentan automáticamente. En una partida previa sin registro se ve —: ingresá la cantidad actual o elegí Inicio 60 / 7 mano + 6 premios: 47 cuando eso corresponda a tu mesa. El programa no adivina cartas ya robadas. Al pasar a otro juego, el contador vuelve a 60 para prepararlo.
Cada Pokémon ocupado tiene KO y × en la esquina. KO significa fuera de combate; × significa sacar de mesa por otro motivo. El inspector también ofrece ambos botones grandes, sin abrir menús avanzados. Se quita únicamente esa instancia, conservando motivo y datos para deshacer. No descuenta premios.
Evolucionar conserva el flujo de selección de carta y añade un destello/rotulado breve sobre el Pokémon del overlay (activo o banca). No bloquea el panel. KO y salida muestran avisos distintos. Al recargar una fuente se recupera la mesa sin volver a animar movimientos pasados.
