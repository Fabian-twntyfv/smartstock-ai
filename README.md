# 📦 SmartStock AI — Sistema Inteligente de Inventario y Reabastecimiento

Sistema web full-stack diseñado para ayudar a PYMES a evitar pérdidas por **quiebre de stock** (quedarse sin mercancía) y **sobrestock** (comprar en exceso).

## 🚀 Innovación principal
El sistema calcula automáticamente el **Punto de Reorden** en base de datos mediante la fórmula:

`PuntoReorden = CEILING((PromedioVentaDiaria * DiasReposicion) + StockSeguridad)`

Y clasifica el estado de cada producto en tiempo real mediante alertas visuales:
- 🟢 **ÓPTIMO:** Inventario saludable.
- 🟡 **REABASTECER:** Alcanzó o bajó del punto de reorden.
- 🔴 **QUIEBRE DE STOCK:** Inventario agotado o crítico.

## 🛠️ Tecnologías utilizadas
- **Base de Datos:** SQL Server Express (Procedimientos Almacenados, borrado lógico y relaciones normalizadas).
- **Backend:** C# / ASP.NET Web API (.NET Framework) con arquitectura en capas (`Models`, `Data`, `Controllers`) y soporte CORS.
- **Frontend:** HTML5, CSS3, Bootstrap 5.3.1 y JavaScript puro (`Fetch API`).
- **Pruebas de API:** Postman + SQL Server Management Studio (SSMS).

## 📁 Estructura del repositorio
- `database/` → Script SQL completo (`SmartStockAI.sql`) con tablas, datos iniciales y procedimientos almacenados.
- `backend/` → API REST en C# (`SmartStockAPI`).
- `frontend/` → Interfaz web y consumo de API (`SmartStockFrontend`).

## ⚙️ Cómo ejecutarlo localmente
1. Ejecutar el script `database/Base de datos (SmartStockAI)/SmartStockAI.sql` en SQL Server.
2. Abrir la solución `.sln` en Visual Studio 2022, ajustar la cadena de conexión en `Data/ConexionBD.cs` y ejecutar el proyecto API.
3. Ajustar la URL de la API en `frontend/SmartStockFrontend/js/config.js` y abrir `index.html` con Live Server.

---
**Autor:** Jerson Fabián Cárdenas Martínez  
Técnico en Programación de Software — SENA (Ficha 3466401)
