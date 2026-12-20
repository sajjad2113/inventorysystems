Database scripts for the Inventory Management System.


[script.sql](https://github.com/user-attachments/files/36622192/script.sql)
USE [master]
GO
/****** Object:  Database [WarehouseManagementDB]    Script Date: 12/20/2026 12:31:23 PM ******/
CREATE DATABASE [WarehouseManagementDB]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'WarehouseManagementDB', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.SQLEXPRESS\MSSQL\DATA\WarehouseManagementDB.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'WarehouseManagementDB_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL15.SQLEXPRESS\MSSQL\DATA\WarehouseManagementDB_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT
GO
ALTER DATABASE [WarehouseManagementDB] SaET COMPATIBILITY_LEVEL = 150
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [WarehouseManagementDB].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [WarehouseManagementDB] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET ARITHABORT OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET AUTO_CLOSE ON 
GO
ALTER DATABASE [WarehouseManagementDB] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [WarehouseManagementDB] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [WarehouseManagementDB] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET  ENABLE_BROKER 
GO
ALTER DATABASE [WarehouseManagementDB] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [WarehouseManagementDB] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [WarehouseManagementDB] SET  MULTI_USER 
GO
ALTER DATABASE [WarehouseManagementDB] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [WarehouseManagementDB] SET DB_CHAINING OFF 
GO
ALTER DATABASE [WarehouseManagementDB] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [WarehouseManagementDB] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [WarehouseManagementDB] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [WarehouseManagementDB] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [WarehouseManagementDB] SET QUERY_STORE = OFF
GO
USE [WarehouseManagementDB]
GO
/****** Object:  Table [dbo].[Audit_Log]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Audit_Log](
	[Audit_ID] [int] IDENTITY(1,1) NOT NULL,
	[Table_Name] [varchar](100) NULL,
	[Record_ID] [int] NULL,
	[Action_Type] [varchar](20) NULL,
	[Old_Data] [varchar](max) NULL,
	[New_Data] [varchar](max) NULL,
	[Action_Date] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[Audit_ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Inventory]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Inventory](
	[inventory_id] [int] IDENTITY(1,1) NOT NULL,
	[product_id] [int] NOT NULL,
	[location_id] [int] NOT NULL,
	[quantity_on_hand] [int] NOT NULL,
	[last_updated] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[inventory_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Order_Items]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Order_Items](
	[order_item_id] [int] IDENTITY(1,1) NOT NULL,
	[order_id] [int] NOT NULL,
	[product_id] [int] NOT NULL,
	[quantity] [int] NOT NULL,
	[unit_price] [decimal](10, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[order_item_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Orders]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Orders](
	[order_id] [int] IDENTITY(1,1) NOT NULL,
	[created_by_user_id] [int] NOT NULL,
	[order_date] [datetime2](7) NULL,
	[order_type] [varchar](20) NOT NULL,
	[status] [varchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[order_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Products]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Products](
	[product_id] [int] IDENTITY(1,1) NOT NULL,
	[supplier_id] [int] NOT NULL,
	[product_name] [varchar](100) NOT NULL,
	[description] [varchar](max) NULL,
	[sku] [varchar](50) NOT NULL,
	[category] [varchar](50) NULL,
	[unit_price] [decimal](10, 2) NOT NULL,
	[created_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[product_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[sku] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Shipments]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Shipments](
	[shipment_id] [int] IDENTITY(1,1) NOT NULL,
	[order_id] [int] NOT NULL,
	[tracking_number] [varchar](100) NULL,
	[carrier] [varchar](50) NULL,
	[shipment_date] [datetime2](7) NULL,
	[estimated_delivery] [datetime2](7) NULL,
	[shipment_status] [varchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[shipment_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[order_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[tracking_number] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Suppliers]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Suppliers](
	[supplier_id] [int] IDENTITY(1,1) NOT NULL,
	[supplier_name] [varchar](100) NOT NULL,
	[contact_person] [varchar](100) NULL,
	[phone] [varchar](20) NULL,
	[email] [varchar](100) NULL,
	[address] [varchar](max) NULL,
	[created_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[supplier_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Users]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[user_id] [int] IDENTITY(1,1) NOT NULL,
	[username] [varchar](50) NOT NULL,
	[password_hash] [varchar](255) NOT NULL,
	[full_name] [varchar](100) NOT NULL,
	[role] [varchar](20) NOT NULL,
	[created_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[user_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[username] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Warehouse_Locations]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Warehouse_Locations](
	[location_id] [int] IDENTITY(1,1) NOT NULL,
	[aisle] [varchar](20) NOT NULL,
	[rack] [varchar](20) NOT NULL,
	[shelf] [varchar](20) NOT NULL,
	[bin] [varchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[location_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Warehouse_Location] UNIQUE NONCLUSTERED 
(
	[aisle] ASC,
	[rack] ASC,
	[shelf] ASC,
	[bin] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Audit_Log] ADD  DEFAULT (getdate()) FOR [Action_Date]
GO
ALTER TABLE [dbo].[Inventory] ADD  DEFAULT ((0)) FOR [quantity_on_hand]
GO
ALTER TABLE [dbo].[Inventory] ADD  DEFAULT (getdate()) FOR [last_updated]
GO
ALTER TABLE [dbo].[Orders] ADD  DEFAULT (getdate()) FOR [order_date]
GO
ALTER TABLE [dbo].[Orders] ADD  DEFAULT ('Pending') FOR [status]
GO
ALTER TABLE [dbo].[Products] ADD  DEFAULT (getdate()) FOR [created_at]
GO
ALTER TABLE [dbo].[Shipments] ADD  DEFAULT ('Preparing') FOR [shipment_status]
GO
ALTER TABLE [dbo].[Suppliers] ADD  DEFAULT (getdate()) FOR [created_at]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT ('Staff') FOR [role]
GO
ALTER TABLE [dbo].[Users] ADD  DEFAULT (getdate()) FOR [created_at]
GO
ALTER TABLE [dbo].[Inventory]  WITH CHECK ADD FOREIGN KEY([location_id])
REFERENCES [dbo].[Warehouse_Locations] ([location_id])
ON UPDATE CASCADE
GO
ALTER TABLE [dbo].[Inventory]  WITH CHECK ADD FOREIGN KEY([product_id])
REFERENCES [dbo].[Products] ([product_id])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Order_Items]  WITH CHECK ADD FOREIGN KEY([order_id])
REFERENCES [dbo].[Orders] ([order_id])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Order_Items]  WITH CHECK ADD FOREIGN KEY([product_id])
REFERENCES [dbo].[Products] ([product_id])
ON UPDATE CASCADE
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD FOREIGN KEY([created_by_user_id])
REFERENCES [dbo].[Users] ([user_id])
ON UPDATE CASCADE
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD FOREIGN KEY([supplier_id])
REFERENCES [dbo].[Suppliers] ([supplier_id])
ON UPDATE CASCADE
GO
ALTER TABLE [dbo].[Shipments]  WITH CHECK ADD FOREIGN KEY([order_id])
REFERENCES [dbo].[Orders] ([order_id])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Inventory]  WITH CHECK ADD CHECK  (([quantity_on_hand]>=(0)))
GO
ALTER TABLE [dbo].[Order_Items]  WITH CHECK ADD CHECK  (([quantity]>(0)))
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD CHECK  (([order_type]='Outgoing' OR [order_type]='Incoming'))
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD CHECK  (([status]='Cancelled' OR [status]='Completed' OR [status]='Processing' OR [status]='Pending'))
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD CHECK  (([unit_price]>=(0)))
GO
ALTER TABLE [dbo].[Shipments]  WITH CHECK ADD CHECK  (([shipment_status]='Failed' OR [shipment_status]='Delivered' OR [shipment_status]='In Transit' OR [shipment_status]='Preparing'))
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD CHECK  (([role]='Staff' OR [role]='Admin'))
GO
/****** Object:  StoredProcedure [dbo].[AddInventory]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[AddInventory]
    @Product_ID INT,
    @Location_ID INT,
    @Quantity_On_Hand INT,
    @Last_Updated DATE
AS
BEGIN
    INSERT INTO Inventory
    (Product_ID, Location_ID, Quantity_On_Hand, Last_Updated)
    VALUES
    (@Product_ID, @Location_ID, @Quantity_On_Hand, @Last_Updated);
END;
GO
/****** Object:  StoredProcedure [dbo].[AddOrder]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[AddOrder]
    @created_by_user_id INT,
    @order_date DATETIME2,
    @order_type VARCHAR(50),
    @status VARCHAR(50)
AS
BEGIN
    INSERT INTO Orders
    (created_by_user_id, order_date, order_type, status)
    VALUES
    (@created_by_user_id, @order_date, @order_type, @status);
END;
GO
/****** Object:  StoredProcedure [dbo].[AddOrderItem]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[AddOrderItem]
    @order_id INT,
    @product_id INT,
    @quantity INT,
    @unit_price DECIMAL(10,2)
AS
BEGIN
    INSERT INTO dbo.Order_Items
    (
        order_id,
        product_id,
        quantity,
        unit_price
    )
    VALUES
    (
        @order_id,
        @product_id,
        @quantity,
        @unit_price
    );
END;
GO
/****** Object:  StoredProcedure [dbo].[AddShipment]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[AddShipment]
    @Order_ID INT,
    @Tracking_Number VARCHAR(100),
    @Carrier VARCHAR(100),
    @Shipment_Date DATETIME2,
    @Estimated_Delivery DATETIME2,
    @Shipment_Status VARCHAR(50)
AS
BEGIN
    INSERT INTO dbo.Shipments
    (
        order_id,
        tracking_number,
        carrier,
        shipment_date,
        estimated_delivery,
        shipment_status
    )
    VALUES
    (
        @Order_ID,
        @Tracking_Number,
        @Carrier,
        @Shipment_Date,
        @Estimated_Delivery,
        @Shipment_Status
    );
END;
GO
/****** Object:  StoredProcedure [dbo].[AddUser]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create procedure [dbo].[AddUser]
@username varchar(100),
@password_hash varchar(200)

AS
BEGIN
	IF @username is NULL
	BEGIN
		PRINT 'Name cannot be null'
		Return
	END
	IF EXISTS(Select * from Users WHERE password_hash = @password_hash)
	BEGIN
		PRINT 'Password used by another user'
		Return
	END
END
GO
/****** Object:  StoredProcedure [dbo].[AddUsers]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create procedure [dbo].[AddUsers]
@name varchar(100),
@pass varchar(200)

AS
BEGIN
	IF @name is NULL
	BEGIN
		PRINT 'Name cannot be null'
		Return
	END
	IF EXISTS(Select * from Users WHERE password_hash = @pass)
	BEGIN
		PRINT 'Password used by another user'
		Return
	END
END
GO
/****** Object:  StoredProcedure [dbo].[AddUsser]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create procedure [dbo].[AddUsser]
@user varchar(100),
@pass varchar(200)

AS
BEGIN
	IF @user is NULL
	BEGIN
		PRINT 'Name cannot be null'
		Return
	END
	IF EXISTS(Select * from Users WHERE password_hash = @pass)
	BEGIN
		PRINT 'Password used by another user'
		Return
	END
	  INSERT INTO Users (username, password_hash)
    VALUES (@user, @pass)
END
GO
/****** Object:  StoredProcedure [dbo].[AddUssers]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create procedure [dbo].[AddUssers]
@id int,
@user varchar(100),
@pass varchar(200),
@name varchar(200),
@role varchar(100)
AS
BEGIN
	IF @id is NULL
	BEGIN
		PRINT 'Id must be unique'
		Return
	END
	IF @user is NULL
	BEGIN
		PRINT 'Name cannot be null'
		Return
	END
	IF EXISTS(Select * from Users WHERE password_hash = @pass)
	BEGIN
		PRINT 'Password used by another user'
		Return
	END
	IF EXISTS(Select * from Users WHERE full_name = @name)
	BEGIN
		PRINT 'Name cannont contain numbers'
		Return
	END
	IF EXISTS(Select * from Users WHERE role = @role)
	BEGIN
		PRINT 'Role must be something'
		Return
	END
	  INSERT INTO Users (user_id, username, password_hash, full_name, role)
    VALUES (@id, @user, @pass, @name, @role)
END
GO
/****** Object:  StoredProcedure [dbo].[AddUsserss]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create procedure [dbo].[AddUsserss]
@id int,
@user varchar(100),
@pass varchar(200),
@name varchar(200),
@role varchar(100)
AS
BEGIN
	IF @id is NULL
	BEGIN
		PRINT 'Id must be unique'
		Return
	END
	IF @user is NULL
	BEGIN
		PRINT 'Name cannot be null'
		Return
	END
	IF EXISTS(Select * from Users WHERE password_hash = @pass)
	BEGIN
		PRINT 'Password used by another user'
		Return
	END
	IF @name is NULL
	BEGIN
		PRINT 'Name cannont be empty'
		Return
	END
	IF @role is NULL
	BEGIN
		PRINT 'Role must be something'
		Return
	END
	  INSERT INTO Users (user_id, username, password_hash, full_name, role)
    VALUES (@id, @user, @pass, @name, @role)
END
GO
/****** Object:  StoredProcedure [dbo].[AddUssersss]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create procedure [dbo].[AddUssersss]
@user varchar(100),
@pass varchar(200),
@name varchar(200),
@role varchar(100)
AS
BEGIN
	IF @user is NULL
	BEGIN
		PRINT 'Name cannot be null'
		Return
	END
	IF EXISTS(Select * from Users WHERE password_hash = @pass)
	BEGIN
		PRINT 'Password used by another user'
		Return
	END
	IF @name is NULL
	BEGIN
		PRINT 'Name cannont be empty'
		Return
	END
	IF @role is NULL
	BEGIN
		PRINT 'Role must be something'
		Return
	END
	  INSERT INTO Users (username, password_hash, full_name, role)
    VALUES (@user, @pass, @name, @role)
END
GO
/****** Object:  StoredProcedure [dbo].[AddUssser]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
create procedure [dbo].[AddUssser]
@id int,
@user varchar(100),
@pass varchar(200)

AS
BEGIN
	IF @id is NULL
	BEGIN
		PRINT 'Id must be unique'
		Return
	END
	IF @user is NULL
	BEGIN
		PRINT 'Name cannot be null'
		Return
	END
	IF EXISTS(Select * from Users WHERE password_hash = @pass)
	BEGIN
		PRINT 'Password used by another user'
		Return
	END
	  INSERT INTO Users (username, password_hash)
    VALUES (@user, @pass)
END
GO
/****** Object:  StoredProcedure [dbo].[DeleteInventory]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[DeleteInventory]
    @Inventory_ID INT
AS
BEGIN
    DELETE FROM Inventory
    WHERE Inventory_ID = @Inventory_ID;
END;
GO
/****** Object:  StoredProcedure [dbo].[DeleteOrder]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--delete
CREATE PROCEDURE [dbo].[DeleteOrder]
    @order_id INT
AS
BEGIN
    DELETE FROM Orders
    WHERE order_id = @order_id;
END;
GO
/****** Object:  StoredProcedure [dbo].[DeleteOrderItem]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[DeleteOrderItem]
    @order_item_id INT
AS
BEGIN
    DELETE FROM OrderItems
    WHERE order_item_id = @order_item_id;
END;
GO
/****** Object:  StoredProcedure [dbo].[DeleteShipment]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[DeleteShipment]
    @Shipment_ID INT
AS
BEGIN
    DELETE FROM dbo.Shipments
    WHERE shipment_id = @Shipment_ID;
END;
GO
/****** Object:  StoredProcedure [dbo].[GetAllInventory]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[GetAllInventory]
AS
BEGIN
    SELECT * FROM Inventory;
END;



GO
/****** Object:  StoredProcedure [dbo].[GetAllOrders]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[GetAllOrders]
AS
BEGIN
    SELECT * FROM Orders;
END;
GO
/****** Object:  StoredProcedure [dbo].[GetAllShipments]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[GetAllShipments]
AS
BEGIN
    SELECT * FROM Shipments;
END;
GO
/****** Object:  StoredProcedure [dbo].[UpdateInventory]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[UpdateInventory]
    @Inventory_ID INT,
    @Product_ID INT,
    @Location_ID INT,
    @Quantity_On_Hand INT,
    @Last_Updated DATE
AS
BEGIN
    UPDATE Inventory
    SET Product_ID = @Product_ID,
        Location_ID = @Location_ID,
        Quantity_On_Hand = @Quantity_On_Hand,
        Last_Updated = @Last_Updated
    WHERE Inventory_ID = @Inventory_ID;
END;
GO
/****** Object:  StoredProcedure [dbo].[UpdateOrder]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[UpdateOrder]
    @order_id INT,
    @created_by_user_id INT,
    @order_date DATETIME2,
    @order_type VARCHAR(50),
    @status VARCHAR(50)
AS
BEGIN
    UPDATE Orders
    SET
        created_by_user_id = @created_by_user_id,
        order_date = @order_date,
        order_type = @order_type,
        status = @status
    WHERE order_id = @order_id;
END;

GO
/****** Object:  StoredProcedure [dbo].[UpdateOrderItem]    Script Date: 12/20/2026 12:31:23 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[UpdateOrderItem]
    @order_item_id INT,
    @order_id INT,
    @product_id INT,
    @quantity INT,
    @unit_price DECIMAL(10,2)
AS
BEGIN
    UPDATE dbo.Order_Items
    SET
        order_id = @order_id,
        product_id = @product_id,
        quantity = @quantity,
        unit_price = @unit_price
    WHERE order_item_id = @order_item_id;
END;
GO
USE [master]
GO
ALTER DATABASE [WarehouseManagementDB] SET  READ_WRITE 
GO
