---
name: git-commit
description: Genera mensajes de commit estructurados, informales y con emojis, y hace commit solo de lo que el usuario ya añadió manualmente al stage. Usar únicamente cuando el usuario pida explícitamente un commit o sugerir un mensaje de commit. Nunca hace git add ni push; el push lo hace el usuario manualmente.
---

# Generador de Mensajes de Commit 🚀

Esta habilidad (skill) instruye a la IA sobre cómo generar mensajes de commit estructurados, informales y visualmente atractivos, y hacer el commit de lo que ya está en el stage.

## Cuándo hacer commit de verdad 🚨🔒

- 🚫 **PROHIBIDO por iniciativa propia:** nunca hacer `add` ni `commit` sin pedido explícito del usuario en el chat. ✨
- 🚫 **NUNCA `git add`:** el usuario añade las cosas manualmente al stage. Esta skill trabaja únicamente con lo que ya está en el stage, sin añadir nada por su cuenta. ✨
- 🚫 **NUNCA push:** prohibido hacer push en cualquier caso, aunque el usuario lo pida en el chat. El push lo hace el usuario manualmente, fuera de esta skill. Si el usuario pide «sube los cambios» o «haz commit y sube», hacer solo el commit y avisar que el push no se hizo y queda manual para el usuario. ✨
- ✅ **Con pedido explícito, sí se hace el commit:** si el usuario pide explícitamente el commit («haz commit», «sube los cambios»), primero cargar esta skill (`git-commit`) y luego ejecutar ese flujo completo: revisar lo staged, generar el mensaje y hacer el commit de lo staged. 💥
- 🎯 **Solo lo pedido, nada más:** si el usuario pide únicamente un mensaje, solo se genera el mensaje (sin commit); si pide un commit, solo se hace el commit (sin push, nunca). ✨
- 👀 **Antes de ejecutar:** revisar `git status` y el diff de lo que está en el stage (`git diff --staged`); incluir solo eso. Si no hay nada en el stage, detenerse y avisar al usuario para que lo añada manualmente. 👍
- 🔐 **Seguridad:** si el diff en el stage contiene tokens, contraseñas u otros secretos, detenerse y avisar al usuario en vez de commitear. 🚫

## Flujo de trabajo 🔄

1. Revisar `git status` y `git diff --staged`. 👀
2. Si el stage está vacío, detenerse y avisar; no añadir nada. 🚫
3. Si el diff staged contiene secretos, detenerse y avisar sin mostrar el secreto. 🔐
4. Generar el mensaje de commit siguiendo las reglas de abajo. ✍️
5. Hacer `git commit` solo con lo que ya está en el stage (con ese mensaje). 💥
6. Confirmar el resultado en una línea breve, indicando que el push no se hizo y queda manual para el usuario. ✅

## Reglas para el Mensaje de Commit:

Cuando se te pida crear o sugerir un mensaje de commit para los cambios realizados, **DEBES** adherirte estrictamente a los siguientes puntos:

1. **Estructura Requerida**:
   - Una descripción corta y concisa en la primera línea.
   - Una línea en blanco (salto de línea).
   - Una descripción más detallada, generalmente en forma de lista de viñetas enumerando los cambios.

2. **Estilo y Tono**:
   - Escribe de forma muy **concisa** y con un tono **informal** 😎.
   - ¡Añade **MUUUUCHOS EMOJIS** en todas partes! 💥✨🎉🔥 No seas tímido con los emojis, úsalos para dar vida y contexto a cada línea. 🚀🎨⚡️🛡️👀💯

3. **Restricciones de Contenido (¡MUY IMPORTANTE!)**:
   - Enumera **únicamente los cambios significativos** 🚀.
   - **NO** utilices nombres específicos de código (como nombres de variables, funciones, clases) ni nombres de archivos 🚫. Habla de la funcionalidad y el concepto general.
   - **NO** utilices frases repetitivas o formales como "esta confirmación", "este cambio hace", "en este commit", etc. 🙅‍♂️ Ve directo al grano y a la acción.

4. **Idioma**:
   - **SIEMPRE** escribir en **español neutro y lenguaje simple**, sin modismos ni conjugaciones regionales, tanto en el mensaje de commit como en cualquier respuesta asociada; usar analogías cotidianas solo cuando ayuden a entender. 🇪🇸🔥

---

### ✅ Ejemplo de un Mensaje de Commit Ideal:

```text
Mejoramos la lógica principal y limpiamos la casa 🧹✨🚀

- 🔥 Refactorizamos el flujo central para que vuele de lo rápido que es ⚡️
- 🎨 Ajustamos el formato general para mayor claridad visual y orden 👀
- 🐛 Aplastamos unos bugs molestos que estaban dando dolores de cabeza 💥
- ✨ Implementamos nuevas defensas para evitar futuros errores 🛡️
```
