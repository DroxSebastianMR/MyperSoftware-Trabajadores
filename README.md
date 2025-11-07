# 🧾 Prueba Técnica – Analista Programador .NET Core  

## 👨‍💻 Desarrollador  
**Sebastián Mercado Rojas**  
**Empresa:** *MyperSoftware*  
**Fecha:** Noviembre 2025  

---

## 🧱 Qué desarrollé  
Se desarrolló un **módulo web de mantenimiento de trabajadores** utilizando .NET Core, permitiendo **registrar, editar, listar y eliminar** trabajadores de manera dinámica.  
El sistema incluye carga de imágenes, confirmación de eliminación mediante modales y mensajes automáticos de éxito, todo dentro de una interfaz moderna, limpia y responsiva.  

---

## ⚙️ Tecnologías utilizadas  
- **ASP.NET Core 8 (MVC)** – Controladores y vistas.  
- **Entity Framework Core** – Conexión y manejo de datos con SQL Server.  
- **SQL Server** – Base de datos principal.  
- **Bootstrap 5** y **Bootstrap Icons** – Diseño visual moderno y responsivo.  
- **jQuery + AJAX** – Carga dinámica de modales y peticiones asincrónicas.  
- **Arquitectura en capas:**
  - `MyperSoftware.Web` → Presentación  
  - `MyperSoftware.Application` → Lógica de negocio  
  - `MyperSoftware.Domain` → Entidades  
  - `MyperSoftware.Infrastructure` → Acceso a datos  

---

## 💡 Funcionalidades implementadas  
- **CRUD completo de trabajadores** (crear, listar, editar, eliminar).  
- **Carga de imagen** de perfil en el registro.  
- **Edición mediante modal** sin recargar la página.  
- **Eliminación con confirmación** vía modal y AJAX.  
- **Mensajes de éxito** con notificaciones visuales.  
- **Persistencia en base de datos SQL Server** con procedimientos almacenados.  

---

## 🎨 Diseño del Prototipo (Figma)  
El diseño fue creado en **Figma**, con el objetivo de representar la interfaz antes del desarrollo.  
Se diseñaron las vistas principales: listado, registro, edición y confirmación.  
El enfoque principal fue la **usabilidad** y una **paleta azul moderna**, coherente con la identidad visual de *MyperSoftware*, asegurando compatibilidad tanto en escritorio como dispositivos móviles.  

---

## 🗃️ Base de Datos – SQL Server  
La base de datos se desarrolló en **Microsoft SQL Server** con el nombre **`TrabajadoresPrueba`**.  
Se definieron las siguientes tablas:  
- **Trabajadores:** almacena la información del personal.  
- **Logs:** registra los eventos del sistema.  

También se creó el procedimiento almacenado **`sp_ListarTrabajadores`** para listar los registros desde la aplicación.  

### 📜 Script SQL:
```sql
CREATE DATABASE TrabajadoresPrueba;
GO

USE TrabajadoresPrueba;
GO

CREATE TABLE Trabajadores (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombres NVARCHAR(100) NOT NULL,
    Apellidos NVARCHAR(100) NOT NULL,
    TipoDocumento NVARCHAR(50) NOT NULL,
    NumeroDocumento NVARCHAR(20) NOT NULL,
    Sexo NVARCHAR(10) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Foto NVARCHAR(MAX) NULL,
    Direccion NVARCHAR(200) NOT NULL
);
GO

CREATE PROCEDURE sp_ListarTrabajadores
AS
BEGIN
    SELECT * FROM Trabajadores;
END;
GO

CREATE TABLE Logs (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Fecha DATETIME NOT NULL,
    Nivel NVARCHAR(10) NOT NULL,
    Mensaje NVARCHAR(500) NOT NULL,
    Detalle NVARCHAR(MAX) NULL,
    Usuario NVARCHAR(100) NULL,
    Origen NVARCHAR(100) NULL
);

INSERT INTO Trabajadores (Nombres, Apellidos, TipoDocumento, NumeroDocumento, Sexo, FechaNacimiento, Foto, Direccion)
VALUES
('Carlos', 'Ramírez Pérez', 'DNI', '74859632', 'Masculino', '1992-04-15', NULL, 'Av. Primavera 123, Lima'),
('María', 'Gonzales López', 'DNI', '70458963', 'Femenino', '1988-09-20', NULL, 'Jr. Las Flores 456, Arequipa'),
('Jorge', 'Mendoza Torres', 'Pasaporte', 'XJ987654', 'Masculino', '1995-01-08', NULL, 'Calle Los Cedros 100, Trujillo'),
('Ana', 'Sánchez Vargas', 'DNI', '76549812', 'Femenino', '1990-07-22', NULL, 'Av. Grau 789, Cusco'),
('Lucía', 'Fernández Castro', 'Carnet Extranjería', 'CE009823', 'Femenino', '1997-03-30', NULL, 'Jr. Los Olivos 321, Piura');
