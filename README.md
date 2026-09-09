# Retail Bike Stock Tracking System

A Windows Forms desktop application for managing bicycle retail inventory, built with C# .NET Framework 4.8.1. The system provides comprehensive stock tracking, user management, transaction logging, and reporting capabilities with role-based access control.

## Overview

**Retail Bike Stock Tracking System** is a capstone project designed for bicycle retail businesses to manage their inventory efficiently. It tracks whole bikes, bike parts, and accessories through a modern UI built with ReaLTaiizor controls, backed by a local SQL Server database (LocalDB).

### Key Highlights

- **Multi-role Authentication**: Admin, Owner, Staff, and Mechanic roles with granular permissions
- **Real-time Dashboard**: Live inventory statistics with low-stock/out-of-stock alerts
- **Transaction Logging**: Complete audit trail with batch grouping for stock-in/out operations
- **PDF Export**: Professional report generation using iText 7
- **Responsive UI**: Collapsible sidebar, real-time clock, and modern styling

---

## Core Functionalities

### 1. Authentication & Security
- **Login System**: Username/password authentication against local database
- **Brute-force Protection**: 3 failed attempts triggers 30-second lockout
- **Session Management**: Global variables track current user ID and username
- **Role-Based Access Control (RBAC)**: Four distinct roles with different capabilities

| Role | Dashboard | Search | Low Stock | No Stock | Logs | Accounts | Edit Products |
|------|-----------|--------|-----------|----------|------|----------|---------------|
| Admin | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Owner | ✓ | ✓ | ✓ | ✓ | ✓ | ✗ | ✓ |
| Staff | ✓ | ✓ | ✗ | ✗ | ✓ | ✗ | ✗ |
| Mechanic | ✓ | ✓ | ✗ | ✗ | ✗ | ✗ | ✗ |

### 2. Inventory Management
- **Product Categories**:
  - **Whole Bikes**: Mountain, Road, Fixie, Gravel, Kids, Folding, BMX, Electric, Fat
  - **Bike Parts**: Framesets, Cockpit, Wheelsets, Drivetrain, Braking System, Miscellaneous
  - **Accessories**: Safety Gear, Bike Attachments, Security, Storage, Maintenance, Miscellaneous
- **Stock Operations**: Stock-in (receive inventory) and Stock-out (sales/usage) with quantity validation
- **Multi-select Support**: Process multiple products in a single transaction
- **Real-time Validation**: Prevents stock-out of zero-stock items; warns on over-deduction

### 3. Dashboard & Navigation
- **Home View**: Complete product grid with live stats (Total Items, Low Stock, No Stock)
- **Search/Filter**: Category → SubCategory cascading dropdowns with dynamic filtering
- **Low Stock View**: Items with 1-2 units remaining
- **No Stock View**: Items at zero inventory (stock-in only)
- **Transaction Logs**: Full audit trail with batch reference, filtering, and double-click detail view
- **Accounts Management**: User creation (Admin only) with role assignment

### 4. Transaction Processing
- **Batch Grouping**: Each multi-product transaction gets a unique BatchID (GUID)
- **Atomic Operations**: SQL transactions ensure all-or-nothing updates
- **Audit Fields**: UserID, ProductID, ActionType, Quantity, UnitPrice, TotalPrice, LogDate, Description, BatchID
- **Auto-calculation**: Real-time total computation (Quantity × UnitPrice)

### 5. Reporting & Export
- **PDF Generation**: Professional reports using iText 7 (iText 9.7.0)
- **Customizable Export**: Select individual logs, entire batches, or all logs
- **Report Features**: Header with metadata, zebra-striped tables, signature blocks, record counts
- **Page Format**: US Letter with proper margins

### 6. Data Management
- **Log Cleanup**: Delete selected logs, entire batches, or all logs with confirmation prompts
- **Product Editing**: Inline grid editing with category-dependent subcategory dropdowns
- **Transaction Safety**: Parameterized queries prevent SQL injection

---

## Technical Architecture

### Technology Stack

| Layer | Technology |
|-------|------------|
| **Framework** | .NET Framework 4.8.1 |
| **UI Framework** | Windows Forms (WinForms) |
| **UI Library** | ReaLTaiizor 3.8.2.1 (Modern themed controls) |
| **Database** | SQL Server LocalDB (`.mdf` file) |
| **Data Access** | ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`) |
| **PDF Generation** | iText 7 (9.7.0) - Kernel, Layout, IO, Forms, Sign, SVG |
| **JSON** | Newtonsoft.Json 13.0.4 |
| **DI/Logging** | Microsoft.Extensions.* (DependencyInjection, Logging, Options) |
| **Cryptography** | BouncyCastle, System.Security.Cryptography |

### Project Structure

```
Capstone_Montalan/
├── Program.cs                 # Application entry point
├── GlobalVariables.cs         # Session state (userID, username)
├── DB.cs                      # Centralized data access layer
├── loginpage.cs              # Authentication form
├── Dashboard.cs              # Main application window (1400+ lines)
├── Forms/
│   ├── AddAcc.cs             # Create user account (Admin)
│   ├── EditAcc.cs            # Edit existing account
│   ├── EditProduct.cs        # Multi-product inline editor
│   ├── LogInfoForm.cs        # Stock-in/out transaction form
│   ├── ExportForm.cs         # PDF report generator
│   ├── LogsFullDetails.cs    # Detailed log view
│   └── [Validation Dialogs]  # ProductNoSelect, ClearPrompt, etc.
├── Resources/
│   ├── InventoryDB.mdf       # LocalDB database file
│   ├── InventoryDB_log.ldf   # Database log
│   └── JFM.ico               # Application icon
└── Packages/                 # NuGet dependencies
```

### Database Schema (Inferred)

**Users Table**
- UserID (PK), Username, Password, Role

**Products Table**
- ProductID (PK), ProductName, Category, SubCategory, Price, Stocks, ImagePath

**Logs Table**
- LogID (PK), UserID (FK), ProductID (FK), ActionType, Quantity, UnitPrice, TotalPrice, LogDate, LogDescription, BatchID (GUID)

### Data Access Pattern (DB.cs)

The `DB` static class provides five core methods:

```csharp
// 1. Simple query → DataTable
GetTable(string query)

// 2. Parameterized query → DataTable (secure)
GetTable(string query, SqlParameter[] parameters)

// 3. Non-query execution (INSERT/UPDATE/DELETE)
ExecuteNonQuery(string query, SqlParameter[] parameters = null)

// 4. Scalar result (COUNT, MAX, etc.)
ExecuteScalar(string query, SqlParameter[] parameters = null)

// 5. Multi-statement transaction
ExecuteTransaction(string[] queries, SqlParameter[][] parameterList)
```

All methods use the same connection string pointing to `|DataDirectory|\InventoryDB.mdf`.

### UI Architecture

- **Single Main Form**: `Dashboard` acts as the MDI-like container with panel switching
- **Sidebar Navigation**: Six panels (Home, Search, Low Stock, No Stock, Logs, Accounts) shown/hidden via `ShowPanel()`
- **Active Button Indicator**: Visual feedback via `SetActiveButton()`
- **Collapsible Sidebar**: Animated width transition (77px ↔ 305px)
- **Consistent Grid Styling**: Shared `Setup*GridStyle()` methods enforce uniform appearance

---

## User Interface Capabilities

### Login Screen
- Clean split-layout design with branding
- Real-time lockout countdown display
- Enter-key support for password field

### Main Dashboard
- **Top Bar**: Real-time clock (hh:mm:ss tt), date (MM/dd/yyyy), logged-in username
- **Sidebar**: Collapsible with icon-only mode; 6 navigation buttons
- **Home Panel**: Stats cards + full product DataGridView
- **Search Panel**: Cascading Category→SubCategory dropdowns, filter button, edit product button
- **Low/No Stock Panels**: Filtered grids with contextual stock-in/out buttons
- **Logs Panel**: Category/SubCategory filter, toggleable filter button, Export/Clear actions, double-click for details
- **Accounts Panel**: User grid, Add Account button (Admin only)

### Transaction Form (LogInfoForm)
- Visual indicator: Green (Stock-in) / Red (Stock-out)
- Auto-populated: User, Date/Time, Action Type
- Editable Quantity column with numeric-only input
- Live total calculation
- Description field for notes
- Validation: Positive quantity, stock availability check

### Export Form
- Preview grid with removable rows
- Professional PDF output with:
  - Branded header (title, generated by, timestamp)
  - Zebra-striped data table
  - Signature blocks (Prepared By / Approved By)
  - Record count footer

### Validation Dialogs
- **ProductNoSelect**: "Please select at least one product"
- **StockoutZeroStock**: "Cannot stockout 0-stock items"
- **LogInfoFormNoQuantity**: "Enter valid quantity for all items"
- **ClearPrompt**: Selected / Batch / All logs
- **ExportPrompt**: Selected / Batch logs
- **AddAccEmptyField / AddAccPassNoMatch / AddAccSuccess**: Account creation feedback

---

## Installation & Setup

### Prerequisites
- Windows 10/11
- .NET Framework 4.8.1 Runtime
- SQL Server LocalDB (installed with Visual Studio or separately)

### Build & Run
1. Open `Capstone_Montalan.slnx` in Visual Studio 2022
2. Restore NuGet packages (automatic on build)
3. Build solution (Debug or Release)
4. Run - the app starts at `loginpage.cs`

### Database
- `InventoryDB.mdf` and `InventoryDB_log.ldf` are copied to output directory on build (`CopyToOutputDirectory: PreserveNewest`)
- Connection string uses `|DataDirectory|` substitution for portability

### Default Credentials
Configure in the `Users` table of `InventoryDB.mdf`:
- Roles: `admin`, `owner`, `staff`, `mechanic`
- Passwords stored as plain text (consider hashing for production)

---

## Key Implementation Details

### Role-Based UI Rendering
```csharp
// Dashboard.cs:176-219
private void RBACFunctionality()
{
    string role = currentUserRole?.Trim().ToLower() ?? "";
    if (role == "admin") return; // Full access
    
    if (role == "owner") { accountsbtn.Visible = false; }
    else if (role == "staff") { /* hide accounts, low/no stock, edit */ }
    else if (role == "mechanic") { /* hide accounts, low/no stock, logs, edit */ }
}
```

### Batch Transaction Processing
```csharp
// LogInfoForm.cs:195-250
using (SqlTransaction transaction = con.BeginTransaction())
{
    foreach (row in grid)
    {
        // Update Products stock
        // Insert into Logs with same BatchID
    }
    transaction.Commit();
}
```

### Dynamic SubCategory Dropdowns
```csharp
// EditProduct.cs:93-110
private void PopulateSubCategoryCell(DataGridViewComboBoxCell cell, string category)
{
    switch (category)
    {
        case "Whole Bikes": cell.Items.AddRange([...]); break;
        case "Bike Parts": cell.Items.AddRange([...]); break;
        case "Accessories": cell.Items.AddRange([...]); break;
    }
}
```

### Secure Parameterized Queries
All database operations in `DB.cs` and forms use `SqlParameter` arrays - no string concatenation for user input.

---

## Future Enhancements

- [ ] Password hashing (BCrypt/Argon2) instead of plain text
- [ ] Product image support (ImagePath column exists)
- [ ] Barcode/QR code scanning for stock operations
- [ ] Supplier management module
- [ ] Purchase order generation
- [ ] Sales analytics dashboard (charts via LiveCharts or similar)
- [ ] Multi-location inventory support
- [ ] Automated low-stock email notifications
- [ ] Unit/Integration test coverage
- [ ] Migration to .NET 8+ with EF Core

---

## License

Capstone Project - Educational Use

---

## Author

**Montalan** - Capstone Project