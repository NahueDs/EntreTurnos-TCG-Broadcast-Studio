## Organización del proyecto — 15/12/2026
83 scripts y recursos de preparación archivados en ../Archivo/Preparacion; cinco documentos iniciales trasladados a ../Documentacion. Registro y hashes en Archivo/MOVIMIENTOS.json. Lanzador actual y datos conservan sus rutas; copia original intacta. No se eliminó contenido. Los scripts históricos requieren recuperar su ubicación antes de ejecutarse.

## PS y reinicio — 15/12/2026
Resueltos signos visuales de PS y reinicio completo del tablero. Continúan los pendientes de datos y prueba prolongada ya documentados.

## Diseño del operador — 15/12/2026
Rediseño del operador aplicado. Tipografías locales verificadas en este Windows; en otras máquinas se utilizan las fuentes alternativas especificadas. Se mantienen pendientes de datos y prueba prolongada con Streamlabs.

## Uso de cartas y energías — 15/12/2026
En juegos guardados anteriores que no tengan registro de usos, el descuento comienza con las acciones hechas desde esta actualización; no se reconstruyen usos pasados incompletos. Para una lista inicial limpia utilizar Juego siguiente o crear encuentro. Las nuevas partidas registran todos los usos. Continúan los pendientes de textos y prueba prolongada con Streamlabs.

## Cantidades del deck — 15/12/2026
Cada carta de la lista del operador muestra su cantidad importada (por ejemplo Abra ×4). Se suma por ID de carta y se conserva la distinción entre impresiones. La cantidad corresponde a la lista cargada; el contador general del mazo se maneja por separado.

## Búsqueda por deck — 15/12/2026
La mesa muestra únicamente las cartas del deck asignado a cada jugador. El filtro se aplica siempre al buscar y cambiar categorías; se retiró el selector de catálogo general para jugadores con deck. Sin deck se mantiene búsqueda general. El administrador Cartas conserva el catálogo completo.

## Corrección de jugadores y decks — 15/12/2026
Corregido el identificador de edición retenido al guardar jugadores y decks. Se muestran los modos Nuevo/Editar y se evita sobrescribir un deck al seleccionar otro dueño. Copia de seguridad realizada y jugador histórico recuperado sin reasignar decks por suposición.

## Controles de partida — 14/12/2026
Resueltos: botón de finalización visible y edición de nombres desde la mesa. Permanecen los pendientes de datos y validación prolongada ya documentados.

## Actualización de imágenes — 14/12/2026
Resuelto: las 54 imágenes faltantes se incorporaron en inglés. No quedan imágenes pendientes en el catálogo local de 3.581 cartas. Continúan pendientes 24 efectos de entrenadores y la prueba prolongada con Streamlabs. Las imágenes inglesas son respaldo; una futura incorporación ES debe verificarse manualmente antes de reemplazarlas.

## Límites conocidos de la entrega 1.0
- 54 cartas sin imagen local y 24 entrenadores sin efecto completo; no se inventaron datos. Pueden completarse desde el administrador con fuentes verificables.
- Sigue pendiente una transmisión prolongada real en la PC de producción con Streamlabs y cámaras.
- Ejecutable sin firma comercial; no hay instalador global ni actualización automática. Requiere Windows x64 y .NET Framework 4.x (incluido normalmente en Windows 10/11).
- Mantener copias externas de studio-data para protegerse ante una falla del disco. Los respaldos locales no sustituyen esa copia.

# Pendientes y límites reales
## Datos
- 54 cartas sin imagen local: consultar cobertura-desarrollo.json en evidencias de la copia de desarrollo o filtro Solo pendientes en Cartas. Incluye colección clásica 30th-c, impresiones de energía SVE y algunas promos/variantes. No se asignaron imágenes de otra edición para disimular faltantes.
- 24 entrenadores sin effect en las 3.581 cartas (22 dentro del universo original H–J, tras completar cinco de los 27). Se intentó reimpresión exacta; textos divergentes o sin fuente permanecen vacíos.
- Trece nombres con tokens de energía ingleses en el snapshot ES original requieren cotejo humano; no se corrigieron mediante traducción generada.
- No hay validación competitiva integral ni equivalencia completa con todos los códigos de Limitless. Se ofrecen alias explícitos y resolución manual de líneas.

## Ensayo y distribución
- Falta ensayo presencial de varias horas junto a Streamlabs/OBS, cámaras y el hardware final de producción. Las pruebas aceleradas no acreditan esa estabilidad.
- Falta verificar instalación en otra PC Windows limpia y comportamiento con antivirus/firewall de ese equipo. El portable se verifica en el entorno actual.
- Latencia/consumo de GPU y CPU combinados con Streamlabs no medidos. El informe solo da medidas del motor aislado.
- No se incorporó instalador MSI/NSIS: se entrega carpeta portable con Node incluido, dos lanzadores y sin privilegios de administrador.
- La restauración manual de un backup debe hacerse con el servidor cerrado y conservando datos actuales e imágenes. Hay recuperación de encuentros desde interfaz; no hay botón de restauración destructiva de toda la DB.

## Operación
- Evolucionar permite elección manual sin validar cadena ni legalidad: responsabilidad del operador, conforme al enfoque sin motor integral de reglas.
- Energías especiales se registran por carta; sus efectos y unidades provistas se interpretan manualmente.
- Presentar una carta no activa ataques/efectos. El daño y premios se actualizan manualmente.
- Un undo/redo pausa reloj; al reiniciar programa, reloj que estaba corriendo contabiliza tiempo de cierre hasta ajuste del operador.
- El panel requiere pantalla de escritorio; a menos de 850 px usa desplazamiento horizontal.

No hay tareas ocultas de reconocimiento, procesamiento de cámaras, IA o transmisión de audio/video.

## Revisión visual 0.1.1
Resueltos el recorte del jugador 2 por tamaño de viewport, los símbolos de energías y los indicadores accesibles de turno. Se requiere revisar en la escena real de Streamlabs el espacio de cámara con la nueva distribución; no se alteraron escenas ni cámaras externas.

## Uso del contador — 0.1.2
El operador debe registrar la cantidad actual si recupera una partida anterior sin contador. El conteo no realiza seguimiento de identidades de cartas ocultas ni deduce robos a partir de la mesa. Las animaciones requieren actualizar/reabrir la fuente de navegador después de instalar esta revisión.
