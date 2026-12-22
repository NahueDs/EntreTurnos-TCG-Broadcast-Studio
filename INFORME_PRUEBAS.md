## Organización del proyecto — 15/12/2026
83 scripts y recursos de preparación archivados en ../Archivo/Preparacion; cinco documentos iniciales trasladados a ../Documentacion. Registro y hashes en Archivo/MOVIMIENTOS.json. Lanzador actual y datos conservan sus rutas; copia original intacta. No se eliminó contenido. Los scripts históricos requieren recuperar su ubicación antes de ejecutarse.

## PS y reinicio — 15/12/2026
44 pruebas Node aprobadas. UI: verificación de signos y PS reales en overlay, reinicio de ambos jugadores y recursos, conservación de nombres/decks, respaldo previo, undo/redo y recarga persistente. Ninguna lista guardada fue modificada.

## Diseño del operador — 15/12/2026
Revisión visual de la mesa en 1920×1080 y 1366×768, login y biblioteca. 27 comprobaciones generales y 12 de nombres/finalización aprobadas; escenarios de biblioteca y uso de cartas aprobados. Sin solicitudes externas ni errores JS en la prueba general. Se actualizó el fixture de estrés de ocho bancas para que tenga copias suficientes desde la incorporación del registro de usos; no representa una lista competitiva.

## Uso de cartas y energías — 15/12/2026
44 pruebas Node aprobadas. Comprobación UI: colocar y anexar descuentan, Ver no descuenta, Quitar energía funciona, +1/undo/redo y recarga conservan cantidades; deck guardado intacto. Pruebas de dominio cubren evolución, herramienta, entrenador, estadio, agotamiento, devolución, juego siguiente y privacidad.

## Cantidades del deck — 15/12/2026
Verificado en navegador: cantidades ×4, ×56 y ×60, suma de líneas repetidas de la misma carta, separación por jugador, filtros y recarga.

## Búsqueda por deck — 15/12/2026
Prueba de navegador: dos decks distintos, exclusión de cartas ajenas, búsquedas independientes y persistencia del filtro al recargar.

## Corrección de jugadores y decks — 15/12/2026
Prueba de interfaz aprobada: dos jugadores, tres decks, edición, cambio de dueño sin sobrescribir y recarga persistente, sin errores JavaScript.

## Controles de partida — 14/12/2026
12 comprobaciones de interfaz aprobadas para nombres y cierre: ambos jugadores/overlay, borradores, cancelación, vacío rechazado, pausa del reloj, conservación de mesa, undo/redo y recarga, sin errores JS. Regresión del operador: 18 comprobaciones aprobadas.

## Actualización de imágenes — 14/12/2026
42 pruebas Node aprobadas tras incorporar el respaldo EN. Se verificaron las 3.581 imágenes locales por hash y tamaño, sin faltantes ni corrupción. Las 54 imágenes inglesas se decodificaron en navegador. Se revisaron visualmente las muestras y galerías guardadas en evidencias. La partida no cambió durante la incorporación.

## Validación de entrega 1.0.0 — 14/12/2026
39 pruebas Node aprobadas: dominio, HTTP, energías, operación y cuatro casos de ciclo de vida. Se verificó bloqueo inmediato de mantenimiento, cancelación de seis descargas en vuelo antes de cerrar SQLite, diagnóstico protegido y cierre con token de proceso. Las pruebas de interfaz, overlay y lanzador se registran en evidencias con sufijo 1.0.0. No equivalen a una transmisión prolongada real con Streamlabs.

# Informe de pruebas — 0.1.0
Fecha: 2026-12-13. Windows, Node 24.14.1, SQLite nativo y Chromium de Playwright.

| Grupo | Resultado | Evidencia |
|---|---:|---|
| Dominio | 18 aprobadas / 0 fallos | studio/test/domain.test.js |
| Integración HTTP | 9 subpruebas + contenedor, todas aprobadas | studio/test/http.test.js |
| Interfaz real y overlay | 27 comprobaciones / 0 fallos | studio/test/browser.cjs |
| Carga acelerada | 2041 comandos, SQLite integrity_check=ok | studio/test/stress.cjs |
| Imágenes | Hash SHA-256 y tamaño verificados | studio/verify-assets.js |

Dominio cubre banca ocho con repetidos, capacidad reducida sin pérdida, evolución/involución con daño/anexos, energía especial, curación/PS, KO sin premios, privacidad, presentaciones, cambio de activo, condiciones, reloj virtual, BO, parser EN/ES y resolución ambigua. Persistencia cubre reinicio, undo/redo, idempotencia, conflicto de revisiones, rama redo, backup íntegro y recuperación de otro encuentro.

Integración cubre login, HTTP no autenticado, rechazo de origen ajeno, jugadores/decks, backup antes de nuevo encuentro, ausencia de decks/IDs privados en proyección, premios ocultos, bloqueo de mantenimiento durante encuentro y reapertura de SQLite.

Interfaz cubre login y creación de jugador/deck/encuentro mediante formulario, colocación por clic, daño/undo/redo, imagen del activo conservada al actualizar PS, evolución, ocho copias, movimiento de energía especial, premios múltiples, presentación, recarga del overlay, transparencia y geometría 1920×1080. Se bloquean todas las solicitudes fuera del servidor local: cero solicitudes externas y cero errores JavaScript. Es una prueba sin red externa permitida en navegador; no se cambió la configuración de Internet de Windows.

## Rendimiento medido
Carga acelerada: 2041 comandos en 1.82 s. Mayor tiempo de comando observado: 6.66 ms. CPU del proceso durante prueba: 593 ms; RSS 90.4 MB y heap usado 15.3 MB. Son medidas del motor aislado, no de toda la aplicación junto a Streamlabs. El reloj se comprobó con ocho horas virtuales, sin esperar ocho horas reales.

## Limitaciones de prueba
No se ensayaron todas las cartas visualmente, todas las combinaciones de efectos, ocho horas reales, transmisión real ni otra PC limpia. No se ocultan esas limitaciones. Los logs completos, capturas y mediciones se conservan en el directorio evidencias de desarrollo. Las 27 comprobaciones upstream de la auditoría no se cuentan como pruebas nuevas del producto.

## Comandos
En copia de trabajo: npm run test:studio; npm run test:ui (requiere Chromium y PLAYWRIGHT_BROWSERS_PATH); node studio/test/stress.cjs; node studio/verify-assets.js.

## Verificación portable
Se ejecutó el servidor con runtime/node.exe incluido: login HTTP 200, 3.581 cartas y descarga local de Pikachu sv05-051 HTTP 200 (52.510 bytes). Se aisló la carpeta portable de node_modules de desarrollo para comprobar sus propias dependencias. Se comprobó el uso por HTTP LAN sin crypto.randomUUID, reconexión de socket y fuentes parciales. Un overlay con cookie del operador tampoco recibe el snapshot privado.

También se verificaron cinco clics rápidos consecutivos de daño y cinco de curación: todos se aplicaron en orden, sin perder acciones.

## Revisión 0.1.1 — 2026-12-14
Backend: 30 pruebas aprobadas (incluye mapeo de energías Básico/Básica/Basic, símbolos de todos los costes y distinción de especiales). Interfaz general: 27 comprobaciones. Regresión visual: 22 comprobaciones con copia de la mesa real, incluido Abomasnow del jugador 2, icono de Agua, ventanas 1920×1080, 1536×716, 1366×768 y 1920×896, banca vertical de ocho, marcas de turno de ambos jugadores y persistencia por recarga. La comprobación de resize espera el ajuste del lienzo antes de medir geometría para evitar medir el frame anterior.

## Revisión 0.1.2
35 pruebas backend aprobadas: límites y separación de conteos, inicialización explícita de partidas anteriores, ausencia de doble descuento, KO/salida con motivos y recuperación/undo/redo. 18 comprobaciones nuevas de interfaz: cinco clics rápidos, ajuste directo y reversión, KO directo, avisos distintos, animación de activo y banca de jugador 2, no repetición al recargar, preservación de instancia y cantidades. Regresión general de interfaz y overlay ejecutada. Tests en studio/test/operator.test.js y operator-browser.cjs; logs en evidencias.

Entrega 1.0 verificada: 39 pruebas Node y 67 comprobaciones de navegador aprobadas (27 generales, 18 operador, 22 overlay). Autoprueba del ejecutable Windows: inicio del runtime, health 1.0.0, lectura pública y cierre con respaldo: código 0. Integridad SQLite ok tras migración; estado y credenciales idénticos a la copia anterior.
