-- AdapterDb PostgreSQL DDL (from AdapterDb.pdm)

CREATE TABLE IF NOT EXISTS "ExInventory" (
    "Id" SERIAL PRIMARY KEY,
    "InventoryCode" VARCHAR(50) NOT NULL,
    "InventoryName" VARCHAR(50) NOT NULL,
    "InventoryModelNo" VARCHAR(100) NOT NULL,
    "InventoryExtCode" VARCHAR(100) NOT NULL,
    "InventoryBrand" VARCHAR(50) NOT NULL,
    "InventoryOrigin" VARCHAR(50) NOT NULL,
    "MainUnit" VARCHAR(50) NOT NULL,
    "StockUnit" VARCHAR(50) NOT NULL,
    "ExchRate" DECIMAL(18,6) NOT NULL,
    "HasBatch" BOOLEAN NOT NULL,
    "HasSN" BOOLEAN NOT NULL,
    "HasGtin" BOOLEAN NOT NULL,
    "HasShelfLife" BOOLEAN NOT NULL,
    "ShelfLifeDays" INT NOT NULL,
    "IsSelf" BOOLEAN NOT NULL,
    "IsPurchase" BOOLEAN NOT NULL,
    "IsOutsourcing" BOOLEAN NOT NULL,
    "IsSale" BOOLEAN NOT NULL,
    "IsEffective" BOOLEAN NOT NULL,
    "EffectiveDate" TIMESTAMP NOT NULL,
    "Memo" VARCHAR(500) NOT NULL,
    "RcdTimestamp" TIMESTAMPTZ NOT NULL,
    "RcdStatus" INT NOT NULL,
    "RcdInfo" VARCHAR(500) NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_INVEX_RCDSTS" ON "ExInventory" ("RcdStatus");

CREATE TABLE IF NOT EXISTS "RxMfgOrder" (
    "Id" SERIAL PRIMARY KEY,
    "MfgOrderType" VARCHAR(50) NOT NULL,
    "AreaCode" VARCHAR(50) NOT NULL,
    "ProdOrderNo" VARCHAR(50) NOT NULL,
    "MfgOrderNo" VARCHAR(50) NOT NULL,
    "MfgOrderStatus" VARCHAR(50) NOT NULL,
    "MfgOrderDate" DATE NOT NULL,
    "ProductCode" VARCHAR(50) NOT NULL,
    "Qty" DECIMAL(18,6) NOT NULL,
    "PlanStartTime" TIMESTAMP NOT NULL,
    "PlanEndTime" TIMESTAMP NOT NULL,
    "Memo" VARCHAR(500) NOT NULL,
    "RcdTimestamp" TIMESTAMPTZ NOT NULL,
    "RcdStatus" INT NOT NULL,
    "RcdInfo" VARCHAR(500) NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_RMO_RCDSTS" ON "RxMfgOrder" ("RcdStatus");

CREATE TABLE IF NOT EXISTS "TxMfgOrder" (
    "Id" SERIAL PRIMARY KEY,
    "MfgOrderType" VARCHAR(50) NOT NULL,
    "AreaCode" VARCHAR(50) NOT NULL,
    "ProdOrderNo" VARCHAR(50) NOT NULL,
    "MfgOrderNo" VARCHAR(50) NOT NULL,
    "MfgOrderStatus" VARCHAR(50) NOT NULL,
    "MfgOrderDate" DATE NOT NULL,
    "ProductCode" VARCHAR(50) NOT NULL,
    "Qty" DECIMAL(18,6) NOT NULL,
    "ActlStartTime" TIMESTAMP NOT NULL,
    "ActlEndTime" TIMESTAMP NOT NULL,
    "Memo" VARCHAR(500) NOT NULL,
    "RcdTimestamp" TIMESTAMPTZ NOT NULL,
    "RcdStatus" INT NOT NULL,
    "RcdInfo" VARCHAR(500) NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_TMO_RCDSTS" ON "TxMfgOrder" ("RcdStatus");

CREATE TABLE IF NOT EXISTS "RxMaterialInfo" (
    "Id" SERIAL PRIMARY KEY,
    "StorageZoneCode" VARCHAR(50) NOT NULL,
    "MfgOrderNo" VARCHAR(50) NOT NULL,
    "AreaCode" VARCHAR(50) NOT NULL,
    "OrderBizType" VARCHAR(50) NOT NULL,
    "OrderNo" VARCHAR(50) NOT NULL,
    "OrderStatus" VARCHAR(50) NOT NULL,
    "OrderDate" DATE NOT NULL,
    "MaterialCode" VARCHAR(50) NOT NULL,
    "BatchNo" VARCHAR(50) NOT NULL,
    "Qty" DECIMAL(18,6) NOT NULL,
    "Memo" VARCHAR(500) NOT NULL,
    "RcdTimestamp" TIMESTAMPTZ NOT NULL,
    "RcdStatus" INT NOT NULL,
    "RcdInfo" VARCHAR(500) NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_RMI_RCDSTS" ON "RxMaterialInfo" ("RcdStatus");

CREATE TABLE IF NOT EXISTS "TxMaterialInfo" (
    "Id" SERIAL PRIMARY KEY,
    "StorageZoneCode" VARCHAR(50) NOT NULL,
    "MfgOrderNo" VARCHAR(50) NOT NULL,
    "AreaCode" VARCHAR(50) NOT NULL,
    "OrderBizType" VARCHAR(50) NOT NULL,
    "OrderNo" VARCHAR(50) NOT NULL,
    "OrderStatus" VARCHAR(50) NOT NULL,
    "OrderDate" DATE NOT NULL,
    "MaterialCode" VARCHAR(50) NOT NULL,
    "BatchNo" VARCHAR(50) NOT NULL,
    "Qty" DECIMAL(18,6) NOT NULL,
    "Memo" VARCHAR(500) NOT NULL,
    "RcdTimestamp" TIMESTAMPTZ NOT NULL,
    "RcdStatus" INT NOT NULL,
    "RcdInfo" VARCHAR(500) NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_TMI_RCDSTS" ON "TxMaterialInfo" ("RcdStatus");

CREATE TABLE IF NOT EXISTS "TxProductInfo" (
    "Id" SERIAL PRIMARY KEY,
    "AreaCode" VARCHAR(50) NOT NULL,
    "StorageZoneCode" VARCHAR(50) NOT NULL,
    "MfgOrderNo" VARCHAR(50) NOT NULL,
    "OrderBizType" VARCHAR(50) NOT NULL,
    "OrderNo" VARCHAR(50) NOT NULL,
    "OrderStatus" VARCHAR(50) NOT NULL,
    "OrderDate" DATE NOT NULL,
    "ProductCode" VARCHAR(50) NOT NULL,
    "Qty" DECIMAL(18,6) NOT NULL,
    "Memo" VARCHAR(500) NOT NULL,
    "RcdTimestamp" TIMESTAMPTZ NOT NULL,
    "RcdStatus" INT NOT NULL,
    "RcdInfo" VARCHAR(500) NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_TPI_RCDSTS" ON "TxProductInfo" ("RcdStatus");

CREATE TABLE IF NOT EXISTS "RxProductInfo" (
    "Id" SERIAL PRIMARY KEY,
    "AreaCode" VARCHAR(50) NOT NULL,
    "StorageZoneCode" VARCHAR(50) NOT NULL,
    "MfgOrderNo" VARCHAR(50) NOT NULL,
    "OrderBizType" VARCHAR(50) NOT NULL,
    "OrderNo" VARCHAR(50) NOT NULL,
    "OrderStatus" VARCHAR(50) NOT NULL,
    "OrderDate" DATE NOT NULL,
    "ProductCode" VARCHAR(50) NOT NULL,
    "Qty" DECIMAL(18,6) NOT NULL,
    "Memo" VARCHAR(500) NOT NULL,
    "RcdTimestamp" TIMESTAMPTZ NOT NULL,
    "RcdStatus" INT NOT NULL,
    "RcdInfo" VARCHAR(500) NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_RPI_RCDSTS" ON "RxProductInfo" ("RcdStatus");

CREATE TABLE IF NOT EXISTS "RxIqcNotification" (
    "Id" SERIAL PRIMARY KEY,
    "StorageZoneCode" VARCHAR(50) NOT NULL,
    "PoNo" VARCHAR(50) NOT NULL,
    "SupplierCode" VARCHAR(50) NOT NULL,
    "OrderBizType" VARCHAR(50) NOT NULL,
    "OrderNo" VARCHAR(50) NOT NULL,
    "OrderStatus" VARCHAR(50) NOT NULL,
    "OrderDate" DATE NOT NULL,
    "InventoryCode" VARCHAR(50) NOT NULL,
    "BatchNo" VARCHAR(50) NOT NULL,
    "Qty" DECIMAL(18,6) NOT NULL,
    "Memo" VARCHAR(500) NOT NULL,
    "RcdTimestamp" TIMESTAMPTZ NOT NULL,
    "RcdStatus" INT NOT NULL,
    "RcdInfo" VARCHAR(500) NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_INTFY_RCDSTS" ON "RxIqcNotification" ("RcdStatus");

CREATE TABLE IF NOT EXISTS "RxOqcNotification" (
    "Id" SERIAL PRIMARY KEY,
    "StorageZoneCode" VARCHAR(50) NOT NULL,
    "SoNo" VARCHAR(50) NOT NULL,
    "CustomerNo" VARCHAR(50) NOT NULL,
    "OrderBizType" VARCHAR(50) NOT NULL,
    "OrderNo" VARCHAR(50) NOT NULL,
    "OrderStatus" VARCHAR(50) NOT NULL,
    "OrderDate" DATE NOT NULL,
    "InventoryCode" VARCHAR(50) NOT NULL,
    "BatchNo" VARCHAR(50) NOT NULL,
    "Qty" DECIMAL(18,6) NOT NULL,
    "Memo" VARCHAR(500) NOT NULL,
    "RcdTimestamp" TIMESTAMPTZ NOT NULL,
    "RcdStatus" INT NOT NULL,
    "RcdInfo" VARCHAR(500) NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_ONTFY_RCDSTS" ON "RxOqcNotification" ("RcdStatus");

CREATE TABLE IF NOT EXISTS "TxIqcResult" (
    "Id" SERIAL PRIMARY KEY,
    "PoNo" VARCHAR(50) NOT NULL,
    "OrderBizType" VARCHAR(50) NOT NULL,
    "OrderNo" VARCHAR(50) NOT NULL,
    "OrderStatus" VARCHAR(50) NOT NULL,
    "OrderDate" DATE NOT NULL,
    "InventoryCode" VARCHAR(50) NOT NULL,
    "Qty" DECIMAL(18,6) NOT NULL,
    "BatchNo" VARCHAR(50) NOT NULL,
    "UnqualifiedQty" DECIMAL(18,6) NOT NULL,
    "IsAcceptable" BOOLEAN NOT NULL,
    "Memo" VARCHAR(500) NOT NULL,
    "RcdTimestamp" TIMESTAMPTZ NOT NULL,
    "RcdStatus" INT NOT NULL,
    "RcdInfo" VARCHAR(500) NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_INTFY_RCDSTS2" ON "TxIqcResult" ("RcdStatus");

CREATE TABLE IF NOT EXISTS "TxOqcResult" (
    "Id" SERIAL PRIMARY KEY,
    "SoNo" VARCHAR(50) NOT NULL,
    "OrderBizType" VARCHAR(50) NOT NULL,
    "OrderNo" VARCHAR(50) NOT NULL,
    "OrderStatus" VARCHAR(50) NOT NULL,
    "OrderDate" DATE NOT NULL,
    "InventoryCode" VARCHAR(50) NOT NULL,
    "Qty" DECIMAL(18,6) NOT NULL,
    "BatchNo" VARCHAR(50) NOT NULL,
    "UnqualifiedQty" DECIMAL(18,6) NOT NULL,
    "IsAcceptable" BOOLEAN NOT NULL,
    "Memo" VARCHAR(500) NOT NULL,
    "RcdTimestamp" TIMESTAMPTZ NOT NULL,
    "RcdStatus" INT NOT NULL,
    "RcdInfo" VARCHAR(500) NOT NULL
);
CREATE INDEX IF NOT EXISTS "IX_ONTFY_RCDSTS2" ON "TxOqcResult" ("RcdStatus");
