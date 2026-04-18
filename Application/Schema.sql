-- MySQL dump 10.13  Distrib 8.0.40, for Win64 (x86_64)
--
-- Host: localhost    Database: automobile
-- ------------------------------------------------------
-- Server version	8.0.40

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `client_request`
--

DROP TABLE IF EXISTS `client_request`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `client_request` (
  `request_id` int NOT NULL AUTO_INCREMENT,
  `client_id` int NOT NULL,
  `request_type_id` int NOT NULL,
  `status_id` int NOT NULL DEFAULT '5',
  `date` date NOT NULL,
  PRIMARY KEY (`request_id`),
  KEY `client_id` (`client_id`),
  KEY `request_type_id` (`request_type_id`),
  KEY `status_id` (`status_id`),
  CONSTRAINT `client_request_ibfk_1` FOREIGN KEY (`client_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `client_request_ibfk_2` FOREIGN KEY (`request_type_id`) REFERENCES `lookup` (`lookup_id`),
  CONSTRAINT `client_request_ibfk_3` FOREIGN KEY (`status_id`) REFERENCES `lookup` (`lookup_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `client_request`
--

LOCK TABLES `client_request` WRITE;
/*!40000 ALTER TABLE `client_request` DISABLE KEYS */;
/*!40000 ALTER TABLE `client_request` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `discount`
--

DROP TABLE IF EXISTS `discount`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `discount` (
  `discount_id` int NOT NULL AUTO_INCREMENT,
  `value` decimal(5,2) NOT NULL,
  `date` date NOT NULL,
  `vehicle_id` int NOT NULL,
  PRIMARY KEY (`discount_id`),
  KEY `vehicle_id` (`vehicle_id`),
  CONSTRAINT `discount_ibfk_1` FOREIGN KEY (`vehicle_id`) REFERENCES `vehicle` (`vehicle_id`),
  CONSTRAINT `discount_chk_1` CHECK (((`value` >= 0) and (`value` <= 100)))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `discount`
--

LOCK TABLES `discount` WRITE;
/*!40000 ALTER TABLE `discount` DISABLE KEYS */;
/*!40000 ALTER TABLE `discount` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `feedback`
--

DROP TABLE IF EXISTS `feedback`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `feedback` (
  `feedback_id` int NOT NULL AUTO_INCREMENT,
  `client_id` int NOT NULL,
  `comment` varchar(255) DEFAULT NULL,
  `rating_id` int NOT NULL,
  `date` date NOT NULL,
  PRIMARY KEY (`feedback_id`),
  KEY `client_id` (`client_id`),
  KEY `rating_id` (`rating_id`),
  CONSTRAINT `feedback_ibfk_1` FOREIGN KEY (`client_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `feedback_ibfk_2` FOREIGN KEY (`rating_id`) REFERENCES `lookup` (`lookup_id`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `feedback`
--

LOCK TABLES `feedback` WRITE;
/*!40000 ALTER TABLE `feedback` DISABLE KEYS */;
INSERT INTO `feedback` VALUES (1,13,'lskjfd',12,'2025-05-08');
/*!40000 ALTER TABLE `feedback` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `inventory`
--

DROP TABLE IF EXISTS `inventory`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `inventory` (
  `part_id` int NOT NULL AUTO_INCREMENT,
  `part_name` varchar(100) NOT NULL,
  `quantity_available` int DEFAULT '0',
  `supplier_id` int NOT NULL,
  `cost` decimal(10,2) NOT NULL,
  `date` date NOT NULL,
  PRIMARY KEY (`part_id`),
  UNIQUE KEY `part_name` (`part_name`),
  KEY `supplier_id` (`supplier_id`),
  CONSTRAINT `inventory_ibfk_1` FOREIGN KEY (`supplier_id`) REFERENCES `supplier` (`supplier_id`),
  CONSTRAINT `inventory_chk_1` CHECK ((`quantity_available` >= 0)),
  CONSTRAINT `inventory_chk_2` CHECK ((`cost` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `inventory`
--

LOCK TABLES `inventory` WRITE;
/*!40000 ALTER TABLE `inventory` DISABLE KEYS */;
INSERT INTO `inventory` VALUES (1,'Engine',15,1,3456.00,'2025-05-13'),(3,'Tyre',5,1,342.00,'2025-05-13');
/*!40000 ALTER TABLE `inventory` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `lookup`
--

DROP TABLE IF EXISTS `lookup`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `lookup` (
  `lookup_id` int NOT NULL AUTO_INCREMENT,
  `type` varchar(50) NOT NULL,
  `value` varchar(50) NOT NULL,
  PRIMARY KEY (`lookup_id`)
) ENGINE=InnoDB AUTO_INCREMENT=15 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `lookup`
--

LOCK TABLES `lookup` WRITE;
/*!40000 ALTER TABLE `lookup` DISABLE KEYS */;
INSERT INTO `lookup` VALUES (1,'order_status','Pending'),(2,'order_status','Completed'),(3,'payment_status','Paid'),(4,'payment_status','Unpaid'),(5,'request_status','Pending'),(6,'request_status','Approved'),(7,'request_type','Special Request'),(8,'request_type','Urgent Request'),(9,'rating','Very Poor'),(10,'rating','Poor'),(11,'rating','Average'),(12,'rating','Good'),(13,'rating','Excellent'),(14,'order_status','Cancel');
/*!40000 ALTER TABLE `lookup` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order`
--

DROP TABLE IF EXISTS `order`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order` (
  `order_id` int NOT NULL AUTO_INCREMENT,
  `client_id` int NOT NULL,
  `vehicle_id` int NOT NULL,
  `order_date` date NOT NULL,
  `status_id` int NOT NULL DEFAULT '1',
  `quantity` int NOT NULL DEFAULT '1',
  PRIMARY KEY (`order_id`),
  KEY `client_id` (`client_id`),
  KEY `vehicle_id` (`vehicle_id`),
  KEY `status_id` (`status_id`),
  CONSTRAINT `order_ibfk_1` FOREIGN KEY (`client_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `order_ibfk_2` FOREIGN KEY (`vehicle_id`) REFERENCES `vehicle` (`vehicle_id`),
  CONSTRAINT `order_ibfk_3` FOREIGN KEY (`status_id`) REFERENCES `lookup` (`lookup_id`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order`
--

LOCK TABLES `order` WRITE;
/*!40000 ALTER TABLE `order` DISABLE KEYS */;
INSERT INTO `order` VALUES (1,13,8,'2025-05-10',14,4),(2,13,7,'2025-05-11',2,1);
/*!40000 ALTER TABLE `order` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `order_history`
--

DROP TABLE IF EXISTS `order_history`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `order_history` (
  `history_id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL,
  `order_date` date NOT NULL,
  `status_id` int DEFAULT NULL,
  `client_id` int DEFAULT NULL,
  `vehicle_id` int DEFAULT NULL,
  `quantity` int DEFAULT NULL,
  `cancel_date` date DEFAULT NULL,
  PRIMARY KEY (`history_id`),
  UNIQUE KEY `unique_order_status` (`order_id`,`status_id`),
  KEY `status_id` (`status_id`),
  KEY `client_id` (`client_id`),
  KEY `vehicle_id` (`vehicle_id`),
  CONSTRAINT `order_history_ibfk_1` FOREIGN KEY (`order_id`) REFERENCES `order` (`order_id`),
  CONSTRAINT `order_history_ibfk_2` FOREIGN KEY (`status_id`) REFERENCES `lookup` (`lookup_id`),
  CONSTRAINT `order_history_ibfk_3` FOREIGN KEY (`client_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `order_history_ibfk_4` FOREIGN KEY (`vehicle_id`) REFERENCES `vehicle` (`vehicle_id`),
  CONSTRAINT `order_history_ibfk_5` FOREIGN KEY (`client_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `order_history_ibfk_6` FOREIGN KEY (`vehicle_id`) REFERENCES `vehicle` (`vehicle_id`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `order_history`
--

LOCK TABLES `order_history` WRITE;
/*!40000 ALTER TABLE `order_history` DISABLE KEYS */;
INSERT INTO `order_history` VALUES (10,1,'2025-05-10',14,13,8,4,'2025-05-11');
/*!40000 ALTER TABLE `order_history` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `part_request`
--

DROP TABLE IF EXISTS `part_request`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `part_request` (
  `request_id` int NOT NULL AUTO_INCREMENT,
  `employee_id` int NOT NULL,
  `part_id` int NOT NULL,
  `quantity` int NOT NULL,
  `status_id` int NOT NULL DEFAULT '5',
  `date_requested` date NOT NULL,
  PRIMARY KEY (`request_id`),
  KEY `employee_id` (`employee_id`),
  KEY `part_id` (`part_id`),
  KEY `status_id` (`status_id`),
  CONSTRAINT `part_request_ibfk_1` FOREIGN KEY (`employee_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `part_request_ibfk_2` FOREIGN KEY (`part_id`) REFERENCES `inventory` (`part_id`),
  CONSTRAINT `part_request_ibfk_3` FOREIGN KEY (`status_id`) REFERENCES `lookup` (`lookup_id`),
  CONSTRAINT `part_request_chk_1` CHECK ((`quantity` > 0))
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `part_request`
--

LOCK TABLES `part_request` WRITE;
/*!40000 ALTER TABLE `part_request` DISABLE KEYS */;
/*!40000 ALTER TABLE `part_request` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `payment`
--

DROP TABLE IF EXISTS `payment`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `payment` (
  `payment_id` int NOT NULL AUTO_INCREMENT,
  `order_id` int NOT NULL,
  `client_id` int NOT NULL,
  `amount` decimal(10,2) NOT NULL,
  `date` date NOT NULL,
  `status_id` int NOT NULL DEFAULT '4',
  `from` varchar(255) DEFAULT NULL,
  `to` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`payment_id`),
  KEY `order_id` (`order_id`),
  KEY `client_id` (`client_id`),
  KEY `status_id` (`status_id`),
  CONSTRAINT `payment_ibfk_1` FOREIGN KEY (`order_id`) REFERENCES `order` (`order_id`),
  CONSTRAINT `payment_ibfk_2` FOREIGN KEY (`client_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `payment_ibfk_3` FOREIGN KEY (`status_id`) REFERENCES `lookup` (`lookup_id`),
  CONSTRAINT `payment_chk_1` CHECK ((`amount` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `payment`
--

LOCK TABLES `payment` WRITE;
/*!40000 ALTER TABLE `payment` DISABLE KEYS */;
INSERT INTO `payment` VALUES (1,2,13,242234.00,'2025-05-13',3,'slkfj','lsjfoiw'),(2,2,13,123123.00,'2025-05-13',3,'Jahan','Ali');
/*!40000 ALTER TABLE `payment` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `roles`
--

DROP TABLE IF EXISTS `roles`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `roles` (
  `role_id` int NOT NULL AUTO_INCREMENT,
  `role_name` varchar(50) NOT NULL,
  PRIMARY KEY (`role_id`),
  UNIQUE KEY `role_name` (`role_name`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `roles`
--

LOCK TABLES `roles` WRITE;
/*!40000 ALTER TABLE `roles` DISABLE KEYS */;
INSERT INTO `roles` VALUES (1,'Admin'),(3,'Customer'),(2,'Employee');
/*!40000 ALTER TABLE `roles` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `staff_collection_table`
--

DROP TABLE IF EXISTS `staff_collection_table`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `staff_collection_table` (
  `collection_id` int NOT NULL AUTO_INCREMENT,
  `employee_id` int NOT NULL,
  `payment_id` int NOT NULL,
  `date_collected` date NOT NULL,
  `amount` decimal(10,2) NOT NULL,
  PRIMARY KEY (`collection_id`),
  KEY `employee_id` (`employee_id`),
  KEY `payment_id` (`payment_id`),
  CONSTRAINT `staff_collection_table_ibfk_1` FOREIGN KEY (`employee_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `staff_collection_table_ibfk_2` FOREIGN KEY (`payment_id`) REFERENCES `payment` (`payment_id`),
  CONSTRAINT `staff_collection_table_chk_1` CHECK ((`amount` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=7 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `staff_collection_table`
--

LOCK TABLES `staff_collection_table` WRITE;
/*!40000 ALTER TABLE `staff_collection_table` DISABLE KEYS */;
INSERT INTO `staff_collection_table` VALUES (1,14,1,'2025-05-13',242234.00),(3,14,1,'2025-05-13',242234.00),(5,14,2,'2025-05-13',123123.00);
/*!40000 ALTER TABLE `staff_collection_table` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `supplier`
--

DROP TABLE IF EXISTS `supplier`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `supplier` (
  `supplier_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  `contact_number` varchar(15) NOT NULL,
  `address` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`supplier_id`),
  UNIQUE KEY `name` (`name`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `supplier`
--

LOCK TABLES `supplier` WRITE;
/*!40000 ALTER TABLE `supplier` DISABLE KEYS */;
INSERT INTO `supplier` VALUES (1,'Ali','233','lsjfdslk32j@@!'),(4,'Ahmad','3424233','lsjfd324slk32j@@!');
/*!40000 ALTER TABLE `supplier` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `transaction_history`
--

DROP TABLE IF EXISTS `transaction_history`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `transaction_history` (
  `transaction_id` int NOT NULL AUTO_INCREMENT,
  `payment_id` int NOT NULL,
  `transaction_date` date NOT NULL,
  `description` varchar(255) DEFAULT NULL,
  `amount` decimal(10,2) NOT NULL,
  PRIMARY KEY (`transaction_id`),
  KEY `payment_id` (`payment_id`),
  CONSTRAINT `transaction_history_ibfk_1` FOREIGN KEY (`payment_id`) REFERENCES `payment` (`payment_id`),
  CONSTRAINT `transaction_history_chk_1` CHECK ((`amount` >= 0))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `transaction_history`
--

LOCK TABLES `transaction_history` WRITE;
/*!40000 ALTER TABLE `transaction_history` DISABLE KEYS */;
/*!40000 ALTER TABLE `transaction_history` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `user_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  `email` varchar(100) NOT NULL,
  `username` varchar(50) NOT NULL,
  `password` varchar(255) NOT NULL,
  `role_id` int NOT NULL,
  `phone` varchar(15) NOT NULL,
  PRIMARY KEY (`user_id`),
  UNIQUE KEY `email` (`email`),
  UNIQUE KEY `username` (`username`),
  KEY `role_id` (`role_id`),
  CONSTRAINT `users_ibfk_1` FOREIGN KEY (`role_id`) REFERENCES `roles` (`role_id`)
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (2,'Down','down@gmail.com','down','$2a$11$lhfmH3pNlKYqLSHM5CNpIOyAvbupklTWmalxjvXcFcvcOr8nM48yS',1,'12345678912'),(3,'iHello','down32@gmail.com','down1','$2a$11$gQiRgg8PX3QbS5J6/VI51OLYcRZ3rjkzKlOd1bqi2s5p9Ivj4Crp2',1,'12345678943'),(4,'iEmple','customter1@gmail.com','empl','$2a$11$WbZ9AL67.gqx0kEZme6BZuHvZzbk0X89VTu0NzIKVvmR3tgBKjlFu',2,'12345678943'),(5,'!em','customter2@gmail.com','em','$2a$11$jlLP/LHvTOjA8DKOGTZpUO0I6XQWORtwDM70gz3E590QyrH5601Pa',2,'12345678943'),(6,'abc','custom32ter3@gmail.com','abc','$2a$11$FFSA4TqNN8UvpCL68uHCIu7TepccGPDSDeaGIc6mus8Guolb0z.dm',3,'12345678943'),(7,'!hello','customt4er@gmail.com','dkssjfksl','$2a$11$wEVenL4BsxV1GIcQjYOmze3exE8d0raZ9NBWvnbTbcZPg6y1SBmiS',2,'12345678943'),(8,'lsdjf','customte4r@gmail.com','ljsdlfj','$2a$11$Gtyh3C2kEpXZlY9AGHO.iO0ykwut85GixdiVNOangp7gV40N6V3jS',2,'12345678943'),(9,'!lsjdfl','customter4@gmail.com','slfj','$2a$11$0V59.oMaX.Pbv9uGrWWigO5/IC1nZrGQblvlQyZoEsDQjY4E9186C',2,'12345678943'),(10,'Ali','customter3@gmail.com','ali','$2a$11$l8ifRNQBtNVnnB5ro4505e7rIEymvQ6MVMurQ1Jn5ZO1zuXjW8xim',2,'12345678943'),(11,'!Ahmad','customt5er@gmail.com','ahmad','$2a$11$e0cReFjb5iQ0wQOMq8T.rOPXBhzMXdfjoazERSqM/PXqLp9hQMirq',2,'12345678943'),(12,'!Ahmed','customte6r@gmail.com','ahmed','$2a$11$fjvoxNjBm4VtU14uyJ/W4OvFRCzcJiEkMj3CTk2pusbs3EXySWOVW',2,'12345678943'),(13,'Cust','customte7r@gmail.com','cust','$2a$11$3Eof5FyafcVwTkJ/QWcBwuB49HRU5Mmky02PDfufXOQ0y0LIm0lQy',3,'12312312312'),(14,'Emp','employe8e@gmail.com','emp','$2a$11$HyoEu2kIzhN6kVJSMhm0zuZ1PKjcZ/HUd4BAt2p.BLgLN7uyaSqla',2,'34534534534'),(15,'Emp','Aslam@gmail.com','Aslam','$2a$11$KzpVM7TaV2MpHKvJq9AUt.Y3NRjcPU0DZkdZh0QEC2pE4sjpAhiJS',3,'23423423423');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `vehicle`
--

DROP TABLE IF EXISTS `vehicle`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `vehicle` (
  `vehicle_id` int NOT NULL AUTO_INCREMENT,
  `name` varchar(100) NOT NULL,
  `model` varchar(50) NOT NULL,
  `price` decimal(10,2) NOT NULL,
  `category_id` int NOT NULL,
  `stock_qty` int DEFAULT '0',
  PRIMARY KEY (`vehicle_id`),
  KEY `category_id` (`category_id`),
  CONSTRAINT `vehicle_ibfk_1` FOREIGN KEY (`category_id`) REFERENCES `vehicle_category` (`category_id`),
  CONSTRAINT `vehicle_chk_1` CHECK ((`price` > 0)),
  CONSTRAINT `vehicle_chk_2` CHECK ((`stock_qty` >= 0))
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `vehicle`
--

LOCK TABLES `vehicle` WRITE;
/*!40000 ALTER TABLE `vehicle` DISABLE KEYS */;
INSERT INTO `vehicle` VALUES (6,'Cultus','GN-23',699999.00,10,8),(7,'Lamborghini','LB-25',7999999.00,3,5),(8,'Haval','HB-34',6500000.00,9,4);
/*!40000 ALTER TABLE `vehicle` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `vehicle_category`
--

DROP TABLE IF EXISTS `vehicle_category`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `vehicle_category` (
  `category_id` int NOT NULL AUTO_INCREMENT,
  `category_name` varchar(100) NOT NULL,
  `description` varchar(255) DEFAULT NULL,
  PRIMARY KEY (`category_id`),
  UNIQUE KEY `category_name` (`category_name`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `vehicle_category`
--

LOCK TABLES `vehicle_category` WRITE;
/*!40000 ALTER TABLE `vehicle_category` DISABLE KEYS */;
INSERT INTO `vehicle_category` VALUES (1,'Sedan','4-door passenger car'),(2,'SUV','Sport Utility Vehicle (large & tall)'),(3,'Hatchback','Small car with rear hatch door'),(4,'Truck','Vehicle designed for heavy loads'),(5,'Coupe','2-door sporty passenger car'),(6,'Convertible','Car with a retractable roof'),(7,'Van','Large vehicle for people or cargo'),(8,'Electric','Fully electric-powered vehicle'),(9,'Hybrid','Combines fuel engine and electric'),(10,'Pickup','Light-duty truck with open back');
/*!40000 ALTER TABLE `vehicle_category` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Temporary view structure for view `view_order_details`
--

DROP TABLE IF EXISTS `view_order_details`;
/*!50001 DROP VIEW IF EXISTS `view_order_details`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `view_order_details` AS SELECT 
 1 AS `order_id`,
 1 AS `Name`,
 1 AS `vehicle_name`,
 1 AS `model`,
 1 AS `order_date`,
 1 AS `Status`,
 1 AS `quantity`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `view_vehicle_details`
--

DROP TABLE IF EXISTS `view_vehicle_details`;
/*!50001 DROP VIEW IF EXISTS `view_vehicle_details`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `view_vehicle_details` AS SELECT 
 1 AS `vehicle_id`,
 1 AS `name`,
 1 AS `model`,
 1 AS `price`,
 1 AS `category_name`,
 1 AS `stock_qty`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_order_details`
--

DROP TABLE IF EXISTS `vw_order_details`;
/*!50001 DROP VIEW IF EXISTS `vw_order_details`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_order_details` AS SELECT 
 1 AS `order_id`,
 1 AS `client_name`,
 1 AS `vehicle_name`,
 1 AS `model`,
 1 AS `order_date`,
 1 AS `status`,
 1 AS `quantity`*/;
SET character_set_client = @saved_cs_client;

--
-- Temporary view structure for view `vw_unpaid_payments`
--

DROP TABLE IF EXISTS `vw_unpaid_payments`;
/*!50001 DROP VIEW IF EXISTS `vw_unpaid_payments`*/;
SET @saved_cs_client     = @@character_set_client;
/*!50503 SET character_set_client = utf8mb4 */;
/*!50001 CREATE VIEW `vw_unpaid_payments` AS SELECT 
 1 AS `payment_id`,
 1 AS `order_id`,
 1 AS `client_name`,
 1 AS `amount`,
 1 AS `date`,
 1 AS `from`,
 1 AS `to`,
 1 AS `status`*/;
SET character_set_client = @saved_cs_client;

--
-- Final view structure for view `view_order_details`
--

/*!50001 DROP VIEW IF EXISTS `view_order_details`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `view_order_details` AS select `o`.`order_id` AS `order_id`,`u`.`name` AS `Name`,`v`.`name` AS `vehicle_name`,`v`.`model` AS `model`,`o`.`order_date` AS `order_date`,`l`.`value` AS `Status`,`o`.`quantity` AS `quantity` from (((`order` `o` join `users` `u` on((`u`.`user_id` = `o`.`client_id`))) join `vehicle` `v` on((`v`.`vehicle_id` = `o`.`vehicle_id`))) join `lookup` `l` on((`l`.`lookup_id` = `o`.`status_id`))) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `view_vehicle_details`
--

/*!50001 DROP VIEW IF EXISTS `view_vehicle_details`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `view_vehicle_details` AS select `v`.`vehicle_id` AS `vehicle_id`,`v`.`name` AS `name`,`v`.`model` AS `model`,`v`.`price` AS `price`,`vc`.`category_name` AS `category_name`,`v`.`stock_qty` AS `stock_qty` from (`vehicle` `v` join `vehicle_category` `vc` on((`vc`.`category_id` = `v`.`category_id`))) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_order_details`
--

/*!50001 DROP VIEW IF EXISTS `vw_order_details`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_order_details` AS select `o`.`order_id` AS `order_id`,`u`.`name` AS `client_name`,`v`.`name` AS `vehicle_name`,`v`.`model` AS `model`,`o`.`order_date` AS `order_date`,`l`.`value` AS `status`,`o`.`quantity` AS `quantity` from (((`order` `o` join `users` `u` on((`u`.`user_id` = `o`.`client_id`))) join `vehicle` `v` on((`v`.`vehicle_id` = `o`.`vehicle_id`))) join `lookup` `l` on((`l`.`lookup_id` = `o`.`status_id`))) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;

--
-- Final view structure for view `vw_unpaid_payments`
--

/*!50001 DROP VIEW IF EXISTS `vw_unpaid_payments`*/;
/*!50001 SET @saved_cs_client          = @@character_set_client */;
/*!50001 SET @saved_cs_results         = @@character_set_results */;
/*!50001 SET @saved_col_connection     = @@collation_connection */;
/*!50001 SET character_set_client      = utf8mb4 */;
/*!50001 SET character_set_results     = utf8mb4 */;
/*!50001 SET collation_connection      = utf8mb4_0900_ai_ci */;
/*!50001 CREATE ALGORITHM=UNDEFINED */
/*!50013 DEFINER=`root`@`localhost` SQL SECURITY DEFINER */
/*!50001 VIEW `vw_unpaid_payments` AS select `p`.`payment_id` AS `payment_id`,`p`.`order_id` AS `order_id`,`u`.`name` AS `client_name`,`p`.`amount` AS `amount`,`p`.`date` AS `date`,`p`.`from` AS `from`,`p`.`to` AS `to`,`l`.`value` AS `status` from ((`payment` `p` join `users` `u` on((`p`.`client_id` = `u`.`user_id`))) join `lookup` `l` on((`p`.`status_id` = `l`.`lookup_id`))) where ((`l`.`type` = 'payment_status') and (`l`.`value` = 'Unpaid')) */;
/*!50001 SET character_set_client      = @saved_cs_client */;
/*!50001 SET character_set_results     = @saved_cs_results */;
/*!50001 SET collation_connection      = @saved_col_connection */;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-06-10 15:05:10
