/* ============================================================
   LegalTech - Datos semilla (seed)
   Inserta lo minimo para operar (Admin en uso) y varios
   registros de ejemplo en Abogado, Auditor, Cliente,
   Investigador, Juez y Secretario.

   Es IDEMPOTENTE: cada fila solo se inserta si su
   identificacion (o usuario, para Admin) no existe aun,
   por lo que se puede ejecutar varias veces sin duplicar.
   Datos con formato Colombia: cedula 6-10 digitos,
   celular de 10 digitos que empieza por 3.
   ============================================================ */
USE [LegalTech];
GO
SET NOCOUNT ON;
GO

/* ---------- Admin minimo (el que ya se esta usando) ----------
   Solo se crea si no existe. No se modifica el admin actual.
   Usuario: admin  /  Contrasena: Admin123! */
IF NOT EXISTS (SELECT 1 FROM dbo.Admin WHERE NombreUsuario = 'admin')
BEGIN
    INSERT INTO dbo.Admin (Nombres, Apellidos, Identificacion, Email, NombreUsuario, ContrasenaHash)
    VALUES (N'Administrador', N'Sistema', N'0000000000', N'admin@legaltech.local', N'admin',
            N'100000.nzrJpAXTbV+6QNoIJqcjfw==.b+bxp+y7Zq7nCi6MuXlAgFdkq3U+MgL7zejfcMb5kNE=');
END
GO

/* ---------- Abogado ---------- */
INSERT INTO dbo.Abogado (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, NumeroColegiado, Especialidad, AniosExperiencia)
SELECT v.Nombres, v.Apellidos, v.Identificacion, v.Email, v.Telefono, v.Direccion, v.FechaNacimiento, v.NumeroColegiado, v.Especialidad, v.AniosExperiencia
FROM (VALUES
    (N'Carlos', N'Rodriguez', N'1012345678', N'carlos.rodriguez@legaltech.co', N'3001234567', N'Calle 12 #4-56, Bogota',  '1985-03-12', N'ABG-1001', N'Penal',          12),
    (N'Laura',  N'Martinez',  N'1023456789', N'laura.martinez@legaltech.co',  N'3012345678', N'Carrera 7 #45-10, Bogota', '1990-07-22', N'ABG-1002', N'Civil',           8),
    (N'Andres', N'Gomez',     N'1034567890', N'andres.gomez@legaltech.co',    N'3023456789', N'Av 68 #20-30, Bogota',     '1982-11-05', N'ABG-1003', N'Laboral',        15),
    (N'Diana',  N'Lopez',     N'1045678901', N'diana.lopez@legaltech.co',     N'3034567890', N'Calle 80 #15-22, Medellin','1988-01-30', N'ABG-1004', N'Mercantil',      10),
    (N'Felipe', N'Ramirez',   N'1056789012', N'felipe.ramirez@legaltech.co',  N'3045678901', N'Carrera 50 #10-15, Cali',  '1979-06-18', N'ABG-1005', N'Familia',        20),
    (N'Paula',  N'Herrera',   N'1067890123', N'paula.herrera@legaltech.co',   N'3056789012', N'Calle 100 #11-60, Bogota', '1993-09-14', N'ABG-1006', N'Administrativo',  5)
) AS v(Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, NumeroColegiado, Especialidad, AniosExperiencia)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Abogado a WHERE a.Identificacion = v.Identificacion);
GO

/* ---------- Cliente (Natural / Juridica) ---------- */
INSERT INTO dbo.Cliente (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, TipoCliente, RazonSocial, Ocupacion)
SELECT v.Nombres, v.Apellidos, v.Identificacion, v.Email, v.Telefono, v.Direccion, v.FechaNacimiento, v.TipoCliente, v.RazonSocial, v.Ocupacion
FROM (VALUES
    (N'Juan',    N'Perez',  N'1078901234', N'juan.perez@correo.co',         N'3061234567', N'Calle 5 #6-7, Bogota',        '1975-04-10', N'Natural',  CAST(NULL AS NVARCHAR(150)), N'Comerciante'),
    (N'Mariana', N'Castro', N'1089012345', N'mariana.castro@correo.co',     N'3071234567', N'Carrera 9 #8-20, Medellin',   '1992-12-01', N'Natural',  NULL,                        N'Ingeniera'),
    (N'Roberto', N'Nino',   N'9001234561', N'contacto@inversionesabc.co',   N'3081234560', N'Av El Dorado #68-90, Bogota', '1970-02-15', N'Juridica', N'Inversiones ABC SAS',      N'Representante legal'),
    (N'Sofia',   N'Vargas', N'1090123456', N'sofia.vargas@correo.co',       N'3091234567', N'Calle 30 #40-50, Cali',       '1986-08-25', N'Natural',  NULL,                        N'Docente'),
    (N'Camilo',  N'Ortiz',  N'1101234567', N'camilo.ortiz@correo.co',       N'3101234567', N'Carrera 15 #93-40, Bogota',   '1995-05-19', N'Natural',  NULL,                        N'Estudiante'),
    (N'Diana',   N'Moreno', N'1112345678', N'construredes@correo.co',       N'3111234567', N'Calle 22 #5-30, Barranquilla','1980-10-08', N'Juridica', N'Construredes Ltda',        N'Gerente')
) AS v(Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, TipoCliente, RazonSocial, Ocupacion)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Cliente c WHERE c.Identificacion = v.Identificacion);
GO

/* ---------- Juez ---------- */
INSERT INTO dbo.Juez (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, MatriculaJudicial, Juzgado, Categoria, Especialidad)
SELECT v.Nombres, v.Apellidos, v.Identificacion, v.Email, v.Telefono, v.Direccion, v.FechaNacimiento, v.MatriculaJudicial, v.Juzgado, v.Categoria, v.Especialidad
FROM (VALUES
    (N'Gloria',   N'Sanchez', N'2012345678', N'gloria.sanchez@rama.gov.co',  N'3201234567', N'Bogota',       '1968-03-03', N'JUD-2001', N'Juzgado 1 Penal del Circuito', N'Magistrada',       N'Penal'),
    (N'Hernando', N'Diaz',    N'2023456789', N'hernando.diaz@rama.gov.co',   N'3211234567', N'Medellin',     '1972-07-09', N'JUD-2002', N'Juzgado 5 Civil Municipal',    N'Juez de Circuito', N'Civil'),
    (N'Patricia', N'Leon',    N'2034567890', N'patricia.leon@rama.gov.co',   N'3221234567', N'Cali',         '1965-12-20', N'JUD-2003', N'Juzgado 2 Laboral',            N'Magistrada',       N'Laboral'),
    (N'Ricardo',  N'Mejia',   N'2045678901', N'ricardo.mejia@rama.gov.co',   N'3231234567', N'Bogota',       '1970-09-11', N'JUD-2004', N'Juzgado 3 de Familia',         N'Juez Municipal',   N'Familia'),
    (N'Claudia',  N'Rios',    N'2056789012', N'claudia.rios@rama.gov.co',    N'3241234567', N'Bucaramanga',  '1978-04-27', N'JUD-2005', N'Juzgado 4 Administrativo',     N'Juez de Circuito', N'Administrativo'),
    (N'Oscar',    N'Pena',    N'2067890123', N'oscar.pena@rama.gov.co',      N'3251234567', N'Barranquilla', '1969-01-15', N'JUD-2006', N'Juzgado 6 Penal',              N'Magistrado',       N'Penal')
) AS v(Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, MatriculaJudicial, Juzgado, Categoria, Especialidad)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Juez j WHERE j.Identificacion = v.Identificacion);
GO

/* ---------- Secretario ---------- */
INSERT INTO dbo.Secretario (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, NumeroEmpleado, Departamento)
SELECT v.Nombres, v.Apellidos, v.Identificacion, v.Email, v.Telefono, v.Direccion, v.FechaNacimiento, v.NumeroEmpleado, v.Departamento
FROM (VALUES
    (N'Marta',   N'Gil',     N'3012345678', N'marta.gil@legaltech.co',     N'3261234567', N'Bogota',   '1990-02-14', N'SEC-3001', N'Juzgado Penal'),
    (N'Luis',    N'Torres',  N'3023456789', N'luis.torres@legaltech.co',   N'3271234567', N'Medellin', '1988-06-30', N'SEC-3002', N'Juzgado Civil'),
    (N'Ana',     N'Beltran', N'3034567890', N'ana.beltran@legaltech.co',   N'3281234567', N'Cali',     '1995-11-22', N'SEC-3003', N'Secretaria General'),
    (N'Jorge',   N'Cardona', N'3045678901', N'jorge.cardona@legaltech.co', N'3291234567', N'Bogota',   '1985-08-17', N'SEC-3004', N'Juzgado Laboral'),
    (N'Natalia', N'Ruiz',    N'3056789012', N'natalia.ruiz@legaltech.co',  N'3301234567', N'Pereira',  '1992-03-09', N'SEC-3005', N'Archivo'),
    (N'David',   N'Soto',    N'3067890123', N'david.soto@legaltech.co',    N'3311234567', N'Bogota',   '1991-07-12', N'SEC-3006', N'Juzgado de Familia')
) AS v(Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, NumeroEmpleado, Departamento)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Secretario s WHERE s.Identificacion = v.Identificacion);
GO

/* ---------- Investigador ---------- */
INSERT INTO dbo.Investigador (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, NumeroLicencia, AreaEspecializacion, Organismo)
SELECT v.Nombres, v.Apellidos, v.Identificacion, v.Email, v.Telefono, v.Direccion, v.FechaNacimiento, v.NumeroLicencia, v.AreaEspecializacion, v.Organismo
FROM (VALUES
    (N'Sergio',   N'Romero',  N'4012345678', N'sergio.romero@invest.co',    N'3321234567', N'Bogota',       '1983-05-02', N'INV-4001', N'Criminalistica',      N'Fiscalia General'),
    (N'Carolina', N'Mesa',    N'4023456789', N'carolina.mesa@invest.co',    N'3331234567', N'Medellin',     '1987-09-18', N'INV-4002', N'Informatica forense', N'CTI'),
    (N'Mauricio', N'Castano', N'4034567890', N'mauricio.castano@invest.co', N'3341234567', N'Cali',         '1980-12-12', N'INV-4003', N'Financiera',          N'Contraloria'),
    (N'Adriana',  N'Pardo',   N'4045678901', N'adriana.pardo@invest.co',    N'3351234567', N'Bogota',       '1990-04-04', N'INV-4004', N'Documentologia',      N'Fiscalia General'),
    (N'Esteban',  N'Lara',    N'4056789012', N'esteban.lara@invest.co',     N'3361234567', N'Barranquilla', '1985-08-29', N'INV-4005', N'Balistica',           N'Policia Nacional'),
    (N'Lina',     N'Fonseca', N'4067890123', N'lina.fonseca@invest.co',     N'3371234567', N'Bogota',       '1993-01-21', N'INV-4006', N'Contable',            N'Fiscalia General')
) AS v(Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, NumeroLicencia, AreaEspecializacion, Organismo)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Investigador i WHERE i.Identificacion = v.Identificacion);
GO

/* ---------- Auditor ---------- */
INSERT INTO dbo.Auditor (Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, NumeroCertificacion, TipoAuditoria, Entidad)
SELECT v.Nombres, v.Apellidos, v.Identificacion, v.Email, v.Telefono, v.Direccion, v.FechaNacimiento, v.NumeroCertificacion, v.TipoAuditoria, v.Entidad
FROM (VALUES
    (N'Fernando', N'Acosta',  N'5012345678', N'fernando.acosta@audit.co',  N'3381234567', N'Bogota',       '1975-06-15', N'AUD-5001', N'Financiera',   N'Deloitte'),
    (N'Monica',   N'Salazar', N'5023456789', N'monica.salazar@audit.co',   N'3391234567', N'Medellin',     '1982-10-10', N'AUD-5002', N'Cumplimiento', N'KPMG'),
    (N'Raul',     N'Jimenez', N'5034567890', N'raul.jimenez@audit.co',     N'3401234567', N'Cali',         '1978-02-28', N'AUD-5003', N'Legal',        N'PwC'),
    (N'Tatiana',  N'Cruz',    N'5045678901', N'tatiana.cruz@audit.co',     N'3411234567', N'Bogota',       '1986-11-19', N'AUD-5004', N'Interna',      N'EY'),
    (N'Gabriel',  N'Nino',    N'5056789012', N'gabriel.nino@audit.co',     N'3421234567', N'Bucaramanga',  '1972-07-07', N'AUD-5005', N'Tributaria',   N'BDO'),
    (N'Valeria',  N'Mora',    N'5067890123', N'valeria.mora@audit.co',     N'3431234567', N'Bogota',       '1990-03-25', N'AUD-5006', N'Operativa',    N'Crowe')
) AS v(Nombres, Apellidos, Identificacion, Email, Telefono, Direccion, FechaNacimiento, NumeroCertificacion, TipoAuditoria, Entidad)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Auditor a WHERE a.Identificacion = v.Identificacion);
GO

PRINT 'Datos semilla insertados correctamente.';
GO
