-- =====================================================
--  Схема базы SkladUchet — неразрушающий сценарий.
--
--  В отличие от TDatabase.sql скрипт ничего не удаляет:
--  каждая таблица создаётся только если её ещё нет,
--  поэтому его можно запускать повторно и на непустой базе.
--
--  Схема данных совпадает с исходной версией программы
--  (tovary, sklad, kladovshik, operacii, bazadvizheniya,
--  polzovateli) — приложение работает с теми же таблицами.
--
--  Этот файл встроен в программу: при первом запуске
--  приложение само создаёт базу и применяет схему.
-- =====================================================

-- ---------- Справочник ТМЦ ----------
IF OBJECT_ID('tovary','U') IS NULL
CREATE TABLE tovary (
    kod_tmc      INT IDENTITY(1,1) PRIMARY KEY,   -- код ТМЦ
    naimenovanie NVARCHAR(200) NOT NULL           -- наименование ТМЦ
);
GO

-- ---------- Справочник Склад ----------
IF OBJECT_ID('sklad','U') IS NULL
CREATE TABLE sklad (
    kod_sklada   INT IDENTITY(1,1) PRIMARY KEY,   -- код склада
    nazvanie     NVARCHAR(150) NOT NULL           -- название склада
);
GO

-- ---------- Справочник Кладовщик ----------
IF OBJECT_ID('kladovshik','U') IS NULL
CREATE TABLE kladovshik (
    tab_marka    NVARCHAR(20) PRIMARY KEY,        -- табельный номер (марка)
    fio          NVARCHAR(200) NOT NULL           -- ФИО кладовщика
);
GO

-- ---------- Справочник Движение (операции) ----------
IF OBJECT_ID('operacii','U') IS NULL
CREATE TABLE operacii (
    kod_operacii INT IDENTITY(1,1) PRIMARY KEY,   -- код операции
    nazvanie     NVARCHAR(100) NOT NULL           -- название операции (Приход/Расход)
);
GO

-- ---------- База движения ----------
IF OBJECT_ID('bazadvizheniya','U') IS NULL
CREATE TABLE bazadvizheniya (
    id            INT IDENTITY(1,1) PRIMARY KEY,
    kod_tmc       INT NOT NULL,
    kod_sklada    INT NOT NULL,
    tab_marka     NVARCHAR(20) NOT NULL,
    kod_operacii  INT NOT NULL,
    data_operacii DATE NOT NULL,
    kolichestvo   DECIMAL(18,3) NOT NULL,
    CONSTRAINT fk_bd_tmc        FOREIGN KEY (kod_tmc)      REFERENCES tovary(kod_tmc),
    CONSTRAINT fk_bd_sklad      FOREIGN KEY (kod_sklada)   REFERENCES sklad(kod_sklada),
    CONSTRAINT fk_bd_klad       FOREIGN KEY (tab_marka)    REFERENCES kladovshik(tab_marka),
    CONSTRAINT fk_bd_oper       FOREIGN KEY (kod_operacii) REFERENCES operacii(kod_operacii)
);
GO

-- ---------- Пользователи (авторизация) ----------
IF OBJECT_ID('polzovateli','U') IS NULL
CREATE TABLE polzovateli (
    id        INT IDENTITY(1,1) PRIMARY KEY,
    login     NVARCHAR(50) NOT NULL UNIQUE,
    parol     NVARCHAR(100) NOT NULL,             -- храним хэш (SHA-256)
    rol       NVARCHAR(30) NOT NULL DEFAULT N'Пользователь'
);
GO

-- ---------- Индексы для отчётов ----------
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID('bazadvizheniya')
                 AND name = 'IX_bazadvizheniya_data')
    CREATE NONCLUSTERED INDEX IX_bazadvizheniya_data ON bazadvizheniya(data_operacii);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE object_id = OBJECT_ID('bazadvizheniya')
                 AND name = 'IX_bazadvizheniya_tmc_sklad')
    CREATE NONCLUSTERED INDEX IX_bazadvizheniya_tmc_sklad ON bazadvizheniya(kod_tmc, kod_sklada);
GO
