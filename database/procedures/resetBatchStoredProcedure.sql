DROP PROCEDURE IF EXISTS usp_testingResetBatchData;

DELIMITER $$

CREATE PROCEDURE usp_testingResetBatchData()
BEGIN

    SET FOREIGN_KEY_CHECKS = 0;
    SET SQL_SAFE_UPDATES = 0;

    DELETE FROM batch;

    INSERT INTO batch
        (batch_id, recipe_id, equipment_id, volume,
         scheduled_start_date, estimated_finish_date, notes)
    VALUES
        (1, 1, 1, 5,
         '2026-12-01', '2026-12-05',
         'Volume is in gallons.');

    SET FOREIGN_KEY_CHECKS = 1;
    SET SQL_SAFE_UPDATES = 1;

END$$

DELIMITER ;
