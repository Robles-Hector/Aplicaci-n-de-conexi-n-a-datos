# Northwind Integral · ASP.NET Core MVC & PostgreSQL

Aplicación web integral desarrollada para la gestión comercial sobre la base de datos **Northwind** utilizando **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core** mediante el enfoque **Database First**, y motor relacional **PostgreSQL**.

Proyecto académico desarrollado para la asignatura de **Desarrollo Web para Integración de Tecnologías** en la **Universidad de las Fuerzas Armadas ESPE**.

---

## 🚀 Características Principales

- **Database First Integral**: Ingeniería inversa completa de las 12 tablas de Northwind en PostgreSQL, manteniendo intactas las restricciones de integridad relacional, claves primarias simples y compuestas, y claves foráneas.
- **Módulos CRUD Completos (12 Tablas)**:
  1. `Products` (Productos)
  2. `Categories` (Categorías)
  3. `Suppliers` (Proveedores)
  4. `Customers` (Clientes)
  5. `Orders` (Órdenes de Compra)
  6. `OrderDetails` (Detalles de Facturación - Clave compuesta `order_id`, `product_id`)
  7. `Employees` (Empleados - Jerarquía autoreferencial `ReportsTo`)
  8. `EmployeeTerritories` (Territorios asignados a Empleados - Clave compuesta `employee_id`, `territory_id`)
  9. `Shippers` (Empresas de Envíos / Transportistas)
  10. `Territories` (Territorios comerciales)
  11. `Regions` (Regiones macro)
  12. `UsStates` (Estados de EE.UU.)
- **Paginación Obligatoria del Lado del Servidor**:
  - Implementada con operadores LINQ deterministas: `.OrderBy().Skip().Take(5).ToListAsync()`.
  - Tamaño de página fijo: **5 registros por página** en todos los listados (`Index`).
  - Navegación interactiva con botones Anterior/Siguiente, numeración de páginas y conteo global con `.CountAsync()`.
- **Dashboard Principal con Indicadores LINQ & ViewBag**:
  - 12 tarjetas de indicadores numéricos en tiempo real en la página inicial (`/Home/Index`).
  - Cálculo mediante `ViewBag` y `CountAsync()` directamente contra la base de datos.
- **Diseño Personalizado con Bootstrap**:
  - Interfaz responsiva, limpia, moderna y con navegación intuitiva categorizada (Catálogo, Ventas, Organización, Geografía).
  - Integración de **Bootstrap Icons**.
  - Control de excepciones de integridad referencial (`DbUpdateException`) al eliminar registros con dependencias activas, mostrando alertas explicativas en interfaz.

---

## 🛠️ Requisitos del Sistema

- [.NET SDK 10.0+](https://dotnet.microsoft.com/download)
- [PostgreSQL 14+](https://www.postgresql.org/download/)
- [pgAdmin 4](https://www.pgadmin.org/) o herramienta cliente SQL compatible

---

## 💾 Restauración de la Base de Datos Northwind

El repositorio incluye el respaldo completo en `Database/northwind_backup.sql`.

### Opción 1: Mediante consola (psql)
```bash
# 1. Crear la base de datos en PostgreSQL
createdb -U postgres northwind

# 2. Restaurar el script SQL
psql -U postgres -d northwind -f Database/northwind_backup.sql
```

### Opción 2: Mediante pgAdmin 4
1. Abrir **pgAdmin 4** y conectarse a su servidor local.
2. Crear una nueva base de datos llamada `northwind`.
3. Abrir la herramienta **Query Tool** sobre la base `northwind`.
4. Abrir el archivo `Database/northwind_backup.sql` y ejecutarlo completo (F5).
5. Verificar la existencia de las 12 tablas en el esquema `public`.

---

## ⚙️ Configuración y Ejecución del Proyecto

1. **Clonar el repositorio**:
   ```bash
   git clone <URL_DEL_REPOSITORIO>
   cd NorthwindIntegral
   ```

2. **Configurar la cadena de conexión**:
   Asegúrese de configurar sus credenciales locales de PostgreSQL en el archivo `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "NorthwindConnection": "Host=localhost;Port=5432;Database=northwind;Username=postgres;Password=TU_PASSWORD"
     }
   }
   ```

3. **Restaurar paquetes y compilar**:
   ```bash
   dotnet restore
   dotnet build
   ```

4. **Ejecutar la aplicación**:
   ```bash
   dotnet run
   ```

5. **Acceder a la aplicación**:
   Abra su navegador web e ingrese a `https://localhost:5001` o `http://localhost:5000` (según los puertos asignados en consola).

---

## 📦 Estructura del Proyecto

```text
NorthwindIntegral/
├── Controllers/            # 12 Controladores CRUD + HomeController
├── Data/                   # DbContext (NorthwindContext)
├── Models/                 # Entidades scaffolded Database First
├── Views/
│   ├── Home/               # Dashboard con indicadores ViewBag y LINQ
│   ├── Categories/         # Vistas CRUD con paginación
│   ├── Customers/          # Vistas CRUD con paginación
│   ├── Employees/          # Vistas CRUD con paginación
│   ├── EmployeeTerritories/# Vistas CRUD con paginación
│   ├── Orders/             # Vistas CRUD con paginación
│   ├── OrderDetails/       # Vistas CRUD con paginación
│   ├── Products/           # Vistas CRUD con paginación
│   ├── Regions/            # Vistas CRUD con paginación
│   ├── Shippers/           # Vistas CRUD con paginación
│   ├── Suppliers/          # Vistas CRUD con paginación
│   ├── Territories/        # Vistas CRUD con paginación
│   ├── UsStates/           # Vistas CRUD con paginación
│   └── Shared/             # _Layout.cshtml y _Pagination.cshtml
├── Database/               # Respaldo SQL reutilizable (northwind_backup.sql)
├── appsettings.json        # Configuración y cadenas de conexión
└── Program.cs              # Registro de servicios e inyección de dependencias
```

---

## 👥 Institución

- **Universidad**: Universidad de las Fuerzas Armadas ESPE
- **Asignatura**: Desarrollo Web para Integración de Tecnologías
- **Laboratorio**: Northwind Integral · Database First · PostgreSQL
