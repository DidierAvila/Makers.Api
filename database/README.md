# Database Scripts

Este repositorio no tiene migraciones historicas de EF Core.
Para evitar conflictos con tablas ya existentes, las altas de base de datos
de `Loans` se manejan con scripts SQL idempotentes.

## Orden recomendado

1. Ejecutar `database/migrations/001_create_loan_schema.sql`
2. Ejecutar `database/seeds/001_seed_loans_initial_data.sql`

## Que incluye

- `migrations/001_create_loan_schema.sql`
  - Crea el esquema `loan`
  - Crea la tabla `loan.loans`
  - Crea constraints e indices

- `seeds/001_seed_loans_initial_data.sql`
  - Normaliza el permiso `loans.Update` a `loans.update`
  - Inserta permisos faltantes de `Loans`
  - Asigna permisos al rol `Administrador`
  - Deja al rol `Usuario` solo con `loans.create` y `loans.read`
  - Inserta un menu raiz `Loans` con ruta `/loans`
