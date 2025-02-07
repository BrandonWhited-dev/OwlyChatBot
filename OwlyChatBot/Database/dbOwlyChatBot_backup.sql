-- MySQL dump 10.13  Distrib 8.0.40, for Linux (x86_64)
--
-- Host: ls-ed58e94d6e37191d960e2966bcc25002845b5f3e.cv2myg8wismj.us-east-1.rds.amazonaws.com    Database: dbOwlyChatBot
-- ------------------------------------------------------
-- Server version	8.4.3

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
SET @MYSQLDUMP_TEMP_LOG_BIN = @@SESSION.SQL_LOG_BIN;
SET @@SESSION.SQL_LOG_BIN= 0;

--
-- GTID state at the beginning of the backup 
--

SET @@GLOBAL.GTID_PURGED=/*!80000 '+'*/ '';

--
-- Table structure for table `Message`
--

DROP TABLE IF EXISTS `Message`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Message` (
  `MessageID` int NOT NULL AUTO_INCREMENT,
  `SessionID` int DEFAULT NULL,
  `Sender` tinyint(1) DEFAULT '1',
  `MessageText` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`MessageID`),
  KEY `SessionID` (`SessionID`),
  CONSTRAINT `Message_ibfk_1` FOREIGN KEY (`SessionID`) REFERENCES `Session` (`SessionID`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Message`
--

LOCK TABLES `Message` WRITE;
/*!40000 ALTER TABLE `Message` DISABLE KEYS */;
/*!40000 ALTER TABLE `Message` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `MessageWrapper`
--

DROP TABLE IF EXISTS `MessageWrapper`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `MessageWrapper` (
  `WrapperID` int NOT NULL AUTO_INCREMENT,
  `MessageID` int DEFAULT NULL,
  PRIMARY KEY (`WrapperID`),
  KEY `MessageID` (`MessageID`),
  CONSTRAINT `MessageWrapper_ibfk_1` FOREIGN KEY (`MessageID`) REFERENCES `Message` (`MessageID`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `MessageWrapper`
--

LOCK TABLES `MessageWrapper` WRITE;
/*!40000 ALTER TABLE `MessageWrapper` DISABLE KEYS */;
/*!40000 ALTER TABLE `MessageWrapper` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Resource`
--

DROP TABLE IF EXISTS `Resource`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Resource` (
  `ResourceID` int NOT NULL AUTO_INCREMENT,
  `Title` varchar(255) DEFAULT NULL,
  `ResourceType` varchar(255) DEFAULT NULL,
  `Link` varchar(255) DEFAULT NULL,
  `Description` varchar(255) DEFAULT NULL,
  `Availability` tinyint(1) DEFAULT '1',
  PRIMARY KEY (`ResourceID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Resource`
--

LOCK TABLES `Resource` WRITE;
/*!40000 ALTER TABLE `Resource` DISABLE KEYS */;
/*!40000 ALTER TABLE `Resource` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `Session`
--

DROP TABLE IF EXISTS `Session`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `Session` (
  `SessionID` int NOT NULL AUTO_INCREMENT,
  `StartTimeStamp` datetime NOT NULL,
  `EndTimeStamp` datetime DEFAULT NULL,
  `Duration` int DEFAULT NULL,
  PRIMARY KEY (`SessionID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `Session`
--

LOCK TABLES `Session` WRITE;
/*!40000 ALTER TABLE `Session` DISABLE KEYS */;
/*!40000 ALTER TABLE `Session` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `SessionWordCount`
--

DROP TABLE IF EXISTS `SessionWordCount`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `SessionWordCount` (
  `WordCountID` int NOT NULL AUTO_INCREMENT,
  `SessionID` int DEFAULT NULL,
  `Word` varchar(255) DEFAULT NULL,
  `Count` int DEFAULT NULL,
  PRIMARY KEY (`WordCountID`),
  KEY `SessionID` (`SessionID`),
  CONSTRAINT `SessionWordCount_ibfk_1` FOREIGN KEY (`SessionID`) REFERENCES `Session` (`SessionID`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `SessionWordCount`
--

LOCK TABLES `SessionWordCount` WRITE;
/*!40000 ALTER TABLE `SessionWordCount` DISABLE KEYS */;
/*!40000 ALTER TABLE `SessionWordCount` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `SuggestedResource`
--

DROP TABLE IF EXISTS `SuggestedResource`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `SuggestedResource` (
  `SuggestedResourceID` int NOT NULL AUTO_INCREMENT,
  `SuggestionTimeStamp` datetime DEFAULT NULL,
  `SessionID` int DEFAULT NULL,
  `ResourceCount` int DEFAULT NULL,
  PRIMARY KEY (`SuggestedResourceID`),
  KEY `SessionID` (`SessionID`),
  CONSTRAINT `SuggestedResource_ibfk_1` FOREIGN KEY (`SessionID`) REFERENCES `Session` (`SessionID`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `SuggestedResource`
--

LOCK TABLES `SuggestedResource` WRITE;
/*!40000 ALTER TABLE `SuggestedResource` DISABLE KEYS */;
/*!40000 ALTER TABLE `SuggestedResource` ENABLE KEYS */;
UNLOCK TABLES;
SET @@SESSION.SQL_LOG_BIN = @MYSQLDUMP_TEMP_LOG_BIN;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-02-07  1:08:20
