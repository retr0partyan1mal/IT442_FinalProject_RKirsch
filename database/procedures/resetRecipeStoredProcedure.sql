DELIMITER $$
CREATE DEFINER=`root`@`localhost` PROCEDURE `usp_testingResetRecipeData`()
BEGIN

-- disable foreign key constraints first
	set foreign_key_checks=0;
    set sql_safe_updates=0;
	delete from Recipe;

INSERT INTO `recipe` VALUES (1,'Fuzzy Tales Juicy IPA',1,NULL,133,37.8541178,'Marty & Kip',60,50.9453336,72,1,1.066,1.015,5.1,6.7,32.4,1,NULL,NULL,NULL,NULL,16),
	(2,'Krampus\' Special Sauce',1,NULL,70,37.8541178,'Marty & Kip',75,52.8380395,72,2,1.101,1.042,37.5,8,53.4,1,NULL,NULL,NULL,NULL,18),
	(3,'Cascade Orange Pale Ale',1,NULL,136,41.6395296,'Marty & Kip',75,45.7403924,72,2,1.059,1.013,5.4,6.1,60.9,NULL,NULL,NULL,NULL,NULL,15),
	(4,'Citra-Motu Magic Haze',1,NULL,133,37.8541178,'Marty & Kip',60,47.6520253,72,1,1.07,1.017,5.4,7,31.1,NULL,NULL,NULL,NULL,NULL,16);
    
-- enable foreign key constraints
	set foreign_key_checks=1;
	set sql_safe_updates=1;
END$$
DELIMITER ;