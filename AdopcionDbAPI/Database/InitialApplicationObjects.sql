-- SQL_INLINE_TABLE_VALUED_FUNCTION: fn_AdoptionHistoryByAdopter
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   FUNCTION dbo.fn_AdoptionHistoryByAdopter (@adopterId INT)
RETURNS TABLE
AS
RETURN
(
    SELECT
        ar.id AS requestId,
        p.name AS petName,
        rs.name AS requestStatus,
        ar.message,
        ar.createdAt,
        ar.updatedAt
    FROM dbo.AdoptionRequests ar
    INNER JOIN dbo.Pets p ON p.id = ar.petId
    INNER JOIN dbo.RequestStatuses rs ON rs.id = ar.statusId
    WHERE ar.adopterId = @adopterId
);

GO

-- SQL_SCALAR_FUNCTION: fn_CalculatePetAge
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =========================================================
   FUNCIONES
   ========================================================= */
CREATE   FUNCTION dbo.fn_CalculatePetAge (@birthDate DATE)
RETURNS INT
AS
BEGIN
    DECLARE @age INT;

    IF @birthDate IS NULL
        RETURN NULL;

    SET @age = DATEDIFF(YEAR, @birthDate, CAST(GETDATE() AS DATE));

    IF DATEADD(YEAR, @age, @birthDate) > CAST(GETDATE() AS DATE)
        SET @age = @age - 1;

    RETURN @age;
END;

GO

-- SQL_SCALAR_FUNCTION: fn_IsPetAvailable
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   FUNCTION dbo.fn_IsPetAvailable (@petId INT)
RETURNS BIT
AS
BEGIN
    DECLARE @result BIT = 0;

    IF EXISTS (
        SELECT 1
        FROM dbo.Pets p
        INNER JOIN dbo.PetStatuses ps ON ps.id = p.statusId
        WHERE p.id = @petId
          AND ps.name = N'Disponible'
    )
        SET @result = 1;

    RETURN @result;
END;

GO

-- SQL_INLINE_TABLE_VALUED_FUNCTION: fn_PetsBySpecies
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   FUNCTION dbo.fn_PetsBySpecies (@speciesId INT)
RETURNS TABLE
AS
RETURN
(
    SELECT
        p.id,
        p.name AS petName,
        s.name AS speciesName,
        b.name AS breedName,
        sz.name AS sizeName,
        ps.name AS statusName,
        dbo.fn_CalculatePetAge(p.birthDate) AS ageCalculated,
        p.gender
    FROM dbo.Pets p
    INNER JOIN dbo.Species s ON s.id = p.speciesId
    LEFT JOIN dbo.Breeds b ON b.id = p.breedId
    INNER JOIN dbo.Sizes sz ON sz.id = p.sizeId
    INNER JOIN dbo.PetStatuses ps ON ps.id = p.statusId
    WHERE p.speciesId = @speciesId
);

GO

-- VIEW: vw_AdoptersProfile
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   VIEW dbo.vw_AdoptersProfile
AS
SELECT
    a.id AS adopterId,
    u.id AS userId,
    u.name AS adopterName,
    u.email,
    a.phone,
    a.address,
    a.city,
    a.housingType,
    a.hasOtherPets,
    COUNT(ar.id) AS totalRequests,
    SUM(CASE WHEN rs.name = N'Pendiente' THEN 1 ELSE 0 END) AS pendingRequests,
    SUM(CASE WHEN rs.name = N'Aprobada' THEN 1 ELSE 0 END) AS approvedRequests,
    SUM(CASE WHEN rs.name = N'Rechazada' THEN 1 ELSE 0 END) AS rejectedRequests,
    a.createdAt,
    a.updatedAt
FROM dbo.Adopters a
INNER JOIN dbo.Users u ON u.id = a.userId
LEFT JOIN dbo.AdoptionRequests ar ON ar.adopterId = a.id
LEFT JOIN dbo.RequestStatuses rs ON rs.id = ar.statusId
GROUP BY
    a.id, u.id, u.name, u.email, a.phone, a.address, a.city,
    a.housingType, a.hasOtherPets, a.createdAt, a.updatedAt;

GO

-- VIEW: vw_AdoptionRequestDetails
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   VIEW dbo.vw_AdoptionRequestDetails
AS
SELECT
    ar.id AS requestId,
    a.id AS adopterId,
    u.name AS adopterName,
    u.email AS adopterEmail,
    a.phone,
    a.city,
    a.housingType,
    p.id AS petId,
    p.name AS petName,
    s.name AS speciesName,
    b.name AS breedName,
    rs.name AS requestStatus,
    ar.message,
    ar.createdAt,
    ar.updatedAt,
    ar.reviewedByUserId,
    reviewer.name AS reviewedByUserName,
    ar.reviewedAt,
    ar.decisionNotes
FROM dbo.AdoptionRequests ar
INNER JOIN dbo.Adopters a ON a.id = ar.adopterId
INNER JOIN dbo.Users u ON u.id = a.userId
INNER JOIN dbo.Pets p ON p.id = ar.petId
INNER JOIN dbo.Species s ON s.id = p.speciesId
LEFT JOIN dbo.Breeds b ON b.id = p.breedId
INNER JOIN dbo.RequestStatuses rs ON rs.id = ar.statusId
LEFT JOIN dbo.Users reviewer ON reviewer.id = ar.reviewedByUserId;

GO

-- VIEW: vw_AvailablePets
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   VIEW dbo.vw_AvailablePets
AS
SELECT
    p.id,
    p.name AS petName,
    s.name AS speciesName,
    b.name AS breedName,
    sz.name AS sizeName,
    ps.name AS statusName,
    dbo.fn_CalculatePetAge(p.birthDate) AS ageCalculated,
    p.birthDate,
    p.gender,
    p.description,
    p.isVaccinated,
    p.isSterilized,
    p.isDewormed,
    p.medicalNotes,
    p.rescuedAt,
    p.createdAt,
    p.updatedAt,
    publisher.name AS publisherName,
    CASE WHEN EXISTS (
        SELECT 1 FROM dbo.PetImages pi WHERE pi.petId = p.id AND pi.isPrimary = 1
    ) THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS hasPrimaryImage
FROM dbo.Pets p
INNER JOIN dbo.Species s ON s.id = p.speciesId
LEFT JOIN dbo.Breeds b ON b.id = p.breedId
INNER JOIN dbo.Sizes sz ON sz.id = p.sizeId
INNER JOIN dbo.PetStatuses ps ON ps.id = p.statusId
LEFT JOIN dbo.Users publisher ON publisher.id = p.publisherUserId
WHERE ps.name = N'Disponible';

GO

-- VIEW: vw_ExecutiveAdoptionReport
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   VIEW dbo.vw_ExecutiveAdoptionReport
AS
SELECT
    s.name AS speciesName,
    ps.name AS petStatus,
    COUNT(DISTINCT p.id) AS totalPets,
    COUNT(DISTINCT ar.id) AS totalRequests,
    SUM(CASE WHEN rs.name = N'Aprobada' THEN 1 ELSE 0 END) AS approvedRequests,
    SUM(CASE WHEN rs.name = N'Pendiente' THEN 1 ELSE 0 END) AS pendingRequests,
    SUM(CASE WHEN rs.name = N'Rechazada' THEN 1 ELSE 0 END) AS rejectedRequests,
    CAST(
        CASE
            WHEN COUNT(DISTINCT ar.id) = 0 THEN 0
            ELSE (SUM(CASE WHEN rs.name = N'Aprobada' THEN 1 ELSE 0 END) * 100.0) / COUNT(DISTINCT ar.id)
        END AS DECIMAL(10,2)
    ) AS approvalRatePercent
FROM dbo.Pets p
INNER JOIN dbo.Species s ON s.id = p.speciesId
INNER JOIN dbo.PetStatuses ps ON ps.id = p.statusId
LEFT JOIN dbo.AdoptionRequests ar ON ar.petId = p.id
LEFT JOIN dbo.RequestStatuses rs ON rs.id = ar.statusId
GROUP BY s.name, ps.name;

GO

-- VIEW: vw_PetReviewSummary
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   VIEW dbo.vw_PetReviewSummary
AS
SELECT
    p.id AS petId,
    p.name AS petName,
    s.name AS speciesName,
    COUNT(r.id) AS totalReviews,
    CAST(AVG(CAST(r.rating AS DECIMAL(10,2))) AS DECIMAL(10,2)) AS averageRating,
    MIN(r.rating) AS minRating,
    MAX(r.rating) AS maxRating
FROM dbo.Pets p
INNER JOIN dbo.Species s ON s.id = p.speciesId
LEFT JOIN dbo.Reviews r ON r.petId = p.id
GROUP BY p.id, p.name, s.name;

GO

-- VIEW: vw_PublisherRequestDetails
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   VIEW dbo.vw_PublisherRequestDetails
AS
SELECT
    pr.id AS publisherRequestId,
    u.id AS userId,
    u.name AS applicantName,
    u.email AS applicantEmail,
    pr.status,
    pr.requestedAt,
    pr.reviewedAt,
    reviewer.name AS reviewedByUserName,
    pr.decisionNotes,
    pr.identificationImageContentType
FROM dbo.PublisherRequests pr
INNER JOIN dbo.Users u ON u.id = pr.userId
LEFT JOIN dbo.Users reviewer ON reviewer.id = pr.reviewedByUserId;

GO

-- VIEW: vw_RecommendationsInbox
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   VIEW dbo.vw_RecommendationsInbox
AS
SELECT
    r.id AS recommendationId,
    COALESCE(u.name, r.name) AS senderName,
    COALESCE(u.email, r.email) AS senderEmail,
    r.message,
    r.status,
    r.adminNotes,
    r.createdAt,
    r.reviewedAt
FROM dbo.Recommendations r
LEFT JOIN dbo.Users u ON u.id = r.userId;

GO

-- SQL_STORED_PROCEDURE: usp_DeleteAdoptionRequest
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE dbo.usp_DeleteAdoptionRequest
    @requestId INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.AdoptionRequests WHERE id = @requestId)
            THROW 50040, 'La solicitud no existe.', 1;

        DELETE FROM dbo.AdoptionRequests WHERE id = @requestId;
        SELECT 'Solicitud eliminada correctamente.' AS result;
    END TRY
    BEGIN CATCH
        SELECT ERROR_NUMBER() AS errorNumber, ERROR_MESSAGE() AS errorMessage;
    END CATCH
END;

GO

-- SQL_STORED_PROCEDURE: usp_GenerateAdoptionReport
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE dbo.usp_GenerateAdoptionReport
    @startDate DATE = NULL,
    @endDate DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @startDate IS NOT NULL AND @endDate IS NOT NULL AND @startDate > @endDate
            THROW 50050, 'La fecha inicial no puede ser mayor que la fecha final.', 1;

        SELECT
            rs.name AS requestStatus,
            s.name AS speciesName,
            COUNT(ar.id) AS totalRequests,
            MIN(ar.createdAt) AS firstRequestDate,
            MAX(ar.createdAt) AS lastRequestDate
        FROM dbo.AdoptionRequests ar
        INNER JOIN dbo.RequestStatuses rs ON rs.id = ar.statusId
        INNER JOIN dbo.Pets p ON p.id = ar.petId
        INNER JOIN dbo.Species s ON s.id = p.speciesId
        WHERE (@startDate IS NULL OR CAST(ar.createdAt AS DATE) >= @startDate)
          AND (@endDate IS NULL OR CAST(ar.createdAt AS DATE) <= @endDate)
        GROUP BY rs.name, s.name
        ORDER BY rs.name, s.name;
    END TRY
    BEGIN CATCH
        SELECT ERROR_NUMBER() AS errorNumber, ERROR_MESSAGE() AS errorMessage;
    END CATCH
END;

GO

-- SQL_STORED_PROCEDURE: usp_RegisterAdopter
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE dbo.usp_RegisterAdopter
    @userId INT,
    @phone NVARCHAR(30) = NULL,
    @address NVARCHAR(255) = NULL,
    @city NVARCHAR(100) = NULL,
    @housingType NVARCHAR(50) = NULL,
    @hasOtherPets BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE id = @userId)
            THROW 50001, 'El usuario no existe.', 1;

        IF EXISTS (SELECT 1 FROM dbo.Adopters WHERE userId = @userId)
            THROW 50002, 'Este usuario ya esta registrado como adoptante.', 1;

        IF @housingType IS NOT NULL AND @housingType NOT IN (N'casa', N'apartamento', N'otro')
            THROW 50003, 'Tipo de vivienda invalido.', 1;

        INSERT INTO dbo.Adopters (userId, phone, address, city, housingType, hasOtherPets)
        VALUES (@userId, @phone, @address, @city, @housingType, @hasOtherPets);

        SELECT SCOPE_IDENTITY() AS newAdopterId;
    END TRY
    BEGIN CATCH
        SELECT ERROR_NUMBER() AS errorNumber, ERROR_MESSAGE() AS errorMessage;
    END CATCH
END;

GO

-- SQL_STORED_PROCEDURE: usp_RegisterAdoptionRequest
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE dbo.usp_RegisterAdoptionRequest
    @adopterId INT,
    @petId INT,
    @message NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Adopters WHERE id = @adopterId)
            THROW 50020, 'El adoptante no existe.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.Pets WHERE id = @petId)
            THROW 50021, 'La mascota no existe.', 1;

        IF dbo.fn_IsPetAvailable(@petId) = 0
            THROW 50022, 'La mascota no esta disponible.', 1;

        IF EXISTS (
            SELECT 1
            FROM dbo.AdoptionRequests ar
            INNER JOIN dbo.RequestStatuses rs ON rs.id = ar.statusId
            WHERE ar.adopterId = @adopterId
              AND ar.petId = @petId
              AND rs.name = N'Pendiente'
        )
            THROW 50023, 'Ya existe una solicitud pendiente para esta mascota y adoptante.', 1;

        DECLARE @pendingStatusId INT = (SELECT id FROM dbo.RequestStatuses WHERE name = N'Pendiente');

        INSERT INTO dbo.AdoptionRequests (adopterId, petId, statusId, message)
        VALUES (@adopterId, @petId, @pendingStatusId, @message);

        SELECT SCOPE_IDENTITY() AS newRequestId;
    END TRY
    BEGIN CATCH
        SELECT ERROR_NUMBER() AS errorNumber, ERROR_MESSAGE() AS errorMessage;
    END CATCH
END;

GO

-- SQL_STORED_PROCEDURE: usp_RegisterPet
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE dbo.usp_RegisterPet
    @speciesId INT,
    @breedId INT = NULL,
    @sizeId INT,
    @statusId INT = 1,
    @name NVARCHAR(100),
    @birthDate DATE = NULL,
    @gender NVARCHAR(20) = NULL,
    @description NVARCHAR(MAX) = NULL,
    @isVaccinated BIT = 0,
    @isSterilized BIT = 0,
    @isDewormed BIT = 0,
    @medicalNotes NVARCHAR(1000) = NULL,
    @rescuedAt DATE = NULL,
    @publisherUserId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @name IS NULL OR LTRIM(RTRIM(@name)) = N''
            THROW 50009, 'El nombre de la mascota es obligatorio.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.Species WHERE id = @speciesId)
            THROW 50010, 'La especie no existe.', 1;

        IF @breedId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Breeds WHERE id = @breedId AND speciesId = @speciesId)
            THROW 50011, 'La raza no existe o no pertenece a la especie indicada.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.Sizes WHERE id = @sizeId)
            THROW 50012, 'El tamaño no existe.', 1;

        IF NOT EXISTS (SELECT 1 FROM dbo.PetStatuses WHERE id = @statusId)
            THROW 50013, 'El estado de mascota no existe.', 1;

        IF @gender IS NOT NULL AND @gender NOT IN (N'macho', N'hembra')
            THROW 50014, 'Genero invalido.', 1;

        IF @publisherUserId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Users WHERE id = @publisherUserId)
            THROW 50015, 'El usuario publicador no existe.', 1;

        INSERT INTO dbo.Pets
            (speciesId, breedId, sizeId, statusId, name, birthDate, gender, description,
             isVaccinated, isSterilized, isDewormed, medicalNotes, rescuedAt, publisherUserId)
        VALUES
            (@speciesId, @breedId, @sizeId, @statusId, @name, @birthDate, @gender, @description,
             @isVaccinated, @isSterilized, @isDewormed, @medicalNotes, @rescuedAt, @publisherUserId);

        SELECT SCOPE_IDENTITY() AS newPetId;
    END TRY
    BEGIN CATCH
        SELECT ERROR_NUMBER() AS errorNumber, ERROR_MESSAGE() AS errorMessage;
    END CATCH
END;

GO

-- SQL_STORED_PROCEDURE: usp_UpdatePetInfo
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE dbo.usp_UpdatePetInfo
    @petId INT,
    @sizeId INT = NULL,
    @statusId INT = NULL,
    @breedId INT = NULL,
    @birthDate DATE = NULL,
    @gender NVARCHAR(20) = NULL,
    @description NVARCHAR(MAX) = NULL,
    @isVaccinated BIT = NULL,
    @isSterilized BIT = NULL,
    @isDewormed BIT = NULL,
    @medicalNotes NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.Pets WHERE id = @petId)
            THROW 50030, 'La mascota no existe.', 1;

        IF @sizeId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Sizes WHERE id = @sizeId)
            THROW 50031, 'El tamaño no existe.', 1;

        IF @statusId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.PetStatuses WHERE id = @statusId)
            THROW 50032, 'El estado no existe.', 1;

        IF @gender IS NOT NULL AND @gender NOT IN (N'macho', N'hembra')
            THROW 50033, 'Genero invalido.', 1;

        IF @breedId IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Breeds WHERE id = @breedId)
            THROW 50034, 'La raza no existe.', 1;

        UPDATE dbo.Pets
        SET sizeId = COALESCE(@sizeId, sizeId),
            statusId = COALESCE(@statusId, statusId),
            breedId = COALESCE(@breedId, breedId),
            birthDate = COALESCE(@birthDate, birthDate),
            gender = COALESCE(@gender, gender),
            description = COALESCE(@description, description),
            isVaccinated = COALESCE(@isVaccinated, isVaccinated),
            isSterilized = COALESCE(@isSterilized, isSterilized),
            isDewormed = COALESCE(@isDewormed, isDewormed),
            medicalNotes = COALESCE(@medicalNotes, medicalNotes),
            updatedAt = SYSUTCDATETIME()
        WHERE id = @petId;

        SELECT 'Mascota actualizada correctamente.' AS result;
    END TRY
    BEGIN CATCH
        SELECT ERROR_NUMBER() AS errorNumber, ERROR_MESSAGE() AS errorMessage;
    END CATCH
END;

GO

-- SQL_TRIGGER: trg_AdoptionRequests_Audit_Delete
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   TRIGGER dbo.trg_AdoptionRequests_Audit_Delete
ON dbo.AdoptionRequests
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.AuditLogs (tableName, actionName, recordId, details)
    SELECT N'AdoptionRequests', N'DELETE', d.id, CONCAT(N'Solicitud eliminada para petId=', d.petId, N', adopterId=', d.adopterId)
    FROM deleted d;
END;

GO

-- SQL_TRIGGER: trg_AdoptionRequests_AutoPetStatus
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   TRIGGER dbo.trg_AdoptionRequests_AutoPetStatus
ON dbo.AdoptionRequests
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF TRIGGER_NESTLEVEL() > 1 RETURN;

    DECLARE @pendingStatusId INT = (
        SELECT id FROM dbo.RequestStatuses WHERE name = N'Pendiente'
    );

    DECLARE @approvedStatusId INT = (
        SELECT id FROM dbo.RequestStatuses WHERE name = N'Aprobada'
    );

    DECLARE @rejectedStatusId INT = (
        SELECT id FROM dbo.RequestStatuses WHERE name = N'Rechazada'
    );

    DECLARE @adoptedPetStatusId INT = (
        SELECT id FROM dbo.PetStatuses WHERE name = N'Adoptado'
    );

    IF @pendingStatusId IS NULL
       OR @approvedStatusId IS NULL
       OR @rejectedStatusId IS NULL
       OR @adoptedPetStatusId IS NULL
    BEGIN
        RAISERROR('Missing required status values.', 16, 1);
        RETURN;
    END;

    -- Cambia la mascota a Adoptada cuando una solicitud es aprobada
    UPDATE p
    SET
        p.statusId = @adoptedPetStatusId,
        p.updatedAt = SYSUTCDATETIME()
    FROM dbo.Pets p
    INNER JOIN inserted i ON i.petId = p.id
    WHERE i.statusId = @approvedStatusId;

    -- Rechaza solo las demás solicitudes pendientes de esa misma mascota
    UPDATE ar
    SET
        ar.statusId = @rejectedStatusId,
        ar.updatedAt = SYSUTCDATETIME(),
        ar.reviewedByUserId = i.reviewedByUserId,
        ar.reviewedAt = ISNULL(i.reviewedAt, SYSUTCDATETIME()),
        ar.decisionNotes = N'Solicitud rechazada automáticamente porque otra solicitud para esta mascota fue aprobada.'
    FROM dbo.AdoptionRequests ar
    INNER JOIN inserted i ON i.petId = ar.petId
    WHERE i.statusId = @approvedStatusId
      AND ar.id <> i.id
      AND ar.statusId = @pendingStatusId;
END;

GO

-- SQL_TRIGGER: trg_Audit_AdoptionRequests_Delete
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   TRIGGER dbo.trg_Audit_AdoptionRequests_Delete
ON dbo.AdoptionRequests
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.AuditLogs (tableName, actionName, recordId, userName, actionDate, details)
    SELECT
        N'AdoptionRequests',
        N'DELETE',
        d.id,
        SUSER_SNAME(),
        SYSDATETIME(),
        CONCAT(N'Solicitud eliminada. AdoptanteId=', d.adopterId, N', MascotaId=', d.petId, N', EstadoId=', d.statusId)
    FROM deleted d;
END;

GO

-- SQL_TRIGGER: trg_Audit_Users_Insert
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   TRIGGER dbo.trg_Audit_Users_Insert
ON dbo.Users
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.AuditLogs (tableName, actionName, recordId, userName, actionDate, details)
    SELECT
        N'Users',
        N'INSERT',
        i.id,
        SUSER_SNAME(),
        SYSDATETIME(),
        CONCAT(N'Usuario creado: ', i.name, N' / ', i.email)
    FROM inserted i;
END;

GO
-- SQL_TRIGGER: trg_Control_AdoptionApproval
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   TRIGGER dbo.trg_Control_AdoptionApproval
ON dbo.AdoptionRequests
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @approvedRequestStatusId INT = (SELECT id FROM dbo.RequestStatuses WHERE name = N'Aprobada');
    DECLARE @pendingRequestStatusId INT = (SELECT id FROM dbo.RequestStatuses WHERE name = N'Pendiente');
    DECLARE @rejectedRequestStatusId INT = (SELECT id FROM dbo.RequestStatuses WHERE name = N'Rechazada');
    DECLARE @adoptedPetStatusId INT = (SELECT id FROM dbo.PetStatuses WHERE name = N'Adoptado');

    IF @approvedRequestStatusId IS NULL OR @pendingRequestStatusId IS NULL OR @rejectedRequestStatusId IS NULL OR @adoptedPetStatusId IS NULL
        RETURN;

    DECLARE @approved TABLE (
        requestId INT NOT NULL,
        petId INT NOT NULL
    );

    INSERT INTO @approved (requestId, petId)
    SELECT i.id, i.petId
    FROM inserted i
    LEFT JOIN deleted d ON d.id = i.id
    WHERE i.statusId = @approvedRequestStatusId
      AND ISNULL(d.statusId, -1) <> @approvedRequestStatusId;

    IF NOT EXISTS (SELECT 1 FROM @approved)
        RETURN;

    UPDATE p
    SET p.statusId = @adoptedPetStatusId,
        p.updatedAt = SYSUTCDATETIME()
    FROM dbo.Pets p
    INNER JOIN @approved a ON a.petId = p.id;

    UPDATE ar
    SET ar.statusId = @rejectedRequestStatusId,
        ar.updatedAt = SYSUTCDATETIME(),
        ar.reviewedAt = COALESCE(ar.reviewedAt, SYSUTCDATETIME()),
        ar.decisionNotes = COALESCE(ar.decisionNotes, N'Rechazada automaticamente porque otra solicitud fue aprobada para la misma mascota.')
    FROM dbo.AdoptionRequests ar
    INNER JOIN @approved a ON a.petId = ar.petId
    WHERE ar.id <> a.requestId
      AND ar.statusId = @pendingRequestStatusId;

    INSERT INTO dbo.AuditLogs (tableName, actionName, recordId, userName, actionDate, details)
    SELECT
        N'AdoptionRequests',
        N'AUTOMATION',
        a.requestId,
        SUSER_SNAME(),
        SYSDATETIME(),
        CONCAT(N'Solicitud aprobada. MascotaId=', a.petId, N'. La mascota se marco como Adoptado y las otras solicitudes pendientes se rechazaron.')
    FROM @approved a;
END;

GO

-- SQL_TRIGGER: trg_Pets_Audit_Insert
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =========================================================
   TRIGGERS
   ========================================================= */
CREATE   TRIGGER dbo.trg_Pets_Audit_Insert
ON dbo.Pets
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.AuditLogs (tableName, actionName, recordId, details)
    SELECT N'Pets', N'INSERT', i.id, CONCAT(N'Mascota creada: ', i.name)
    FROM inserted i;
END;

GO
