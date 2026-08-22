<div align="center">

# SUTODI

**Una suite de escritorio "todo en uno" hecha en C# / Windows Forms**

*Calculadora · Tabla Periódica interactiva · Editor de texto · Lista de tareas · Totito (Tic-Tac-Toe)*

</div>

---

## 📋 Descripción

**SUTODI** (de "Su Todo") es una aplicación de escritorio para Windows desarrollada en **C#** con **Windows Forms**, que reúne varias herramientas cotidianas en una sola interfaz con ventana personalizada (sin bordes nativos, con sus propios botones de cerrar/minimizar).

El proyecto nació como un ejercicio/borrador (`Noto-borrador1`) y actualmente incluye:

- 🧮 **Calculadora** — operaciones aritméticas básicas.
- 🧪 **Tabla Periódica interactiva** — los 118 elementos químicos, cada uno con su propia ventana de información (`Hidrogeno.cs`, `Oxigeno.cs`, `Uranio.cs`, etc.).
- 📝 **Editor de Texto** — edición de texto simple.
- ✅ **To Do List** — gestor de tareas pendientes.
- ❌⭕ **Totito** — Tic-Tac-Toe con dos modos: 1 Jugador vs CPU y Jugador 1 vs Jugador 2.
- 🗓️ Componentes de **Agenda** (datasets `AgendaDataSet` / `agenda2DataSet`) para funcionalidades de calendario.
- ℹ️ **Créditos** — pantalla de información del proyecto.

## 🖥️ Requisitos

- **Windows** (usa Windows Forms y APIs de `user32.dll`, por lo que **no es multiplataforma**).
- **.NET Framework 4.7.2**.
- **Visual Studio 2019** o superior (recomendado, por la versión del `.sln`) con la carga de trabajo **".NET desktop development"**.

## 🚀 Cómo ejecutarlo

1. Clona el repositorio:
   ```bash
   git clone https://github.com/Armasangel/Sutodi-Project.git
   ```
2. Abre `Noto-borrador1.sln` con Visual Studio.
3. Restaura los paquetes/dependencias si Visual Studio lo solicita.
4. Selecciona la configuración `Debug` o `Release` y presiona **F5** (o `Iniciar`) para compilar y ejecutar.

También puedes compilar desde la consola de desarrollador de Visual Studio con `MSBuild`:
```bash
msbuild Noto-borrador1.sln /p:Configuration=Release
```
El ejecutable resultante quedará en `Noto-borrador1/bin/Release/`.

## 📁 Estructura del proyecto

```
Sutodi-Project/
├── Noto-borrador1.sln          # Solución de Visual Studio
└── Noto-borrador1/             # Proyecto principal (WinForms)
    ├── Form1.cs                # Ventana principal (clase SUTODI) / menú de acceso a los módulos
    ├── Program.cs               # Punto de entrada de la aplicación
    ├── Calculadora.cs           # Módulo de calculadora
    ├── Tabla Periodica.cs       # Tabla periódica interactiva
    ├── [Elemento].cs (x118)     # Una ventana por cada elemento químico
    ├── Editor_De_Texto.cs       # Editor de texto
    ├── To Do List.cs            # Lista de tareas
    ├── Totito*.cs                # Juego de Tic-Tac-Toe (vs CPU / vs Jugador 2)
    ├── Creditos.cs               # Ventana de créditos
    ├── AgendaDataSet.xsd / agenda2DataSet.xsd   # Datasets de agenda
    ├── Properties/               # AssemblyInfo, Settings, Recursos
    └── Resources/                # Íconos, logos e imágenes usadas por la interfaz
```

> ⚠️ Nota: por tratarse de un proyecto de Windows Forms generado con el diseñador de Visual Studio, cada ventana tiene un par de archivos `NombreForm.cs` (lógica) y `NombreForm.Designer.cs` (diseño autogenerado, no editar a mano si se puede evitar).

## 🛠️ Estado del proyecto

Este es un proyecto en desarrollo/borrador (de ahí el nombre interno `Noto-borrador1`). Puede contener funcionalidades incompletas o en pruebas.

## 🤝 Contribuir

Si quieres colaborar:
1. Haz un fork del repositorio.
2. Crea una rama para tu cambio (`git checkout -b mi-mejora`).
3. Haz commit de tus cambios y abre un Pull Request.

## 📄 Licencia

Este proyecto aún no especifica una licencia. Si eres el autor y quieres permitir su uso/modificación por terceros, considera agregar un archivo `LICENSE` (por ejemplo, MIT).
