DELIMITER $$
CREATE DEFINER=`root`@`localhost` PROCEDURE `usp_testingResetBatchData`()
BEGIN

-- disable foreign key constraints first
	set foreign_key_checks=0;
    set sql_safe_updates=0;
	delete from Batch;

INSERT Batch (batch_id, recipe_id, equipment_id, volume, scheduled_start_date, estimated_finish_date, notes) VALUES (1, 1, 1, 5, '2026-12-01', '2026-12-05', "Volume is in gallons.");
    
-- enable foreign key constraints
	set foreign_key_checks=1;
	set sql_safe_updates=1;
END$$
DELIMITER ;
