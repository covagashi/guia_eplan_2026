# Capítulo 11: Manejo de errores

Aquí tienes el código completo del **Validador Robusto** que desarrollamos en el Capítulo 11. Este script es un ejemplo práctico de cómo blindar tus aplicaciones contra errores inesperados, algo fundamental cuando trabajas en producción.

## ¿Qué hay en esta carpeta?

### `ValidadorRobusto.cs`
Es el script principal (~600 líneas). No es solo un validador; es un sistema completo que demuestra cómo manejar errores de forma profesional. Incluye:
*   Un sistema de **Logging** personalizado que guarda registros detallados en disco.
*   Validaciones defensivas para asegurar que los datos sean correctos antes de procesarlos.
*   Bloques `try-catch-finally` estratégicamente ubicados para que el script nunca se cierre inesperadamente (crash).
*   Excepciones personalizadas para identificar errores específicos de nuestro dominio eléctrico.

### `componentes.txt`
Es un archivo de datos "sucio" diseñado a propósito para romper el programa. Contiene:
*   Componentes válidos que deberían pasar sin problemas.
*   Trampas intencionales: corrientes negativas, textos vacíos, formatos incorrectos y valores fuera de rango. El objetivo es ver cómo el validador captura y reporta estos errores sin detenerse.

---

## Puesta en marcha

Para probar el script, necesitas preparar un par de cosas en tu equipo, ya que el código busca archivos en rutas específicas:

1.  **Prepara las carpetas**:
    Crea la carpeta `C:\temp\` y dentro de ella una carpeta para logs llamada `eplan_logs`.
    ```text
    C:\temp\eplan_logs\
    ```

2.  **Copia los datos**:
    Toma el archivo `componentes.txt` de esta carpeta y pégalo en `C:\temp\`.

3.  **Ejecuta en EPLAN**:
    *   Carga el script `ValidadorRobusto.cs` como siempre (**Utilidades > Scripts > Ejecutar**).
    *   Verás un reporte en pantalla resumiendo qué líneas pasaron y cuáles fallaron.
    *   Revisa el archivo de log en `C:\temp\eplan_logs\validacion.log` para ver el detalle técnico de la ejecución.

---

## Puntos clave del código

Si estás estudiando este código, presta atención a estas áreas:

*   **Línea 233**: Cómo el bloque `try-catch` específico envuelve solo la lógica de validación de un componente, permitiendo que si falla uno, el bucle continúe con el siguiente.
*   **Clase `Logger`**: Observa cómo se centraliza la escritura en archivos, manejando errores de I/O (como disco lleno o sin permisos) sin afectar al programa principal.
*   **Validación por capas**: Primero validamos que el archivo exista y sea accesible (`ValidadorArchivos`), y solo entonces intentamos leerlo y validar su contenido lógico (`ValidadorComponentes`).

## Personalización

El script está configurado para buscar en `C:\temp\`. Si prefieres usar otras rutas, solo edita las variables `rutaLog` y `archivoComponentes` al final del archivo, en la clase principal `ValidadorRobusto`.
