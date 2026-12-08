-- ---------------------------------------------------------------------------
-- Datos de demo del CRM .NET.  Uso: ./seed/seed.sh  (con `docker compose up` corriendo)
--
-- - Requiere que la API ya haya arrancado una vez (aplica las migraciones de EF Core).
-- - Idempotente: si ya existe admin@crm.com no hace nada.
-- - Enums como texto, igual que EF Core los guarda (HasConversion<string>).
-- - Password de todos los usuarios: Demo123456 (hash BCrypt).
-- ---------------------------------------------------------------------------
DO $seed$
DECLARE
    pwd  text := '$2a$11$GaxVER.wUFdG9jsClodiuOjYlUuYQONx7RXJdVJpg03YUWCvZpXuS';
    u_admin uuid := '11111111-0000-0000-0000-000000000001';
    u_sofia uuid := '11111111-0000-0000-0000-000000000002';
    u_marco uuid := '11111111-0000-0000-0000-000000000003';

    c_tech  uuid := '22222222-0000-0000-0000-000000000001';
    c_hotel uuid := '22222222-0000-0000-0000-000000000002';
    c_farma uuid := '22222222-0000-0000-0000-000000000003';
    c_logis uuid := '22222222-0000-0000-0000-000000000004';
    c_edu   uuid := '22222222-0000-0000-0000-000000000005';
    c_food  uuid := '22222222-0000-0000-0000-000000000006';

    t_vip   uuid := '33333333-0000-0000-0000-000000000001';
    t_ent   uuid := '33333333-0000-0000-0000-000000000002';
    t_pyme  uuid := '33333333-0000-0000-0000-000000000003';
    t_renov uuid := '33333333-0000-0000-0000-000000000004';

    d1 uuid := '44444444-0000-0000-0000-000000000001';
    d2 uuid := '44444444-0000-0000-0000-000000000002';
    d3 uuid := '44444444-0000-0000-0000-000000000003';
    d4 uuid := '44444444-0000-0000-0000-000000000004';
    d5 uuid := '44444444-0000-0000-0000-000000000005';
    d6 uuid := '44444444-0000-0000-0000-000000000006';
    d7 uuid := '44444444-0000-0000-0000-000000000007';

    l1 uuid := '55555555-0000-0000-0000-000000000001';
    l2 uuid := '55555555-0000-0000-0000-000000000002';
    l3 uuid := '55555555-0000-0000-0000-000000000003';
    l4 uuid := '55555555-0000-0000-0000-000000000004';
    l5 uuid := '55555555-0000-0000-0000-000000000005';
    l6 uuid := '55555555-0000-0000-0000-000000000006';
BEGIN
    IF EXISTS (SELECT 1 FROM "Users" WHERE "Email" = 'admin@crm.com') THEN
        RAISE NOTICE 'Los datos de demo ya existen; no se inserta nada.';
        RETURN;
    END IF;

    -- Usuarios
    INSERT INTO "Users" ("Id","Email","PasswordHash","FullName","Role","CreatedAt") VALUES
        (u_admin, 'admin@crm.com', pwd, 'Administrador', 'Admin', now() - interval '120 days'),
        (u_sofia, 'sofia@crm.com', pwd, 'Sofia Navarro', 'SalesRep', now() - interval '90 days'),
        (u_marco, 'marco@crm.com', pwd, 'Marco Delgado', 'SalesRep', now() - interval '60 days');

    -- Tags
    INSERT INTO "Tags" ("Id","Name","Color") VALUES
        (t_vip, 'VIP', '#f59e0b'),
        (t_ent, 'Enterprise', '#6366f1'),
        (t_pyme, 'PyME', '#10b981'),
        (t_renov, 'Renovacion', '#ef4444');

    -- Clientes
    INSERT INTO "Customers" ("Id","Name","Email","Phone","Company","Address","CreatedAt","UpdatedAt") VALUES
        (c_tech,  'Roberto Aguilar', 'raguilar@techsolutions.mx', '+52 81 2000 1000', 'Tech Solutions MX', 'Av. Lazaro Cardenas 2400, San Pedro, NL', now() - interval '100 days', now() - interval '3 days'),
        (c_hotel, 'Claudia Ponce',   'cponce@hotelesmar.com',     '+52 998 300 2000', 'Hoteles Mar Caribe', 'Blvd. Kukulcan km 12, Cancun, QRoo', now() - interval '80 days', now() - interval '10 days'),
        (c_farma, 'Alberto Nunez',   'anunez@farmasalud.mx',      '+52 55 4000 3000', 'FarmaSalud', 'Av. Revolucion 1500, CDMX', now() - interval '70 days', now() - interval '1 days'),
        (c_logis, 'Daniela Ortiz',   'dortiz@logistix.mx',        '+52 33 5000 4000', 'Logistix del Pacifico', 'Periferico Sur 7800, Guadalajara, Jal', now() - interval '45 days', now() - interval '20 days'),
        (c_edu,   'Miguel Torres',   'mtorres@colegioalpes.edu.mx','+52 222 600 5000', 'Colegio Alpes', 'Calle 5 de Mayo 300, Puebla, Pue', now() - interval '30 days', now() - interval '5 days'),
        (c_food,  'Lucia Herrera',   'lherrera@sabormex.com',     '+52 81 7000 6000', 'Sabor Mexicano Restaurantes', 'Av. Garza Sada 900, Monterrey, NL', now() - interval '15 days', now() - interval '2 days');

    INSERT INTO "CustomerTags" ("CustomerId","TagId") VALUES
        (c_tech, t_ent), (c_tech, t_vip), (c_hotel, t_ent), (c_farma, t_ent), (c_farma, t_renov),
        (c_logis, t_pyme), (c_edu, t_pyme), (c_food, t_pyme), (c_food, t_vip);

    INSERT INTO "Contacts" ("Id","CustomerId","FirstName","LastName","Email","Phone","Position") VALUES
        (gen_random_uuid(), c_tech,  'Roberto', 'Aguilar', 'raguilar@techsolutions.mx', '+52 81 2000 1000', 'CTO'),
        (gen_random_uuid(), c_tech,  'Paola',   'Vega',    'pvega@techsolutions.mx',    '+52 81 2000 1010', 'Compras'),
        (gen_random_uuid(), c_hotel, 'Claudia', 'Ponce',   'cponce@hotelesmar.com',     '+52 998 300 2000', 'Gerente de Operaciones'),
        (gen_random_uuid(), c_farma, 'Alberto', 'Nunez',   'anunez@farmasalud.mx',      '+52 55 4000 3000', 'Director Comercial'),
        (gen_random_uuid(), c_farma, 'Irene',   'Campos',  'icampos@farmasalud.mx',     '+52 55 4000 3020', 'Jefa de TI'),
        (gen_random_uuid(), c_logis, 'Daniela', 'Ortiz',   'dortiz@logistix.mx',        '+52 33 5000 4000', 'Duena'),
        (gen_random_uuid(), c_edu,   'Miguel',  'Torres',  'mtorres@colegioalpes.edu.mx','+52 222 600 5000', 'Director Administrativo'),
        (gen_random_uuid(), c_food,  'Lucia',   'Herrera', 'lherrera@sabormex.com',     '+52 81 7000 6000', 'Gerente General');

    -- Deals (todas las etapas del pipeline)
    INSERT INTO "Deals" ("Id","Title","CustomerId","Value","Stage","ExpectedCloseDate","AssignedToUserId","CreatedAt") VALUES
        (d1, 'Plataforma de soporte 200 agentes', c_tech,  420000, 'Negotiation', now() + interval '15 days', u_sofia, now() - interval '40 days'),
        (d2, 'Integracion PMS hotelero',          c_hotel, 185000, 'Proposal',    now() + interval '30 days', u_marco, now() - interval '25 days'),
        (d3, 'Renovacion anual de licencias',     c_farma, 260000, 'Won',         now() - interval '5 days',  u_sofia, now() - interval '60 days'),
        (d4, 'Modulo de rutas y entregas',        c_logis,  95000, 'Prospecting', now() + interval '60 days', u_marco, now() - interval '10 days'),
        (d5, 'Portal de admisiones',              c_edu,    72000, 'Lost',        now() - interval '12 days', u_marco, now() - interval '35 days'),
        (d6, 'Programa de lealtad multi-sucursal', c_food, 138000, 'Proposal',    now() + interval '21 days', u_sofia, now() - interval '8 days'),
        (d7, 'Ampliacion a 50 agentes',           c_tech,   90000, 'Prospecting', now() + interval '75 days', u_sofia, now() - interval '2 days');

    -- Leads (todos los estados)
    INSERT INTO "Leads" ("Id","Name","Email","Phone","Source","Status","AssignedToUserId","CreatedAt") VALUES
        (l1, 'Grupo Inmobiliario Sierra', 'contacto@gisierra.mx', '+52 81 8100 1111', 'Web',       'New',       u_sofia, now() - interval '1 days'),
        (l2, 'Clinica Santa Fe',          'admin@clinicasf.mx',   '+52 55 8200 2222', 'Referido',  'Contacted', u_marco, now() - interval '6 days'),
        (l3, 'AutoPartes Leon',           'ventas@autopartesleon.mx', NULL,          'Expo',      'Qualified', u_sofia, now() - interval '14 days'),
        (l4, 'Gimnasios FitZone',         'info@fitzone.mx',      '+52 33 8400 4444', 'LinkedIn',  'Lost',      u_marco, now() - interval '30 days'),
        (l5, 'Sabor Mexicano Restaurantes','lherrera@sabormex.com','+52 81 7000 6000', 'Web',       'Converted', u_sofia, now() - interval '20 days'),
        (l6, 'Despacho Juridico Ruiz',    NULL,                   '+52 442 850 6666', 'Llamada en frio', 'New', NULL,  now() - interval '3 hours');

    -- Actividades (pendientes, vencidas, completadas y canceladas)
    INSERT INTO "Activities" ("Id","Title","Description","Type","Status","DueDate","CustomerId","LeadId","DealId","AssignedToUserId","CreatedAt") VALUES
        (gen_random_uuid(), 'Llamada de negociacion de precio', 'Revisar descuento por volumen solicitado', 'Call', 'Pending', now() + interval '2 days', c_tech, NULL, d1, u_sofia, now() - interval '3 days'),
        (gen_random_uuid(), 'Enviar contrato revisado', 'Incluir clausula de SLA 99.9%', 'Email', 'Pending', now() - interval '1 days', c_tech, NULL, d1, u_sofia, now() - interval '5 days'),
        (gen_random_uuid(), 'Demo con equipo de recepcion', NULL, 'Meeting', 'Pending', now() + interval '6 days', c_hotel, NULL, d2, u_marco, now() - interval '4 days'),
        (gen_random_uuid(), 'Kickoff de renovacion', NULL, 'Meeting', 'Completed', now() - interval '4 days', c_farma, NULL, d3, u_sofia, now() - interval '12 days'),
        (gen_random_uuid(), 'Descubrimiento: flujo de entregas', 'Entender como asignan rutas hoy', 'Call', 'Pending', now() + interval '1 days', c_logis, NULL, d4, u_marco, now() - interval '2 days'),
        (gen_random_uuid(), 'Seguimiento post-perdida', 'Preguntar motivo y dejar puerta abierta', 'Email', 'Cancelled', now() - interval '8 days', c_edu, NULL, d5, u_marco, now() - interval '10 days'),
        (gen_random_uuid(), 'Preparar propuesta de lealtad', NULL, 'Task', 'Pending', now() + interval '3 days', c_food, NULL, d6, u_sofia, now() - interval '1 days'),
        (gen_random_uuid(), 'Primer contacto', NULL, 'Call', 'Pending', now(), NULL, l1, NULL, u_sofia, now() - interval '1 days'),
        (gen_random_uuid(), 'Enviar brochure', NULL, 'Email', 'Completed', now() - interval '4 days', NULL, l2, NULL, u_marco, now() - interval '6 days'),
        (gen_random_uuid(), 'Reunion de calificacion', 'Validar presupuesto y tiempos', 'Meeting', 'Pending', now() + interval '4 days', NULL, l3, NULL, u_sofia, now() - interval '2 days');

    -- Notas (texto realista para probar lead-score / next-activity del AI Gateway)
    INSERT INTO "Notes" ("Id","Content","CustomerId","LeadId","DealId","CreatedByUserId","CreatedAt") VALUES
        (gen_random_uuid(), 'Roberto confirmo presupuesto aprobado para Q1. Pide 8% de descuento si firmamos este mes.', c_tech, NULL, d1, u_sofia, now() - interval '3 days'),
        (gen_random_uuid(), 'Legal de Tech Solutions esta revisando el contrato; esperan respuesta en una semana.', c_tech, NULL, d1, u_sofia, now() - interval '1 days'),
        (gen_random_uuid(), 'Claudia quiere ver la integracion con su PMS Opera antes de decidir. Compiten con otro proveedor.', c_hotel, NULL, d2, u_marco, now() - interval '4 days'),
        (gen_random_uuid(), 'Renovacion firmada por 12 meses. Interes en modulo de analitica para el siguiente ano.', c_farma, NULL, d3, u_sofia, now() - interval '5 days'),
        (gen_random_uuid(), 'Daniela comenta que hoy asignan rutas en Excel y pierden 2 horas diarias.', c_logis, NULL, d4, u_marco, now() - interval '2 days'),
        (gen_random_uuid(), 'Se fueron con una solucion mas barata. Podrian reconsiderar en el siguiente ciclo escolar.', c_edu, NULL, d5, u_marco, now() - interval '12 days'),
        (gen_random_uuid(), 'Lleno el formulario web pidiendo informacion para 3 desarrollos inmobiliarios. No ha contestado correo.', NULL, l1, NULL, u_sofia, now() - interval '20 hours'),
        (gen_random_uuid(), 'Muy interesados, tienen 120 empleados y presupuesto asignado. Quieren implementar antes de marzo.', NULL, l3, NULL, u_sofia, now() - interval '2 days'),
        (gen_random_uuid(), 'Dijeron que por ahora no es prioridad, quiza el proximo ano.', NULL, l4, NULL, u_marco, now() - interval '25 days');

    RAISE NOTICE 'Demo creada: 3 usuarios, 6 clientes, 7 deals, 6 leads, 10 actividades, 9 notas.';
END
$seed$;
