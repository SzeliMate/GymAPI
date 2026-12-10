-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1
-- Létrehozás ideje: 2026. Dec 10. 11:03
-- Kiszolgáló verziója: 10.4.28-MariaDB
-- PHP verzió: 8.2.4

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `gymdb`
--
CREATE DATABASE gymdb DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE `gymdb`;
-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `lessons`
--

CREATE TABLE `lessons` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Trainer` varchar(50) NOT NULL,
  `DurationMinutes` int(11) NOT NULL,
  `Level` int(11) NOT NULL,
  `RegTime` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `lessons`
--

INSERT INTO `lessons` (`Id`, `Name`, `Trainer`, `DurationMinutes`, `Level`, `RegTime`) VALUES
('1a7c3e52-4b19-4d8a-9f21-6c0e5b8a1d01', 'Jóga alapok', 'Fekete Eszter', 60, 1, '2026-01-05 09:00:00'),
('2b8d4f63-5c2a-4e9b-8a32-7d1f6c9b2e02', 'Spinning', 'Balogh Dávid', 45, 2, '2026-01-05 09:15:00'),
('3c9e5a74-6d3b-4fac-9b43-8e2a7dac3f03', 'CrossFit', 'Németh Ádám', 50, 3, '2026-02-02 10:30:00'),
('4daf6b85-7e4c-40bd-ac54-9f3b8ebd4a04', 'Pilates', 'Fekete Eszter', 55, 1, '2026-03-16 14:00:00'),
('5eb07c96-8f5d-41ce-bd65-a04c9fce5b05', 'TRX', 'Farkas Nóra', 40, 2, '2026-06-08 11:20:00'),
('6fc18da7-906e-42df-8e76-b15da0df6c06', 'Kettlebell haladó', 'Németh Ádám', 60, 3, '2026-09-01 08:45:00');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `memberlesson`
--

CREATE TABLE `memberlesson` (
  `MemberId` char(36) NOT NULL,
  `LessonId` char(36) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `memberlesson`
--

INSERT INTO `memberlesson` (`MemberId`, `LessonId`) VALUES
('074cf39a-fbe6-57d2-b25c-0c42b5eab773', '1a7c3e52-4b19-4d8a-9f21-6c0e5b8a1d01'),
('074cf39a-fbe6-57d2-b25c-0c42b5eab773', '4daf6b85-7e4c-40bd-ac54-9f3b8ebd4a04'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', '3c9e5a74-6d3b-4fac-9b43-8e2a7dac3f03'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', '6fc18da7-906e-42df-8e76-b15da0df6c06'),
('42342b60-476d-5ec3-8853-230fe538914e', '1a7c3e52-4b19-4d8a-9f21-6c0e5b8a1d01'),
('42342b60-476d-5ec3-8853-230fe538914e', '2b8d4f63-5c2a-4e9b-8a32-7d1f6c9b2e02'),
('49aece7e-4543-5b62-b8ef-5f0467456b24', '4daf6b85-7e4c-40bd-ac54-9f3b8ebd4a04'),
('72635986-3dd2-5f26-8b1c-566020cda838', '2b8d4f63-5c2a-4e9b-8a32-7d1f6c9b2e02'),
('72635986-3dd2-5f26-8b1c-566020cda838', '5eb07c96-8f5d-41ce-bd65-a04c9fce5b05'),
('8f846b14-f51b-5a21-bbf4-656c4800cd83', '3c9e5a74-6d3b-4fac-9b43-8e2a7dac3f03'),
('8f846b14-f51b-5a21-bbf4-656c4800cd83', '5eb07c96-8f5d-41ce-bd65-a04c9fce5b05'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', '1a7c3e52-4b19-4d8a-9f21-6c0e5b8a1d01'),
('f1e5de03-0002-5501-95d0-a7e00188fc38', '2b8d4f63-5c2a-4e9b-8a32-7d1f6c9b2e02'),
('f1e5de03-0002-5501-95d0-a7e00188fc38', '6fc18da7-906e-42df-8e76-b15da0df6c06');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `members`
--

CREATE TABLE `members` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `Email` varchar(60) NOT NULL,
  `City` varchar(40) NOT NULL,
  `BirthYear` int(11) NOT NULL,
  `RegTime` datetime DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- A tábla adatainak kiíratása `members`
--

INSERT INTO `members` (`Id`, `Name`, `Email`, `City`, `BirthYear`, `RegTime`) VALUES
('074cf39a-fbe6-57d2-b25c-0c42b5eab773', 'Molnár Lilla', 'molnar.lilla@edzo.hu', 'Debrecen', 1994, '2026-10-01 16:43:45'),
('13e0f829-3f8d-5937-b142-d17b1ea036a7', 'Szabó Gergő', 'szabo.gergo@edzo.hu', 'Eger', 1978, '2026-10-08 07:46:13'),
('42342b60-476d-5ec3-8853-230fe538914e', 'Nagy Réka', 'nagy.reka@edzo.hu', 'Debrecen', 1995, '2026-01-06 08:23:30'),
('49aece7e-4543-5b62-b8ef-5f0467456b24', 'Varga Dóra', 'varga.dora@edzo.hu', 'Miskolc', 1981, '2026-09-22 17:13:11'),
('72635986-3dd2-5f26-8b1c-566020cda838', 'Horváth Zsolt', 'horvath.zsolt@edzo.hu', 'Győr', 2002, '2026-01-07 19:13:10'),
('8f846b14-f51b-5a21-bbf4-656c4800cd83', 'Kovács Máté', 'kovacs.mate@edzo.hu', 'Miskolc', 1986, '2026-07-06 09:16:04'),
('9938d729-8a2c-5fe8-8d01-66d0d5189351', 'Tóth Anita', 'toth.anita@edzo.hu', 'Szeged', 1980, '2026-02-05 16:39:28'),
('f1e5de03-0002-5501-95d0-a7e00188fc38', 'Kiss Péter', 'kiss.peter@edzo.hu', 'Miskolc', 1994, '2026-05-24 12:50:44');

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `lessons`
--
ALTER TABLE `lessons`
  ADD PRIMARY KEY (`Id`);

--
-- A tábla indexei `memberlesson`
--
ALTER TABLE `memberlesson`
  ADD PRIMARY KEY (`MemberId`,`LessonId`),
  ADD KEY `LessonId` (`LessonId`);

--
-- A tábla indexei `members`
--
ALTER TABLE `members`
  ADD PRIMARY KEY (`Id`);

--
-- Megkötések a kiírt táblákhoz
--

--
-- Megkötések a táblához `memberlesson`
--
ALTER TABLE `memberlesson`
  ADD CONSTRAINT `memberlesson_ibfk_1` FOREIGN KEY (`MemberId`) REFERENCES `members` (`Id`) ON DELETE CASCADE,
  ADD CONSTRAINT `memberlesson_ibfk_2` FOREIGN KEY (`LessonId`) REFERENCES `lessons` (`Id`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
