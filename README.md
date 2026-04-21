# SIGTM - Sistema de Gestión para Tienda Minorista

## 📌 Descripción
SIGTM es un sistema web desarrollado en ASP.NET Core MVC (.NET 8), orientado a la gestión de una tienda minorista.  
Permite administrar productos, inventario, proveedores, empleados y procesos internos de forma organizada y eficiente.

---

## 🧩 Módulos implementados

- Gestión de Categorías
- Gestión de Proveedores
- Gestión de Productos
- Gestión de Empleados
- Gestión de Usuarios
- Movimientos de Inventario (entrada y salida con actualización automática de stock)
- Órdenes de Compra
- Detalle de Órdenes (cálculo automático del total)
- Reclamos de empleados
- Marcajes (control básico de asistencia)

---

## ⚙️ Tecnologías utilizadas

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core
- SQL Server LocalDB
- Bootstrap 5 (Bootswatch - Tema Lux)

---

## ▶️ Instrucciones de ejecución

1. Abrir el proyecto en Visual Studio 2022
2. Ejecutar en la Consola del Administrador de Paquetes: Update-Database
3. Ejecutar el proyecto (F5 o Ctrl + F5)

---

## 🗄️ Base de datos

- Motor: SQL Server LocalDB
- ORM: Entity Framework Core
- Migraciones incluidas en el proyecto

---

## 🔐 Usuarios y roles

El sistema incluye una estructura básica de usuarios con roles definidos en base de datos.  
La implementación completa de autenticación y autorización se plantea como mejora futura.

---

## 🌐 Despliegue

El sistema está preparado para ser desplegado en un entorno web utilizando servidores compatibles con ASP.NET Core.  

Para efectos de esta entrega, se ejecuta en entorno local mediante Visual Studio, garantizando su correcto funcionamiento.  

El funcionamiento completo del sistema puede observarse en el video demostrativo.

---

## 🎥 Video demostración
https://youtu.be/PZFzjvSJfvY

---

## 📌 Nota

Por temas de sincronización en la entrega, el repositorio fue actualizado posteriormente al envío inicial.  
Sin embargo, el sistema ya se encontraba desarrollado y funcional al momento de la evaluación.

---

## 🚀 Estado del proyecto

✔ Sistema funcional  
✔ Módulos principales implementados  
✔ Base de datos integrada  
✔ Interfaz profesional  

---

## 📈 Mejoras futuras

- Implementación de autenticación y control de acceso por roles
- Subida real de archivos en reclamos
- Reportes y dashboards
- Validaciones avanzadas de negocio

---

## 👨‍💻 Autor

Proyecto desarrollado como parte de la asignatura Ingeniería de Software.
