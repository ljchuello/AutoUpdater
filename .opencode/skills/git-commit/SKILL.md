---
name: git-commit
description: Genera mensajes de commit estructurados, informales y con emojis, y hace commit + push solo de lo que el usuario ya añadió manualmente al stage. Usar únicamente cuando el usuario pida explícitamente un commit, subir cambios (push) o sugerir un mensaje de commit. Nunca hace git add.
---

# Generador de Mensajes de Commit 🚀

Esta habilidad (skill) instruye a la IA sobre cómo generar mensajes de commit estructurados, informales y visualmente atractivos para subir cambios al repositorio.

## Cuándo hacer commit o push de verdad 🚨🔒

- 🚫 **PROHIBIDO por iniciativa propia:** nunca hacer `add`, `commit` ni `push` sin pedido explícito del usuario en el chat. ✨
- 🚫 **NUNCA `git add`:** el usuario añade las cosas manualmente al stage. Esta skill trabaja únicamente con lo que ya está en el stage, sin añadir nada por su cuenta. ✨
- ✅ **Con pedido explícito, sí se hace:** si el usuario pide explícitamente el commit y subir los cambios («haz commit y sube», «sube los cambios»), primero cargar esta skill (`git-commit`) y luego ejecutar ese flujo completo: commit de lo staged + push. 💥
- 🎯 **Solo lo pedido, nada más:** si el usuario pide únicamente un commit, solo se hace el commit (sin push); si pide únicamente un push, solo se hace el push de lo ya commiteado. ✨
- 👀 **Antes de ejecutar:** revisar `git status` y el diff de lo que está en el stage (`git diff --staged`); incluir solo eso. Si no hay nada en el stage, detenerse y avisar al usuario para que lo añada manualmente. 👍
- 🔐 **Seguridad:** si el diff en el stage contiene tokens, contraseñas u otros secretos, detenerse y avisar al usuario en vez de commitear. 🚫

## Flujo de trabajo 🔄

1. Revisar `git status` y `git diff --staged`. 👀
2. Si el stage está vacío, detenerse y avisar; no añadir nada. 🚫
3. Si el diff staged contiene secretos, detenerse y avisar sin mostrar el secreto. 🔐
4. Generar el mensaje de commit siguiendo las reglas de abajo. ✍️
5. Hacer `git commit` solo con lo que ya está en el stage (con ese mensaje). 💥
6. Hacer `push` solo cuando el usuario haya pedido subir los cambios. 🚀
7. Confirmar el resultado en una línea breve. ✅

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
