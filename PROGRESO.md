## Organización del proyecto — 15/12/2026
83 scripts y recursos de preparación archivados en ../Archivo/Preparacion; cinco documentos iniciales trasladados a ../Documentacion. Registro y hashes en Archivo/MOVIMIENTOS.json. Lanzador actual y datos conservan sus rutas; copia original intacta. No se eliminó contenido. Los scripts históricos requieren recuperar su ubicación antes de ejecutarse.

## PS y reinicio — 15/12/2026
Corregida la lectura de los controles de vida sin cambiar el registro interno de daño. Reinicio del encuentro implementado como acción reversible con respaldo SQLite previo.

## Diseño del operador — 15/12/2026
Rediseño visual de login, mesa, biblioteca, configuración y administrador. Jerarquía tipográfica, reloj y cifras tabulares, fondos planos, bordes discretos y colores reservados para jugadores y acciones.

## Uso de cartas y energías — 15/12/2026
Implementado registro persistente de copias usadas por jugador, descuento automático al colocar/evolucionar/anexar/usar entrenadores o estadios, devolución manual +1 y eliminación de energías identificadas por anexo. Undo/redo incluido.

## Cantidades del deck — 15/12/2026
Cada carta de la lista del operador muestra su cantidad importada (por ejemplo Abra ×4). Se suma por ID de carta y se conserva la distinción entre impresiones. La cantidad corresponde a la lista cargada; el contador general del mazo se maneja por separado.

## Búsqueda por deck — 15/12/2026
La mesa muestra únicamente las cartas del deck asignado a cada jugador. El filtro se aplica siempre al buscar y cambiar categorías; se retiró el selector de catálogo general para jugadores con deck. Sin deck se mantiene búsqueda general. El administrador Cartas conserva el catálogo completo.

## Corrección de jugadores y decks — 15/12/2026
Corregido el identificador de edición retenido al guardar jugadores y decks. Se muestran los modos Nuevo/Editar y se evita sobrescribir un deck al seleccionar otro dueño. Copia de seguridad realizada y jugador histórico recuperado sin reasignar decks por suposición.

## Controles de partida — 14/12/2026
Finalizar partida visible en la mesa; edición directa de ambos nombres con Guardar, Enter y Cancelar/Escape. Cierre y nombres persisten, se sincronizan y admiten deshacer/rehacer.

## Actualización de imágenes — 14/12/2026
Completadas las 54 imágenes pendientes en inglés: 30 Classic Collection, tres Mew RGB, cinco promos MEP y 16 energías SVE. Total: 3.581 imágenes locales, sin faltantes ni corrupción. Estado de partida conservado.

## Versión 1.0.0 — 14/12/2026
Lanzador nativo Windows x64, apertura del operador y overlay, acceso a clave, cierre controlado con respaldo y cancelación de descargas. Migración verificada de los datos existentes. Distribución portable con runtime y dependencias locales.

# Progreso — 2026-12-13
## Versión 0.1.0 funcional para ensayo
Implementados catálogo persistente, administrador, jugadores/decks EN/ES, motor manual, panel de producción, overlay, fuentes parciales, privacidad, acceso, recuperación, pruebas y lanzadores. Código fuente en studio/. No se modificó CardCast-original ni se realizaron commits o publicaciones remotas.

Catálogo: 3581 cartas; 3527 imágenes locales y 54 pendientes. Se recuperaron 134 de las 139 imágenes originalmente sin URL, consultando fuentes oficiales en español. Cinco efectos completados desde reimpresiones españolas idénticas con procedencia; quedan 24 entrenadores sin texto en el universo ampliado.

Pruebas: 28 de dominio/integración aprobadas y 27 comprobaciones de navegador. Prueba acelerada de 2041 comandos, integridad SQLite OK. Las imágenes se verifican por hash. El ensayo presencial prolongado con Streamlabs sigue pendiente. Ver INFORME_PRUEBAS.md y PENDIENTES.md.

Portable construido y verificado con su runtime de Windows y sus dependencias. Las cartas incompletas no impiden el ensayo: se muestran placeholders y avisos sin inventar datos.

## Ajustes solicitados — 2026-12-14
Implementada revisión 0.1.1: visibilidad de jugador 2 en ventanas menores, energía por símbolos, controles de uso de turno explícitos para ambos jugadores y disposición de referencia con banca vertical. Respaldo de código y SQLite previo al trabajo. No se sustituyen datos ni se reinicia el encuentro del operador.

## Panel operativo — 0.1.2
Implementados conteo manual de cartas restantes por jugador, KO/Sacar directos y animación de evolución en activo/banca. 35 pruebas backend aprobadas, 18 comprobaciones nuevas de interfaz y regresión de los flujos anteriores. Respaldos previos; no se reinició ni editó la mesa del operador durante pruebas.
