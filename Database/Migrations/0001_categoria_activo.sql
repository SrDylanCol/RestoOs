-- Baja lógica de categorías.
-- Las bases creadas con el script actual ya tienen la columna; esto actualiza las bases creadas antes.
IF COL_LENGTH('dbo.Categoria', 'Activo') IS NULL
    ALTER TABLE dbo.Categoria ADD Activo BIT NOT NULL CONSTRAINT DF_Categoria_Activo DEFAULT (1);
