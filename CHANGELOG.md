# Changelog — sOC AutoTask

## 2026.12.07.0 — Menú de los cuadros de texto / Text-box menu

**Español**

- **Botón derecho en los cuadros de texto** (nombre de la tarea, textos que se escriben, atajos…):
  Cortar, Copiar, Pegar y Seleccionar todo, con sus iconos, en el idioma de la aplicación y con el
  aspecto de los demás menús, en claro y en oscuro, en vez del menú gris de Windows.
- El script de entrega enseña el resultado del banco también cuando `dotnet test` responde en
  castellano («Correctas!»).

**English**

- **Right-click on text boxes** (task name, typed texts, hotkeys…): Cut, Copy, Paste and Select all,
  with their icons, in the app's language and with the look of the other menus, in light and dark,
  instead of the grey Windows menu.
- The delivery script shows the test-bench result also when `dotnet test` answers in Spanish.

## 2026.10.16.0 — Menús con el aspecto de sOC / sOC-style menus

**Español**

- Los menús contextuales (el del botón «Más») y el del icono de la bandeja tienen el aspecto común
  de las apps sOC (General 6.14): tarjeta redondeada con los colores del tema, en claro y oscuro, y
  cada elemento con su icono; el de la bandeja ya no es el menú gris del sistema y muestra los
  atajos de grabar y reproducir.

**English**

- Context menus (the «More» button) and the tray icon menu share the common look of sOC apps
  (General 6.14): a rounded card in the theme colours, light and dark, with an icon on every item;
  the tray menu is no longer the grey system menu and shows the record and play shortcuts.

## 2026.10.03.0 — Pruebas de las ventanas / Window tests

**Español**

- Las ventanas (barra, ajustes, editor, guía, «Acerca de», novedades, diálogos, bandeja y atajos)
  y el reproductor de los exe compilados se prueban ahora con el banco automático: **301 pruebas**
  y **94,9 %** de cobertura sobre toda la aplicación (antes 191 pruebas y 57,0 % con la misma
  medida). Lo que la ventana pide al sistema (ganchos, `SendInput`, diálogos de abrir y guardar,
  registro, instancia única) pasa por una pieza que en las pruebas se cambia por un doble.
- Al cerrar la ventana principal o la de ajustes ya no se quedan enganchadas al cambio de idioma.
- Sin cambios en lo que se ve ni en cómo se usa.

**English**

- The windows (toolbar, settings, editor, guide, About, what's new, dialogs, tray and shortcuts)
  and the compiled-exe player are now covered by the automated test suite: **301 tests** and
  **94.9 %** line coverage of the whole app (was 191 tests and 57.0 % measured the same way).
  What the windows ask of the system (hooks, `SendInput`, open/save dialogs, registry, single
  instance) goes through one piece that tests replace with a double.
- Closing the main or settings window no longer leaves it subscribed to language changes.
- Nothing changes in what you see or how you use it.

## 2026.10.01.0 — Primera versión / First release

**Español**

- **Grabar** el ratón (movimientos, clics de los cinco botones, rueda vertical y horizontal) y el
  teclado en todo el sistema, con el botón o con **Ctrl+Alt+Mayús+R**. El atajo y los clics sobre
  la propia ventana no se graban. Funciona con varios monitores y con la pantalla escalada.
- **Reproducir** con el botón o **Ctrl+Alt+Mayús+P** (el mismo atajo para), con el tiempo que
  queda a la vista y cuenta atrás opcional. **Parada de emergencia** con Pausa, Bloq Despl o
  manteniendo Esc; al parar se sueltan todas las teclas.
- **Velocidad** 0,5×, 1×, 2×, 4×, 10×, 100× o la que elijas (0,1× a 1000×); **repetir** una vez,
  N veces o sin fin, con pausa entre vueltas. Se guardan con la grabación.
- **Ficheros** `.soctask` (comprobados al abrir: un fichero dañado se explica y no rompe nada),
  recientes, arrastrar y soltar, asociación opcional, e **importar `.rec`** (experimental).
- **Compilar a .exe**: un ejecutable de unos 1,4 MB que reproduce la grabación en cualquier PC,
  con su parada de emergencia.
- **Editor**: borrar, recortar inicio y final, simplificar movimientos, cambiar, escalar e insertar
  esperas, deshacer.
- Ventana pequeña con iconos y etiquetas ocultables, siempre encima opcional, área de
  notificación, claro/oscuro, español/inglés al momento, guía de configuración, novedades,
  reiniciar como administrador y modo portátil. Sin red.
- Pruebas: 191 de lógica, 8 de interfaz y 3 reales de grabar y reproducir.

**English**

- **Record** the mouse (moves, clicks of all five buttons, vertical and horizontal wheel) and the
  keyboard system-wide, with the button or **Ctrl+Alt+Shift+R**. The shortcut and clicks on the
  app's own window aren't recorded. Works with several monitors and scaled displays.
- **Play** with the button or **Ctrl+Alt+Shift+P** (the same shortcut stops), with the time left
  on screen and an optional countdown. **Emergency stop** with Pause, Scroll Lock or by holding Esc;
  stopping releases every key.
- **Speed** 0.5×, 1×, 2×, 4×, 10×, 100× or your own (0.1× to 1000×); **repeat** once, N times or
  forever, with a pause between loops. Saved with the recording.
- **Files** `.soctask` (checked when opened: a damaged file is explained and breaks nothing),
  recent files, drag and drop, optional association, and **.rec import** (experimental).
- **Compile to .exe**: a ~1.4 MB executable that plays the recording on any PC, with its
  emergency stop.
- **Editor**: delete, trim start and end, simplify mouse moves, change, scale and insert waits,
  undo.
- Small window with icons and hideable labels, optional always on top, notification area,
  light/dark, Spanish/English on the fly, setup guide, what's new, restart as administrator and
  portable mode. No network.
- Tests: 191 logic tests, 8 UI tests and 3 real record-and-play tests.
