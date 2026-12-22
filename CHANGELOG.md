## Organización del proyecto — 15/12/2026
83 scripts y recursos de preparación archivados en ../Archivo/Preparacion; cinco documentos iniciales trasladados a ../Documentacion. Registro y hashes en Archivo/MOVIMIENTOS.json. Lanzador actual y datos conservan sus rutas; copia original intacta. No se eliminó contenido. Los scripts históricos requieren recuperar su ubicación antes de ejecutarse.

## PS y reinicio — 15/12/2026
Etiquetas de curación/daño expresadas en PS; botón personalizado Hacer daño. Nuevo Reiniciar partida: tablero vacío, marcador 0–0, juego 1, cantidades restauradas, premios desconocidos y reloj de 50:00 detenido.

## Diseño del operador — 15/12/2026
Nuevo operator-theme.css: tipografías, colores, densidad, navegación y estados de foco. Banca de 88 px y activo de 130 px para dar mayor espacio a la lista. Eliminadas las frases promocionales del login y catálogo.

## Uso de cartas y energías — 15/12/2026
Nueva cuenta de uso por carta dentro del estado del juego. Ver y mostrar ataques no consumen; usar entrenadores desde la lista sí consume. Quitar energía usa el botón rotulado Quitar y no devuelve automáticamente la copia a la lista.

## Cantidades del deck — 15/12/2026
Cada carta de la lista del operador muestra su cantidad importada (por ejemplo Abra ×4). Se suma por ID de carta y se conserva la distinción entre impresiones. La cantidad corresponde a la lista cargada; el contador general del mazo se maneja por separado.

## Búsqueda por deck — 15/12/2026
La mesa muestra únicamente las cartas del deck asignado a cada jugador. El filtro se aplica siempre al buscar y cambiar categorías; se retiró el selector de catálogo general para jugadores con deck. Sin deck se mantiene búsqueda general. El administrador Cartas conserva el catálogo completo.

## Corrección de jugadores y decks — 15/12/2026
Corregido el identificador de edición retenido al guardar jugadores y decks. Se muestran los modos Nuevo/Editar y se evita sobrescribir un deck al seleccionar otro dueño. Copia de seguridad realizada y jugador histórico recuperado sin reasignar decks por suposición.

## Controles de partida — 14/12/2026
Se expuso Finalizar partida fuera del historial y se agregó Cambiar nombre a ambos encabezados. El indicador FINALIZADO también funciona en modo de prueba. Se conserva el borrador durante actualizaciones de estado.

## Actualización de imágenes — 14/12/2026
Respaldo de imágenes EN cuando las fuentes ES fallan. Equivalencia por ID/expansión/número y registro de fuente e idioma. Fuentes alternativas verificadas incluidas en studio/english-image-sources.json. No se modificaron nombres ni efectos españoles.

## 1.0.0 — 14/12/2026
- Lanzador EntreTurnos-Studio.exe para Windows x64 con clave oculta y botones del estudio.
- Cierre autenticado por token efímero de proceso y restringido a loopback.
- Respaldo consistente al cerrar y cada 15 minutos; cancelación coordinada de descargas.
- Bloqueo de mantenimiento antes de iniciar tareas asíncronas y diagnóstico autenticado.
- Paquete limpio para distribución y migración separada de datos personales.

# Cambios — Entre Turnos
## 0.1.2 — 2026-12-14
- Contador manual persistente de cartas restantes (0–60), independiente por jugador y con undo/redo.
- Acceso directo KO y Sacar desde activo/banca y botones visibles en inspector.
- KO y salida mantienen motivo en historial; no toman premios ni modifican el mazo automáticamente.
- Animación de evolución y avisos distintos de KO/salida en overlay, dirigidos a instancia y posición.
- Eventos visuales efímeros después de confirmar transacción; no se reproducen por recarga, duplicación de comando o undo/redo.
- Pruebas de clics rápidos, conteo, salida/KO, evolución en ambos jugadores y recuperación.

## 0.1.1 — 2026-12-14
- Ajuste proporcional del lienzo para que ambos jugadores permanezcan completos al abrir el overlay en ventanas menores.
- Distribución cercana a la referencia: activo superior, banca en filas, premios verticales interiores y acciones al pie.
- Símbolos SVG locales para energías anexadas y costes de ataques; energía especial se conserva diferenciada y no se asume que provea un tipo concreto.
- Botones claros para marcar/desmarcar energía, partidario y retirada; estado por jugador sincronizado y persistente.
- Pruebas con copia de la partida guardada del operador y cuatro tamaños de ventana. Sin cambios en los datos de la partida real.

## 0.1.0 — 2026-12-13
- Aplicación de producción local con catálogo SQLite, administrador y recursos descargados.
- Jugadores/decks persistentes, importación EN/ES, resolución manual y equivalencias.
- Motor manual con instancias UUID, banca ocho, evoluciones, daño, anexos, premios privados, reloj y BO.
- Historial transaccional, undo/redo, idempotencia, conflictos de revisión, recuperación, backups y exportación.
- Panel de dos jugadores, atajos guardados, presentación independiente y overlay transparente.
- Acceso autenticado, modo LAN opcional y proyecciones públicas sin datos privados.
- Pruebas del dominio, HTTP, interfaz sin red externa, carga e integridad de imágenes.
- Lanzadores Windows y empaquetado portable con Node/dependencias/licencias.

Historial anterior de CardCast preservado en CHANGELOG_CARDCAST_ORIGINAL.md y clon original.

