-- =====================================================
--  Автоматизированная система складского учёта
--  SQL Server LocalDB
-- =====================================================

IF DB_ID('SkladUchet') IS NULL
    CREATE DATABASE SkladUchet;
GO
USE SkladUchet;
GO

-- ---------- Справочник ТМЦ ----------
IF OBJECT_ID('tovary','U') IS NOT NULL DROP TABLE tovary;
CREATE TABLE tovary (
    kod_tmc      INT IDENTITY(1,1) PRIMARY KEY,   -- код ТМЦ
    naimenovanie NVARCHAR(200) NOT NULL           -- наименование ТМЦ
);
GO

-- ---------- Справочник Склад ----------
IF OBJECT_ID('sklad','U') IS NOT NULL DROP TABLE sklad;
CREATE TABLE sklad (
    kod_sklada   INT IDENTITY(1,1) PRIMARY KEY,   -- код склада
    nazvanie     NVARCHAR(150) NOT NULL           -- название склада
);
GO

-- ---------- Справочник Кладовщик ----------
IF OBJECT_ID('kladovshik','U') IS NOT NULL DROP TABLE kladovshik;
CREATE TABLE kladovshik (
    tab_marka    NVARCHAR(20) PRIMARY KEY,        -- табельный номер (марка)
    fio          NVARCHAR(200) NOT NULL           -- ФИО кладовщика
);
GO

-- ---------- Справочник Движение (операции) ----------
IF OBJECT_ID('operacii','U') IS NOT NULL DROP TABLE operacii;
CREATE TABLE operacii (
    kod_operacii INT IDENTITY(1,1) PRIMARY KEY,   -- код операции
    nazvanie     NVARCHAR(100) NOT NULL           -- название операции (Приход/Расход)
);
GO

-- ---------- База движения ----------
IF OBJECT_ID('bazadvizheniya','U') IS NOT NULL DROP TABLE bazadvizheniya;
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
IF OBJECT_ID('polzovateli','U') IS NOT NULL DROP TABLE polzovateli;
CREATE TABLE polzovateli (
    id        INT IDENTITY(1,1) PRIMARY KEY,
    login     NVARCHAR(50) NOT NULL UNIQUE,
    parol     NVARCHAR(100) NOT NULL,             -- храним хэш (SHA-256)
    rol       NVARCHAR(30) NOT NULL DEFAULT N'Пользователь'
);
GO

-- ---------- Стартовые данные ----------
INSERT INTO polzovateli (login, parol, rol)
VALUES (N'admin', CONVERT(NVARCHAR(64), HASHBYTES('SHA2_256', N'admin'), 2), N'Администратор');
-- логин: admin, пароль: admin  (хэш SHA-256)

INSERT INTO operacii (nazvanie) VALUES (N'Приход'), (N'Расход');
GO

-- ---------- Примеры данных (можно потом удалить) ----------
INSERT INTO tovary (naimenovanie) VALUES (N'Бумага А4'), (N'Ручка шариковая'), (N'Картридж HP');
INSERT INTO sklad (nazvanie) VALUES (N'Основной склад'), (N'Склад материалов');
INSERT INTO kladovshik (tab_marka, fio) VALUES (N'001', N'Иванов Иван Иванович'), (N'002', N'Петрова Мария Сергеевна');
GO