## Organización del proyecto — 15/12/2026
83 scripts y recursos de preparación archivados en ../Archivo/Preparacion; cinco documentos iniciales trasladados a ../Documentacion. Registro y hashes en Archivo/MOVIMIENTOS.json. Lanzador actual y datos conservan sus rutas; copia original intacta. No se eliminó contenido. Los scripts históricos requieren recuperar su ubicación antes de ejecutarse.

## PS y reinicio — 15/12/2026
resetMatch preserva identidad del encuentro, jugadores, decks, formato, ronda y capacidad de banca. Restablece ambos estados de jugador, consumos, mesa, presentaciones y temporizador. Store registra snapshots para undo/redo; servidor realiza backup antes de ejecutar resetMatch. Los botones de PS mantienen data-damage interno, invirtiendo solo el signo mostrado.

## Diseño del operador — 15/12/2026
operator-theme.css se carga después de studio.css y concentra el tema del operador. Usa Arial/Helvetica para lectura y Bahnschrift/Arial Narrow para encabezados y cifras, con alternativas sans-serif. No se redistribuyen fuentes comerciales ni se solicitan fuentes remotas. El overlay conserva su hoja de estilos independiente.

## Uso de cartas y energías — 15/12/2026
player.cardUseCounts registra usos por ID. engine.apply valida y consume atómicamente tras la acción; place/evolve/attachEnergy/attachTool/useCard/stadium consumen, present/moveEnergy/removeAttachment no. restoreCard reduce el uso hasta cero. El registro no se envía al overlay público, se persiste con snapshots y se reinicia mediante freshPlayer en resetGame. No se actualizan los registros de decks.

## Cantidades del deck — 15/12/2026
Cada carta de la lista del operador muestra su cantidad importada (por ejemplo Abra ×4). Se suma por ID de carta y se conserva la distinción entre impresiones. La cantidad corresponde a la lista cargada; el contador general del mazo se maneja por separado.

## Búsqueda por deck — 15/12/2026
La mesa muestra únicamente las cartas del deck asignado a cada jugador. El filtro se aplica siempre al buscar y cambiar categorías; se retiró el selector de catálogo general para jugadores con deck. Sin deck se mantiene búsqueda general. El administrador Cartas conserva el catálogo completo.

## Corrección de jugadores y decks — 15/12/2026
Corregido el identificador de edición retenido al guardar jugadores y decks. Se muestran los modos Nuevo/Editar y se evita sobrescribir un deck al seleccionar otro dueño. Copia de seguridad realizada y jugador histórico recuperado sin reasignar decks por suposición.

## Controles de partida — 14/12/2026
Los controles utilizan los comandos existentes finish y configure, con revisión y cola de operaciones. La edición del nombre conserva un borrador local hasta guardar; el nombre confirmado vive en SQLite y en la proyección pública.

## Actualización de imágenes — 14/12/2026
downloadImages prioriza recursos locales y fuentes ES; después consulta la carta inglesa con el mismo ID, set y localId. Fuentes alternativas verificadas se fijan por carta en english-image-sources.json. assets almacena URL, idioma, hash y tamaño. Classic Collection usa índice de catálogo; las imágenes conservan su número histórico impreso y sello del 30.º aniversario.

## Lanzador y ciclo de vida 1.0
El lanzador WinForms (.NET Framework 4.x, Windows x64) ejecuta el runtime Node incluido, sin instalar servicios. Un token aleatorio por proceso autoriza exclusivamente el cierre local. El cierre bloquea nuevas operaciones, cancela recursos, espera las escrituras y genera un backup antes de cerrar SQLite. Respaldo automático cada 15 minutos mientras no hay mantenimiento. GET /api/studio/diagnostics requiere sesión y reporta integridad, catálogo y revisión. El ZIP de distribución contiene catálogo e imágenes, sin jugadores, decks ni credenciales del operador. La copia local migrada conserva esos datos.

# Arquitectura implementada
## Base
Node.js + Express + Socket.IO + better-sqlite3, conservados de CardCast. Se creó un servidor especializado en studio/server.js y un motor de dominio en studio/engine.js. La implementación reemplaza el flujo de producción upstream, que se conserva mediante npm run start:cardcast; el clon original no se modifica.

## Estado y consistencia
SQLite WAL, synchronous FULL. Cada comando contiene commandId, matchId y expectedRevision; transacción persiste evento, paso before/after y snapshot antes de emitir a clientes. CommandId evita duplicados; revisión obsoleta responde 409. Undo/redo mueve cursor persistente y pausa reloj; nueva acción borra solo la rama redo después del cursor. Eventos históricos se conservan. Un cierre recupera snapshot, historial y cursor.

Dos jugadores, activo y arreglo estable de ocho posiciones; capacidad independiente. Pokémon con UUID, carta, pila evolutiva, daño, modificador PS, energías/herramientas por UUID y condiciones. PS restantes derivados. Reloj usa referencia de tiempo del servidor, no intervalos del panel. Las presentaciones son independientes de mesa y se conservan como estado reversible.

## Tablas
cards (JSON de proveedor + override), aliases, assets (hash/fuente/idioma), players, decks, matches, steps, events, commands, templates y meta. studio/seed.json contiene 3.581 registros auditados sin precios; la primera ejecución lo importa sin Internet. Catálogo y recursos usan procedencia; no se completan traducciones generándolas.

## Seguridad
Sesión por cookie HttpOnly/SameSite Strict (12 horas), clave aleatoria inicial con hash scrypt y salt, limitación de intentos de login y comprobación de origen para escrituras. Modo local por defecto; --lan habilita interfaz de red. Socket privado solo para sesión autenticada, HTTP protegido para todas las mutaciones y consultas de administración. Los comandos no se aceptan desde sockets públicos. La proyección pública elimina IDs de jugador, decks, descarte e identidades de premios no autorizados. No hay modo de overlay para solicitar información privada.

## Recursos y respaldo
Imágenes validadas por cabecera de archivo, almacenadas localmente con hash SHA-256 y nombre derivado de ID+hash. Rutas públicas solo sirven assets registrados. Precarga comprueba bytes/hashes. No hay descarga diferida durante overlay. Se investigaron TCGdex y rutas oficiales de Pokémon ES para faltantes; códigos ambiguos no se usan para completar imágenes. Efectos idénticos de reimpresiones con mismo nombre/subtipo se reutilizan con procedencia. No se sustituye texto inglés como traducción oficial.

Actualización exclusivamente manual fuera de encuentro, validación de candidato antes de transacción, backup SQLite antes de mantenimiento/reset/recuperación/nuevo encuentro. No se eliminan encuentros ni recursos previos. Archivos de imagen reemplazados quedan conservados; no hay recolector destructivo. Los backups de DB requieren conservar también el directorio de imágenes para una restauración completa.

## Interfaz y overlay
HTML/CSS/JS local sin fuentes o CDN externos. Panel con dos jugadores y control central. Snapshot público y snapshot privado por Socket.IO; reloj se actualiza una vez por segundo. Render del activo evita reemplazar imagen ante cambios de daño. No audio/video, sin filtros de cámara, sin bucles de animación permanentes. Fuentes parciales comparten proyección y mismo lienzo 1920×1080.

## Distribución
Portable Windows con Node y dependencias de ejecución, código fuente GPL y avisos. Cada compilación genera carpeta nueva; no pisa datos. Se conserva script de instalación de dependencias en copia de desarrollo, pero el usuario del portable no necesita npm. No se habilita firewall ni se crean accesos directos fuera del proyecto.


El panel serializa comandos rápidos en una cola; no descarta clics mientras espera la respuesta de una acción previa. Las acciones pendientes para un encuentro reemplazado se rechazan de forma visible.

## Overlay y controles 0.1.1
Canvas interno estable de 1920×1080, escalado con fitStage al viewport; coordenadas de ambos paneles quedan dentro del lienzo en escritorio y vista previa. Bancas conservan ocho posiciones, renderizadas como filas sin compactar índices de datos. energy-symbols.js comparte mapeo Básico/Básica/Basic, SVG y agrupación entre control y overlay. No se identifica una energía especial por el nombre de un tipo. Los botones turn-toggle emiten turnAction con toggle:true para aplicar cada clic contra estado persistente del servidor; la ruta booleana anterior sigue compatible.

## Operación y avisos 0.1.2
deckRemaining es cantidad manual por jugador, validada entre 0 y 60 y registrada como comando deckCount; delta se aplica al estado del servidor, evitando perder clics rápidos. Los encuentros antiguos no reciben un conteo inventado: se inicializa explícitamente desde el control. resetGame inicia 60. KO/remove conservan reason y snapshot de instancia; cantidades y premios siguen independientes.
visual-events.js construye eventos públicos mínimos desde la transición confirmada, únicamente para evolve/knockout/remove. Se emiten una sola vez por commandId confirmado y no se persisten ni reenvían al conectar. El overlay deduplica eventos, valida instancia/carta/posición contra snapshot y limpia efectos por temporizador o cambio de estado. Animaciones breves de opacidad/transformación, sin video/audio ni cámara, y sin depender de sincronía de relojes entre PCs.
