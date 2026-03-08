USE [master]
GO
/****** Object:  Database [ms_inventory]    Script Date: 3/8/2026 6:22:52 PM ******/
CREATE DATABASE [ms_inventory]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'ms_inventory', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.SQLEXPRESS\MSSQL\DATA\ms_inventory.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'ms_inventory_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.SQLEXPRESS\MSSQL\DATA\ms_inventory_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [ms_inventory] SET COMPATIBILITY_LEVEL = 170
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [ms_inventory].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [ms_inventory] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [ms_inventory] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [ms_inventory] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [ms_inventory] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [ms_inventory] SET ARITHABORT OFF 
GO
ALTER DATABASE [ms_inventory] SET AUTO_CLOSE ON 
GO
ALTER DATABASE [ms_inventory] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [ms_inventory] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [ms_inventory] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [ms_inventory] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [ms_inventory] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [ms_inventory] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [ms_inventory] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [ms_inventory] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [ms_inventory] SET  ENABLE_BROKER 
GO
ALTER DATABASE [ms_inventory] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [ms_inventory] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [ms_inventory] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [ms_inventory] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [ms_inventory] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [ms_inventory] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [ms_inventory] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [ms_inventory] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [ms_inventory] SET  MULTI_USER 
GO
ALTER DATABASE [ms_inventory] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [ms_inventory] SET DB_CHAINING OFF 
GO
ALTER DATABASE [ms_inventory] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [ms_inventory] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [ms_inventory] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [ms_inventory] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [ms_inventory] SET OPTIMIZED_LOCKING = OFF 
GO
ALTER DATABASE [ms_inventory] SET QUERY_STORE = ON
GO
ALTER DATABASE [ms_inventory] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [ms_inventory]
GO
/****** Object:  Table [dbo].[categories]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[categories](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[name] [nvarchar](255) NOT NULL,
	[parent_id] [int] NULL,
	[is_active] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[current_inventory]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[current_inventory](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[product_id] [int] NULL,
	[location_id] [int] NULL,
	[lot_id] [int] NULL,
	[quantity] [decimal](18, 3) NULL,
	[reserved_quantity] [decimal](18, 3) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[customers]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[customers](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[customer_code] [varchar](50) NOT NULL,
	[customer_name] [varchar](255) NOT NULL,
	[phone] [varchar](50) NULL,
	[email] [varchar](255) NULL,
	[address] [varchar](255) NULL,
	[is_active] [bit] NULL,
	[created_at] [datetime2](7) NULL,
	[updated_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[inventory_adjustment_items]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[inventory_adjustment_items](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[adjustment_id] [int] NULL,
	[product_id] [int] NULL,
	[location_id] [int] NULL,
	[lot_id] [int] NULL,
	[system_qty] [decimal](18, 3) NULL,
	[counted_qty] [decimal](18, 3) NULL,
	[difference_qty] [decimal](18, 3) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[inventory_adjustments]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[inventory_adjustments](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[adjustment_no] [nvarchar](255) NULL,
	[status] [nvarchar](255) NULL,
	[created_at] [datetime2](7) NULL,
	[completed_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[locations]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[locations](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[name] [nvarchar](255) NULL,
	[type] [nvarchar](255) NULL,
	[parent_id] [int] NULL,
	[is_active] [bit] NULL,
	[warehouse_id] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[product_lots]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[product_lots](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[product_id] [int] NULL,
	[lot_number] [nvarchar](255) NULL,
	[expiration_date] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[products]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[products](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[name] [nvarchar](255) NOT NULL,
	[code] [nvarchar](255) NOT NULL,
	[product_type] [nvarchar](255) NULL,
	[base_uom_id] [int] NOT NULL,
	[purchase_uom_id] [int] NULL,
	[category_id] [int] NULL,
	[sale_price] [decimal](18, 2) NULL,
	[stock_price] [decimal](18, 2) NULL,
	[is_active] [bit] NULL,
	[created_at] [datetime2](7) NULL,
	[updated_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[purchase_order_items]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[purchase_order_items](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[purchase_order_id] [int] NULL,
	[product_id] [int] NULL,
	[ordered_qty] [decimal](18, 3) NULL,
	[received_qty] [decimal](18, 3) NULL,
	[unit_price] [decimal](18, 2) NULL,
	[subtotal] [decimal](18, 2) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[purchase_orders]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[purchase_orders](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[supplier_id] [int] NOT NULL,
	[status] [nvarchar](255) NULL,
	[created_at] [datetime2](7) NULL,
	[confirmed_at] [datetime2](7) NULL,
	[completed_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[reordering_rules]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[reordering_rules](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[product_id] [int] NULL,
	[location_id] [int] NULL,
	[min_qty] [decimal](18, 3) NULL,
	[max_qty] [decimal](18, 3) NULL,
	[trigger_type] [nvarchar](255) NULL,
	[is_active] [bit] NULL,
	[created_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[sale_order_items]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[sale_order_items](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[sale_order_id] [int] NOT NULL,
	[product_id] [int] NOT NULL,
	[ordered_qty] [decimal](18, 3) NOT NULL,
	[shipped_qty] [decimal](18, 3) NULL,
	[unit_price] [decimal](18, 2) NOT NULL,
	[subtotal] [decimal](18, 2) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[sale_orders]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[sale_orders](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[order_no] [varchar](50) NOT NULL,
	[customer_id] [int] NOT NULL,
	[status] [varchar](30) NULL,
	[total_amount] [decimal](18, 2) NULL,
	[created_at] [datetime2](7) NULL,
	[confirmed_at] [datetime2](7) NULL,
	[completed_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[stock_documents]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[stock_documents](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[document_no] [nvarchar](255) NULL,
	[document_type] [nvarchar](255) NULL,
	[reference_type] [nvarchar](255) NULL,
	[reference_id] [int] NULL,
	[origin] [nvarchar](255) NULL,
	[from_location_id] [int] NULL,
	[to_location_id] [int] NULL,
	[status] [nvarchar](255) NULL,
	[created_at] [datetime2](7) NULL,
	[completed_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[stock_transactions]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[stock_transactions](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[document_id] [int] NULL,
	[product_id] [int] NULL,
	[uom_id] [int] NULL,
	[from_location_id] [int] NULL,
	[to_location_id] [int] NULL,
	[planned_qty] [decimal](18, 3) NULL,
	[actual_qty] [decimal](18, 3) NULL,
	[reserved_qty] [decimal](18, 3) NULL,
	[lot_id] [int] NULL,
	[transaction_type] [nvarchar](255) NULL,
	[status] [nvarchar](255) NULL,
	[created_at] [datetime2](7) NULL,
	[completed_at] [datetime2](7) NULL,
	[planned_date] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[suppliers]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[suppliers](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[name] [nvarchar](255) NOT NULL,
	[contact_person] [nvarchar](255) NULL,
	[phone] [nvarchar](255) NULL,
	[email] [nvarchar](255) NULL,
	[address] [nvarchar](255) NULL,
	[is_active] [bit] NULL,
	[created_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[transfer_order_items]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[transfer_order_items](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[transfer_order_id] [int] NOT NULL,
	[product_id] [int] NOT NULL,
	[requested_qty] [decimal](18, 3) NULL,
	[transferred_qty] [decimal](18, 3) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[transfer_orders]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[transfer_orders](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[transfer_no] [varchar](50) NOT NULL,
	[from_location_id] [int] NOT NULL,
	[to_location_id] [int] NOT NULL,
	[status] [varchar](30) NULL,
	[created_at] [datetime2](7) NULL,
	[confirmed_at] [datetime2](7) NULL,
	[completed_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[uom]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[uom](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[name] [nvarchar](255) NULL,
	[category] [nvarchar](255) NULL,
	[conversion_ratio] [decimal](18, 6) NULL,
	[is_base_unit] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[warehouses]    Script Date: 3/8/2026 6:22:52 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[warehouses](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[warehouse_code] [nvarchar](50) NOT NULL,
	[name] [nvarchar](255) NOT NULL,
	[address] [nvarchar](500) NULL,
	[phone] [nvarchar](50) NULL,
	[email] [nvarchar](255) NULL,
	[manager_name] [nvarchar](255) NULL,
	[warehouse_type] [nvarchar](100) NULL,
	[area_sqm] [decimal](18, 2) NULL,
	[is_active] [bit] NULL,
	[notes] [nvarchar](max) NULL,
	[created_at] [datetime2](7) NULL,
	[updated_at] [datetime2](7) NULL,
PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
