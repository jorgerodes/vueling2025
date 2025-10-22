# 🛫 Vueling 2025 - Technical Test (.NET 8)

Proyecto desarrollado en **.NET 8** siguiendo los principios de **Clean Architecture** y **Domain-Driven Design (DDD)**.  
Incluye los dominios de **Transactions** y **Rates**, con conversión de divisas y persistencia en **PostgreSQL** dentro de un contenedor **Docker**.

---

## 🧱 Estructura del proyecto
- **GNB.Domain** → Entidades, Value Objects y eventos de dominio  
- **GNB.Application** → Casos de uso y servicios de aplicación  
- **GNB.Infrastructure** → Persistencia con EF Core y repositorios  
- **GNB.Api** → Endpoints REST y configuración

---

## 🐘 Base de datos
La base de datos se ejecuta en un contenedor Docker con **PostgreSQL**.

