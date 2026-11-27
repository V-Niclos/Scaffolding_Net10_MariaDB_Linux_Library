-- --------------------------------------------------------------------
-- CREATE MyDbTest database, and seed some samples
-- --------------------------------------------------------------------
-- MariaDB / MySql test database for component-level data access tests.
-- Safe to run more than once: existing database data is not dropped or overwritten.
-- WARNING: This is a lightweight application test schema, not the ASP.NET Core
-- Identity schema. For ASP.NET Core Identity, create its tables with EF migrations.
-- Note: this line are commented DROP DATABASE IF EXISTS your_database_name; `MyDbTest` 
-- --------------------------------------------------------------------
-- --------------------------------------------------------------------
-- DROP DATABASE IF EXISTS your_database_name; `your_database_test` 
CREATE DATABASE IF NOT EXISTS `MyDbTest`
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE `your_database_test`;

-- Users and roles ------------------------------------------------------------

CREATE TABLE IF NOT EXISTS `Users` (
    `Id` INT NOT NULL AUTO_INCREMENT,
    `UserName` VARCHAR(50) NOT NULL,
    `Email` VARCHAR(254) NOT NULL,
    `DisplayName` VARCHAR(100) NOT NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT TRUE,
    `CreatedAtUtc` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UX_Users_UserName` (`UserName`),
    UNIQUE KEY `UX_Users_Email` (`Email`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `Roles` (
    `Id` INT NOT NULL AUTO_INCREMENT,
    `Name` VARCHAR(50) NOT NULL,
    `Description` VARCHAR(200) NULL,
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UX_Roles_Name` (`Name`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `UserRoles` (
    `UserId` INT NOT NULL,
    `RoleId` INT NOT NULL,
    PRIMARY KEY (`UserId`, `RoleId`),
    CONSTRAINT `FK_UserRoles_Users` FOREIGN KEY (`UserId`)
        REFERENCES `Users` (`Id`) ON DELETE CASCADE,
    CONSTRAINT `FK_UserRoles_Roles` FOREIGN KEY (`RoleId`)
        REFERENCES `Roles` (`Id`) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Lookup data and tasks ------------------------------------------------------

CREATE TABLE IF NOT EXISTS `TodoStatuses` (
    `Id` TINYINT UNSIGNED NOT NULL,
    `Name` VARCHAR(30) NOT NULL,
    PRIMARY KEY (`Id`),
    UNIQUE KEY `UX_TodoStatuses_Name` (`Name`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `TodoItems` (
    `Id` INT NOT NULL AUTO_INCREMENT,
    `Title` VARCHAR(150) NOT NULL,
    `Description` TEXT NULL,
    `StatusId` TINYINT UNSIGNED NOT NULL,
    `OwnerUserId` INT NULL,
    `DueDate` DATE NULL,
    `CreatedAtUtc` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    `UpdatedAtUtc` DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6)
        ON UPDATE CURRENT_TIMESTAMP(6),
    PRIMARY KEY (`Id`),
    KEY `IX_TodoItems_StatusId` (`StatusId`),
    KEY `IX_TodoItems_OwnerUserId` (`OwnerUserId`),
    CONSTRAINT `FK_TodoItems_TodoStatuses` FOREIGN KEY (`StatusId`)
        REFERENCES `TodoStatuses` (`Id`),
    CONSTRAINT `FK_TodoItems_Users` FOREIGN KEY (`OwnerUserId`)
        REFERENCES `Users` (`Id`) ON DELETE SET NULL
) ENGINE=InnoDB;

-- Seed records. INSERT IGNORE keeps this script repeatable and preserves
-- existing rows with the same primary or unique keys.

INSERT IGNORE INTO `Users` (`Id`, `UserName`, `Email`, `DisplayName`, `IsActive`) VALUES
    (1, 'alice', 'alice@example.test', 'Alice Example', TRUE),
    (2, 'bob', 'bob@example.test', 'Bob Example', TRUE),
    (3, 'inactive', 'inactive@example.test', 'Inactive Example', FALSE);

INSERT IGNORE INTO `Roles` (`Id`, `Name`, `Description`) VALUES
    (1, 'admin', 'Administrator role for authorization tests'),
    (2, 'editor', 'Can create and update test content'),
    (3, 'user', 'Standard test user');

INSERT IGNORE INTO `UserRoles` (`UserId`, `RoleId`) VALUES
    (1, 1),
    (1, 2),
    (2, 3);

INSERT IGNORE INTO `TodoStatuses` (`Id`, `Name`) VALUES
    (1, 'Pending'),
    (2, 'InProgress'),
    (3, 'Completed');

INSERT IGNORE INTO `TodoItems`
    (`Id`, `Title`, `Description`, `StatusId`, `OwnerUserId`, `DueDate`) VALUES
    (1, 'Test list rendering', 'Verify that a component displays todo records.', 1, 1, '2030-01-15'),
    (2, 'Test status filter', 'Verify filtering by the InProgress status.', 2, 2, '2030-02-01'),
    (3, 'Test completed state', 'Verify completed items are displayed correctly.', 3, 1, NULL),
    (4, 'Unassigned task', 'Verify rendering when no user owns the task.', 1, NULL, NULL);

-- Quick checks ---------------------------------------------------------------

SELECT `Id`, `UserName`, `Email`, `IsActive` FROM `Users` ORDER BY `Id`;

SELECT
    t.`Id`, t.`Title`, s.`Name` AS `Status`, u.`UserName` AS `Owner`, t.`DueDate`
FROM `TodoItems` AS t
JOIN `TodoStatuses` AS s ON s.`Id` = t.`StatusId`
LEFT JOIN `Users` AS u ON u.`Id` = t.`OwnerUserId`
ORDER BY t.`Id`;