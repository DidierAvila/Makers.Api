CREATE EXTENSION IF NOT EXISTS pgcrypto;

DO $$
DECLARE
    v_permission_upper uuid;
    v_permission_lower uuid;
BEGIN
    SELECT id
    INTO v_permission_upper
    FROM authentication.permissions
    WHERE name = 'loans.Update'
    LIMIT 1;

    SELECT id
    INTO v_permission_lower
    FROM authentication.permissions
    WHERE name = 'loans.update'
    LIMIT 1;

    IF v_permission_upper IS NOT NULL AND v_permission_lower IS NULL THEN
        UPDATE authentication.permissions
        SET name = 'loans.update',
            description = 'Actualizar prestamos.',
            updated_at = now()
        WHERE id = v_permission_upper;
    ELSIF v_permission_upper IS NOT NULL AND v_permission_lower IS NOT NULL THEN
        INSERT INTO authentication.role_permissions (role_id, permission_id)
        SELECT rp.role_id, v_permission_lower
        FROM authentication.role_permissions rp
        WHERE rp.permission_id = v_permission_upper
        ON CONFLICT DO NOTHING;

        DELETE FROM authentication.role_permissions
        WHERE permission_id = v_permission_upper;

        DELETE FROM authentication.permissions
        WHERE id = v_permission_upper;
    END IF;
END $$;

INSERT INTO authentication.permissions (id, name, description, status, created_at)
SELECT gen_random_uuid(), seed.name, seed.description, true, now()
FROM (
    VALUES
        ('loans.create', 'Crear solicitudes de prestamos.'),
        ('loans.read', 'Consultar prestamos.'),
        ('loans.update', 'Actualizar prestamos.'),
        ('loans.delete', 'Eliminar prestamos.'),
        ('loans.review', 'Aprobar o rechazar prestamos.')
) AS seed(name, description)
WHERE NOT EXISTS (
    SELECT 1
    FROM authentication.permissions p
    WHERE p.name = seed.name
);

UPDATE authentication.permissions
SET description = seed.description,
    updated_at = now()
FROM (
    VALUES
        ('loans.create', 'Crear solicitudes de prestamos.'),
        ('loans.read', 'Consultar prestamos.'),
        ('loans.update', 'Actualizar prestamos.'),
        ('loans.delete', 'Eliminar prestamos.'),
        ('loans.review', 'Aprobar o rechazar prestamos.')
) AS seed(name, description)
WHERE authentication.permissions.name = seed.name
  AND (
      authentication.permissions.description IS DISTINCT FROM seed.description
      OR authentication.permissions.updated_at IS NULL
  );

WITH admin_role AS (
    SELECT id
    FROM authentication.roles
    WHERE name = 'Administrador'
),
admin_permissions AS (
    SELECT id
    FROM authentication.permissions
    WHERE name IN ('loans.create', 'loans.read', 'loans.update', 'loans.delete', 'loans.review')
)
INSERT INTO authentication.role_permissions (role_id, permission_id)
SELECT admin_role.id, admin_permissions.id
FROM admin_role
CROSS JOIN admin_permissions
ON CONFLICT DO NOTHING;

WITH user_role AS (
    SELECT id
    FROM authentication.roles
    WHERE name = 'Usuario'
),
allowed_permissions AS (
    SELECT id
    FROM authentication.permissions
    WHERE name IN ('loans.create', 'loans.read')
)
INSERT INTO authentication.role_permissions (role_id, permission_id)
SELECT user_role.id, allowed_permissions.id
FROM user_role
CROSS JOIN allowed_permissions
ON CONFLICT DO NOTHING;

DELETE FROM authentication.role_permissions rp
USING authentication.roles r, authentication.permissions p
WHERE rp.role_id = r.id
  AND rp.permission_id = p.id
  AND r.name = 'Usuario'
  AND p.name IN ('loans.update', 'loans.delete', 'loans.review');

INSERT INTO authentication."Menus" (
    "Id",
    "Label",
    "Icon",
    "Route",
    "Order",
    "IsGroup",
    "ParentId",
    "Status",
    "CreatedAt",
    "UpdatedAt"
)
SELECT
    'f1fd3797-67cf-43ec-b4ec-1b0d8d4d45c1'::uuid,
    'Loans',
    'fas fa-money-check-alt',
    '/loans',
    100,
    false,
    NULL,
    true,
    now(),
    NULL
WHERE NOT EXISTS (
    SELECT 1
    FROM authentication."Menus"
    WHERE "Route" = '/loans'
);
