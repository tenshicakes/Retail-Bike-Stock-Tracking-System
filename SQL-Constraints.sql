IF OBJECT_ID('CK_Products_NonNegative', 'C') IS NOT NULL
    ALTER TABLE Products DROP CONSTRAINT CK_Products_NonNegative;

ALTER TABLE Products ADD CONSTRAINT CK_Products_NonNegative CHECK (
    Capital >= 0 AND Price >= 0 AND Stocks >= 0
);

IF OBJECT_ID('CK_Logs_NonNegative', 'C') IS NOT NULL
    ALTER TABLE Logs DROP CONSTRAINT CK_Logs_NonNegative;

ALTER TABLE Logs ADD CONSTRAINT CK_Logs_NonNegative CHECK (
    Quantity > 0 AND Capital >= 0 AND UnitPrice >= 0 AND LaborFee >= 0 AND TotalPrice >= 0
);

IF OBJECT_ID('CK_Logs_Action_Transaction', 'C') IS NOT NULL
    ALTER TABLE Logs DROP CONSTRAINT CK_Logs_Action_Transaction;

ALTER TABLE Logs ADD CONSTRAINT CK_Logs_Action_Transaction CHECK (
    (ActionType = 'Stock-in' AND TransactionType IN ('Replenish', 'Return'))
    OR
    (ActionType = 'Stock-out' AND TransactionType IN ('Retail Checkout', 'Repair', 'Damaged / Lost'))
);
GO