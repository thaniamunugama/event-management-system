-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Sep 29, 2024 at 08:50 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `event-management`
--

-- --------------------------------------------------------

--
-- Table structure for table `admin`
--

CREATE TABLE `admin` (
  `ID` int(100) NOT NULL,
  `Username` varchar(50) NOT NULL,
  `Password` varchar(20) NOT NULL,
  `Email` varchar(35) NOT NULL,
  `Contact_num` varchar(10) NOT NULL,
  `Role` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `admin`
--

INSERT INTO `admin` (`ID`, `Username`, `Password`, `Email`, `Contact_num`, `Role`) VALUES
(6, 'testadmin', '12345678', 'testadmin', '1234567890', 'Admin');

-- --------------------------------------------------------

--
-- Table structure for table `eventtable_participants`
--

CREATE TABLE `eventtable_participants` (
  `ID` int(255) NOT NULL,
  `Organizer_ID` int(255) NOT NULL,
  `Organizer_Name` varchar(255) NOT NULL,
  `Event_ID` int(255) NOT NULL,
  `Event_Name` varchar(100) NOT NULL,
  `Participant_ID` int(255) NOT NULL,
  `Participant_Name` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `eventtable_participants`
--

INSERT INTO `eventtable_participants` (`ID`, `Organizer_ID`, `Organizer_Name`, `Event_ID`, `Event_Name`, `Participant_ID`, `Participant_Name`) VALUES
(18, 9, 'testorganizerone', 7, 'testeventone', 17, 'testparticipantone');

-- --------------------------------------------------------

--
-- Table structure for table `event_table`
--

CREATE TABLE `event_table` (
  `Event_ID` int(100) NOT NULL,
  `Event_Name` varchar(50) NOT NULL,
  `Event_Organizer` varchar(50) NOT NULL,
  `Event_Location` varchar(50) NOT NULL,
  `Event_Time` date NOT NULL,
  `Event_Deadline` date NOT NULL,
  `Num_participants` int(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `event_table`
--

INSERT INTO `event_table` (`Event_ID`, `Event_Name`, `Event_Organizer`, `Event_Location`, `Event_Time`, `Event_Deadline`, `Num_participants`) VALUES
(9, 'testevent1', 'testorganizerone', 'Colombo', '2024-11-07', '2024-10-22', 20);

-- --------------------------------------------------------

--
-- Table structure for table `organizer`
--

CREATE TABLE `organizer` (
  `Organizer_ID` int(100) NOT NULL,
  `Username` varchar(50) NOT NULL,
  `Password` varchar(20) NOT NULL,
  `Email` varchar(35) NOT NULL,
  `Contact_num` varchar(10) NOT NULL,
  `Role` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `organizer`
--

INSERT INTO `organizer` (`Organizer_ID`, `Username`, `Password`, `Email`, `Contact_num`, `Role`) VALUES
(9, 'testorganizerone', 'testorganizerone@123', 'testorganizerone@gmail.com', '1234567890', 'Organizer');

-- --------------------------------------------------------

--
-- Table structure for table `participant`
--

CREATE TABLE `participant` (
  `Participant_ID` int(100) NOT NULL,
  `Username` varchar(50) NOT NULL,
  `Password` varchar(20) NOT NULL,
  `Email` varchar(35) NOT NULL,
  `Contact_num` varchar(10) NOT NULL,
  `Role` varchar(20) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `participant`
--

INSERT INTO `participant` (`Participant_ID`, `Username`, `Password`, `Email`, `Contact_num`, `Role`) VALUES
(20, 'testparticipantone', '123456789', 'testparticipantone@gmail.com', '1234567890', 'Participant');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `admin`
--
ALTER TABLE `admin`
  ADD PRIMARY KEY (`ID`);

--
-- Indexes for table `eventtable_participants`
--
ALTER TABLE `eventtable_participants`
  ADD PRIMARY KEY (`ID`);

--
-- Indexes for table `event_table`
--
ALTER TABLE `event_table`
  ADD PRIMARY KEY (`Event_ID`);

--
-- Indexes for table `organizer`
--
ALTER TABLE `organizer`
  ADD PRIMARY KEY (`Organizer_ID`);

--
-- Indexes for table `participant`
--
ALTER TABLE `participant`
  ADD PRIMARY KEY (`Participant_ID`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `admin`
--
ALTER TABLE `admin`
  MODIFY `ID` int(100) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

--
-- AUTO_INCREMENT for table `eventtable_participants`
--
ALTER TABLE `eventtable_participants`
  MODIFY `ID` int(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=20;

--
-- AUTO_INCREMENT for table `event_table`
--
ALTER TABLE `event_table`
  MODIFY `Event_ID` int(100) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `organizer`
--
ALTER TABLE `organizer`
  MODIFY `Organizer_ID` int(100) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=10;

--
-- AUTO_INCREMENT for table `participant`
--
ALTER TABLE `participant`
  MODIFY `Participant_ID` int(100) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=23;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
