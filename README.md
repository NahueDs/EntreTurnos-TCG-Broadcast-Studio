# Entre Turnos — TCG Broadcast Studio

Aplicación local para operar partidas físicas de Pokémon TCG y mostrar un overlay en OBS o Streamlabs. El operador controla la mesa manualmente.

## Funciones

- Jugadores y decks persistentes; importación de listas de TCG Live en español e inglés.
- Búsqueda independiente por jugador, limitada a su deck, con cantidades y descuento de usos por partida.
- Pokémon activo, banca de hasta ocho, evoluciones, daño, curación, energías, herramientas y condiciones.
- Premios, estadio, reloj, marcador BO1/BO3 y presentación de cartas.
- Historial, Deshacer/Rehacer, reinicio, autoguardado y recuperación de encuentros.
- Panel protegido por clave y overlay público con centro transparente, en 1920 × 1080.
- Catálogo inicial de 3.581 cartas. Las imágenes se guardan localmente después de descargarlas.

## Ejecutar desde el código fuente en Windows

Requisitos: Node.js 24 x64 y npm. La versión probada localmente es Node.js 24.14.1.

```powershell
npm ci
npm start
```

También podés abrir `INICIAR.bat` después de instalar las dependencias.

- Panel: http://localhost:3891/control
- Overlay: http://localhost:3891/overlay
- La primera ejecución genera una clave en `studio-data/CLAVE_OPERADOR.txt`; también aparece en la consola.
- Para operar desde otra computadora de la red local: `npm run start:lan` o `INICIAR-LAN.bat`.

En OBS/Streamlabs, agregar el overlay como fuente de navegador de **1920 × 1080** y ubicar las cámaras debajo. Las cámaras y el audio se administran desde el programa de transmisión.

## Preparar recursos para trabajar sin Internet

Con el estudio fuera de una partida activa, abrir **Cartas → Descargar todas las imágenes**. Se prioriza español y se consulta respaldo en inglés cuando la fuente española no está disponible. Comprobar la precarga de ambos decks antes de transmitir.

El repositorio contiene código, catálogo y fuentes de consulta. Las imágenes descargadas, la base SQLite, los jugadores, decks, claves, respaldos, dependencias y ejecutables no se publican. La copia portable local preparada para producción conserva sus recursos y datos.

## Pruebas

```powershell
npm run test:studio
npx playwright install chromium
npm run test:ui
npm run test:operator
```

Las pruebas de interfaz crean sus datos de ensayo en `studio/test/.runs`. El informe describe las pruebas realizadas y sus límites; sigue pendiente un ensayo prolongado junto a Streamlabs en el equipo final.

## Documentación

[Manual del operador](MANUAL_OPERADOR.md) · [Arquitectura](ARQUITECTURA.md) · [Pruebas](INFORME_PRUEBAS.md) · [Progreso](PROGRESO.md) · [Cambios](CHANGELOG.md) · [Pendientes](PENDIENTES.md).

## Licencias y créditos

Adaptación de [CardCast, de yzRobo](https://github.com/yzRobo/CardCast), basada en el commit `25e93783a89630a63fda0067b861b5613a8d6255`. Se conserva su código y atribución; ver [README original](README_CARDCAST_ORIGINAL.md) y [LICENSE](LICENSE). Código bajo GPL-3.0.

Datos de TCGdex: ver [LICENCIA-TCGDEX.txt](LICENCIA-TCGDEX.txt). Los derechos de Pokémon y las ilustraciones pertenecen a sus titulares. Proyecto independiente, sin afiliación oficial. Este software no incluye reconocimiento de cartas, IA ni procesamiento de cámaras.
