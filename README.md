# Scripts de Automatización EPLAN 2025

Colección completa de scripts C# para automatizar EPLAN Electric P8 usando **únicamente APIs gratuitas**.

## 📋 Requisitos

- **EPLAN Electric P8** (versión 2020 o superior)
- No se requieren licencias premium de DataModel ni HEServices

## 🚀 Cómo usar los scripts

1. Copia el archivo `.cs` del capítulo que necesitas
2. En EPLAN: **Utilidades > Scripts > Ejecutar**
3. Selecciona el archivo `.cs` y ejecuta

> **Nota**: Algunos scripts requieren preparar carpetas o archivos de datos. Consulta el README de cada capítulo para instrucciones específicas.

## 📚 Scripts por Capítulo

### Parte I: Fundamentos de C#

| Capítulo | Archivos | Descripción |
|----------|----------|-------------|
| [Cap 02](cap-02/) | `HelloWorld.cs` | Tu primer script en EPLAN |
| [Cap 03](cap-03/) | `CaidaTension.cs`, `CalculadoraCircuitos.cs` | Variables y tipos de datos |
| [Cap 04](cap-04/) | `VerificacionInstalacion.cs` | Operaciones y expresiones |
| [Cap 05](cap-05/) | `SelectorProtecciones.cs` | Control de flujo if/else |
| [Cap 06](cap-06/) | `ConfiguradorComponentes.cs` | Switch y patrones |
| [Cap 07](cap-07/) | `ProcesadorComponentes.cs` | Bucles for, while, foreach |
| [Cap 08](cap-08/) | `BibliotecaElectrica.cs` | Funciones y métodos |
| [Cap 09](cap-09/) | `GestorListaMateriales.cs` | Colecciones |
| [Cap 10](cap-10/) | `GestionComponentesPOO.cs` | Clases y objetos |
| [Cap 11](cap-11/) | `ValidadorRobusto.cs` | Manejo de errores |

### Parte II: EPLAN API

| Capítulo | Archivos | Descripción |
|----------|----------|-------------|
| [Cap 12](cap-12/) | `01_HolaMundo_MessageBox.cs`, `02_HolaMundo_MessageBoxAvanzado.cs`, `03_HolaMundo_BaseException.cs` | Atributo [Start] |
| [Cap 13](cap-13/) | `01_AccionSimple.cs`, `02_MultipleAcciones.cs`, `03_SuiteAcciones.cs` | Atributo [DeclareAction] |
| [Cap 14](cap-14/) | `01_EventHandlerSimple.cs`, `02_ExportarPdfAlCerrar.cs`, `03_EventHandlerConParametro.cs` | Event handlers |
| [Cap 15](cap-15/) | `01_RegisterBasico.cs`, `03_EventHandlerPermanente.cs`, `04_SuiteAutocargable.cs` | Register/Unregister |
| [Cap 16](cap-16/) | `01_ComandoSimple.cs`, `02_ComandoConValidacion.cs`, `03_ComandoSeguro.cs`, `04_AbrirReportesCompleto.cs` | Comandos simples |
| [Cap 17](cap-17/) | `01_MultiplesComandos.cs`, `02_WorkflowConValidacion.cs`, `03_WorkflowRobusto.cs`, `04_WorkflowVerificacionCompleto.cs` | Múltiples comandos |
| [Cap 18](cap-18/) | `01_ComandoConParametros.cs`, `02_ConfigurarAccion.cs`, `03_WorkflowParametrizado.cs`, `04_MultiplesParametros.cs` | Comandos con parámetros |
| [Cap 19](cap-19/) | `01_ScriptConParametros.cs`, `02_MultiplesParametros.cs`, `03_ScriptConValidacion.cs`, `04_ConfigurarPropiedadesProyecto.cs` | Parámetros múltiples |

### Parte III: Pathmap y Mensajes

| Capítulo | Archivos | Descripción |
|----------|----------|-------------|
| [Cap 20](cap-20/) | `01_ObtenerNombreProyecto.cs`, `02_ValidarProyectoAbierto.cs` | Pathmap variables |
| [Cap 21](cap-21/) | `01_NivelesMensajes.cs` | BaseException mensajes |

### Parte IV: Flujo de Control

| Capítulo | Archivos | Descripción |
|----------|----------|-------------|
| [Cap 22](cap-22/) | `01_MetodoConRetorno.cs`, `02_ValidacionConRetorno.cs` | Métodos con retorno |
| [Cap 23](cap-23/) | `01_SobrecargaBasica.cs`, `02_ExportacionSobrecargada.cs` | Sobrecarga de métodos |

### Parte V: Interacción Usuario

| Capítulo | Archivos | Descripción |
|----------|----------|-------------|
| [Cap 24](cap-24/) | `01_DeciderBasico.cs`, `02_ProcesarLoteConDecider.cs` | Decider |
| [Cap 25](cap-25/) | `01_ListSelectBasico.cs` | ListSelect |

### Parte VI: Barras de Progreso

| Capítulo | Archivos | Descripción |
|----------|----------|-------------|
| [Cap 26](cap-26/) | `01_ProgresoSimpleBasico.cs`, `02_ProgresoConCancelacion.cs` | SimpleProgress |

### Parte VII: Windows Forms

| Capítulo | Archivos | Descripción |
|----------|----------|-------------|
| [Cap 27](cap-27/) | `01_FormularioSimple.cs`, `02_FormularioAvanzado.cs` | Template Forms |
| [Cap 28](cap-28/) | `01_FormularioConControles.cs`, `02_FormularioExportacionCompleto.cs` | Formulario completo |
| [Cap 29](cap-29/) | `01_CambiarCursorSimple.cs`, `02_FormularioConCursor.cs` | Cambiar cursor |

### Parte VIII: Archivos y Carpetas

| Capítulo | Archivos | Descripción |
|----------|----------|-------------|
| [Cap 30](cap-30/) | `01_VerificarCarpetaSimple.cs`, `02_CrearEstructuraCarpetas.cs` | Verificar carpetas |

### Parte IX: Master Data

| Capítulo | Archivos | Descripción |
|----------|----------|-------------|
| [Cap 31](cap-31/) | `01_ContarArticulos.cs`, `02_InformeFabricantes.cs` | Contar artículos |

### Parte X: Casos Reales

| Capítulo | Archivos | Descripción |
|----------|----------|-------------|
| [Cap 32](cap-32/) | `01_ContarSeleccion.cs` | SelectionSet |
| [Cap 33](cap-33/) | `01_ClienteHTTP.cs` | Cliente REST |
| [Cap 34](cap-34/) | `01_LoggerRemoto.cs` | Logging remoto |
| [Cap 35](cap-35/) | `01_SignalR_Bridge.cs` | SignalR Bridge |
| [Cap 36](cap-36/) | `01_ConsolaExterna.cs` | EPLAN Remoting |

## ⚠️ Namespaces Utilizados

### Gratuitos (sin licencia)
- `Eplan.EplApi.Base`
- `Eplan.EplApi.ApplicationFramework`
- `Eplan.EplApi.Scripting`
- `Eplan.EplApi.Gui`
- `Eplan.EplApi.MasterData`
- Todos los namespaces `System.*`

### NO utilizados (requieren licencia premium)
- ❌ `Eplan.EplApi.DataModel`
- ❌ `Eplan.EplApi.HEServices`

## 📖 Guía Completa

La guía completa está disponible en [eplan.covaga.xyz/guia](https://eplan.covaga.xyz/guia/)

## 📄 Licencia

Estos scripts son de uso libre para aprendizaje y uso personal. Consulta la guía completa para más detalles.
