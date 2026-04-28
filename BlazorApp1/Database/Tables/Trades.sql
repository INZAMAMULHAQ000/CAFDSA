-- ====================================================
-- STEP 4: CREATE TABLE Trades (MASTER)
-- ====================================================

CREATE TABLE Trades (
    TradeId INT PRIMARY KEY IDENTITY(1,1),
    Name VARCHAR(50) NOT NULL UNIQUE
);

CREATE INDEX IX_Trades_Name ON Trades(Name);
