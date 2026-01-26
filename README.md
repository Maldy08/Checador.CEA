# Checador CEA - Sistema de Descarga de Asistencias

Aplicación de escritorio (Windows Forms) desarrollada en C# .NET para la automatización, descarga y centralización de registros de asistencia desde relojes biométricos **Hikvision/ZKTeco** hacia una base de datos **Oracle**.

## 📋 Características Principales

* **Conexión Dinámica:** Carga la configuración de los relojes (IP, Puerto, Nombre) directamente desde la base de datos Oracle (`NOM_CHECADORES`) filtrando por estatus activo ('A').
* **Protocolo ISAPI:** Comunicación directa con dispositivos mediante protocolo HTTP/HTTPS con autenticación **Digest**.
* **Descarga Masiva Inteligente:** Implementación de paginación automática para descargar miles de registros sin perder información (Manejo de respuesta `"MORE"` y `searchResultPosition`).
* **Filtros de Biometría:**
    * Se solicita todo el historial (`minor: 0`) al dispositivo para evitar bloqueos de API.
    * Se filtra en memoria (C#) por **Minor 75** (Reconocimiento Facial) y **Minor 38** (Huella Dactilar).
    * *Limpieza automática:* Ignora registros de sistema, puertas abiertas o IDs de empleado nulos/ceros.
* **Integridad de Datos:**
    * Validación de periodos duplicados (pregunta al usuario antes de sobrescribir información).
    * Holgura de fechas automática (-2 días inicio / +2 días fin) para asegurar la captura de turnos nocturnos o cruzados.
* **Exportación:** Generación de reportes nativos en Excel (`.xlsx`) utilizando la librería `ClosedXML`.
* **Bitácora:** Registro detallado de intentos de lectura, estatus (éxito/error) y cantidad de registros en la tabla `NOM_CHECADORES_LECTURA`.

## 🛠️ Tecnologías y Dependencias

* **Lenguaje:** C# (.NET 6 / .NET 7 / .NET 8)
* **Framework:** Windows Forms
* **Base de Datos:** Oracle Database (11g/12c/19c)
* **Librerías NuGet Requeridas:**
    * `Oracle.ManagedDataAccess.Core`: Conexión nativa a Oracle.
    * `ClosedXML`: Generación de archivos Excel sin dependencia de Office.
    * `System.Net.Http.Json`: Manejo eficiente de peticiones REST/JSON.

## ⚙️ Configuración del Entorno

### 1. Base de Datos (Scripts SQL)

Asegúrate de ejecutar estos scripts en tu esquema de Oracle para crear las tablas necesarias:

#### A. Catálogo de Relojes
Tabla maestra donde se configuran los dispositivos.

    CREATE TABLE NOM_CHECADORES (
        ID_CHECADOR      NUMBER NOT NULL,
        NOMBRE_UBICACION VARCHAR2(100),
        DIRECCION_IP     VARCHAR2(50),
        PUERTO           VARCHAR2(10),
        MODELO           VARCHAR2(50),
        NUMERO_SERIE     VARCHAR2(50),
        ESTATUS          CHAR(1), -- 'A' = Activo, 'C' = Cancelado
        CONSTRAINT PK_NOM_CHECADORES PRIMARY KEY (ID_CHECADOR)
    );

#### B. Detalle de Checadas (Datos descargados)
Tabla donde se guardan los registros procesados (entradas y salidas).

    CREATE TABLE NOM_DESCARGA_CHECADAS (
        ANIO            NUMBER(4) NOT NULL,
        PERIODO_NOMINA  NUMBER NOT NULL,
        EMP             NUMBER NOT NULL,
        PRIMER_REGISTRO DATE,
        ULTIMO_REGISTRO DATE,
        ID_CHECADOR     NUMBER -- Relación con el reloj origen
    );

#### C. Bitácora de Lecturas (Logs)
Historial de ejecuciones para auditoría.

    CREATE TABLE NOM_CHECADORES_LECTURA (
        ID_LECTURA      NUMBER NOT NULL,
        ID_CHECADOR     NUMBER NOT NULL,
        PERIODO_NOMINA  NUMBER,
        ESTATUS         NUMBER, -- 1 = Éxito, 0 = Error
        TOTAL_REGISTROS NUMBER,
        FECHA_EJECUCION TIMESTAMP,
        MENSAJE         VARCHAR2(500),
        EJERCICIO       NUMBER
    );

### 2. Configuración en Código (`Form1.cs`)

En el encabezado de la clase `Form1`, configura las constantes de conexión y credenciales:

    // Credenciales de los dispositivos (Digest Auth)
    private const string USER_CHECADOR = "admin";
    private const string PASS_CHECADOR = "TuPasswordReal";

    // Cadena de conexión a Oracle
    private const string ORACLE_CONN_STRING = "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=172.xx.xx.xx)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=sistem)));User Id=usuario;Password=password;";

    // API local para obtener los periodos de nómina
    private const string URL_API_LOCAL = "[http://200.xx.xx.xx:7281](http://200.xx.xx.xx:7281)"; 

## 🚀 Uso de la Aplicación

1.  **Inicio:** Al ejecutar, la aplicación conecta a Oracle, obtiene los relojes con `ESTATUS = 'A'` y carga los periodos disponibles desde la API.
2.  **Parámetros:** Selecciona el **Ejercicio** (Año), **Tipo de Nómina** y el **Periodo** deseado.
3.  **Consultar:**
    * Presiona el botón **"Consultar"**.
    * El sistema verifica si ya existen datos para ese periodo/año. Si existen, solicitará confirmación para borrar y volver a descargar.
    * Se conecta secuencialmente a cada reloj, descarga la memoria completa (paginada), filtra los datos válidos y los inserta en Oracle.
4.  **Visualización:** El grid mostrará el resumen procesado (Empleado, Nombre, Fecha, Entrada, Salida, Origen).
5.  **Exportar:** Presiona **"Exportar a Excel"** para generar un archivo `.xlsx` con el contenido actual del grid.

## 🔍 Detalles Técnicos Importantes

* **Manejo de Paginación:** Debido a que los dispositivos limitan la cantidad de registros por respuesta, la app usa un bucle `while` que verifica la propiedad `responseStatusStrg`. Si el valor es `"MORE"`, se actualiza el `searchResultPosition` y se realiza una nueva petición hasta obtener `"OK"` o `"NO MATCH"`.
* **Estrategia de Filtros:** * Se envía `Minor: 0` en la petición JSON. Esto fuerza al dispositivo a entregar todos los eventos.
    * En C# se aplica el filtro estricto:
    
            .Where(e => (e.Minor == 75 || e.Minor == 38) && 
                        !string.IsNullOrEmpty(e.EmployeeNoString) && 
                        e.EmployeeNoString != "0")

* **Resiliencia:** Si un reloj falla (timeout, sin red), el error se registra en la bitácora (`NOM_CHECADORES_LECTURA`) pero el proceso continúa con el siguiente reloj en la lista.

## 📦 Instalación

1.  Clonar el repositorio.
2.  Abrir la solución en **Visual Studio 2022**.
3.  Restaurar paquetes NuGet (Clic derecho en la solución -> Restaurar paquetes).
    * *Paquetes principales: ClosedXML, Oracle.ManagedDataAccess.Core, System.Net.Http.Json*.
4.  Verificar conexión a VPN o Red Local (para acceso a Oracle y Relojes).
5.  Compilar y Ejecutar.

---
**Desarrollado para la Comisión Estatal del Agua (CEA) - Baja California.**
