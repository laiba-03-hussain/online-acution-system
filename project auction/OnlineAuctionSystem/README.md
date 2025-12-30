# Online Auction System - Complete ASP.NET Core MVC Project

## 🎯 Project Overview
A full-featured online auction system built with ASP.NET Core MVC (.NET 8), Entity Framework Core, SQL Server, and Bootstrap 5. The application allows users to buy and sell items through an auction-based bidding system.

## ✨ Key Features

### User Features
- **User authentication** with ASP.NET Core Identity (Register/Login)
- **Search functionality** - Case-insensitive search across item titles and descriptions
- **Category browsing** - View items organized by categories
- **Sell items** - Create auction listings with image and document uploads
- **Bid on items** - Place bids with automatic validation
- **View auctions** - See active auctions with time remaining
- **Notifications** - Receive notifications when auctions end
- **User ratings** - Sellers can rate buyers (-5 to +5 scale)
- **Bid history** - View complete bidding history for items

### Admin Features
- **User management** - Block/unblock fraudulent users
- **Category management** - Create new categories and merge existing ones
- **Dashboard** - View system statistics (users, items, bids, categories)

### Technical Features
- **Background service** - Automatically monitors and closes expired auctions
- **File uploads** - Support for images (JPG, PNG, GIF) and documents (PDF, DOC, DOCX)
- **Responsive UI** - Modern Bootstrap 5 design with gradient colors and animations
- **Validation** - Comprehensive server-side and client-side validation
- **Security** - Password requirements, role-based authorization, blocked user checks

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2022
- .NET 8 SDK
- SQL Server (LocalDB or SQL Server Express)

### Installation Steps

1. **Open the project**
   - Open `OnlineAuctionSystem.sln` in Visual Studio 2022

2. **Update database connection** (Optional)
   - Edit `appsettings.json` if you need to change the database connection string
   - Default uses LocalDB: `Server=(localdb)\\mssqllocaldb;Database=OnlineAuctionDb;Trusted_Connection=True;`

3. **Create the database**
   ```bash
   dotnet ef database update
   ```
   
   Or in Visual Studio Package Manager Console:
   ```
   Update-Database
   ```

4. **Run the application**
   - Press F5 in Visual Studio
   - Or run: `dotnet run`

5. **Access the application**
   - Open a browser and navigate to: `https://localhost:5001`

## 👤 Default Admin Account

The system automatically seeds an admin account:
- **Email:** admin@auction.com
- **Password:** Admin@123

Use this account to access admin features.

## 📁 Project Structure

```
OnlineAuctionSystem/
├── Controllers/
│   ├── AccountController.cs       # Authentication (Login/Register)
│   ├── HomeController.cs          # Dashboard and search
│   ├── ItemsController.cs         # Item CRUD operations
│   ├── BidsController.cs          # Bidding functionality
│   ├── CategoriesController.cs    # Category browsing
│   ├── NotificationsController.cs # Notifications
│   ├── RatingsController.cs       # User ratings
│   └── AdminController.cs         # Admin features
├── Models/
│   ├── ApplicationUser.cs         # Extended Identity user
│   ├── Category.cs                # Categories
│   ├── Item.cs                    # Auction items
│   ├── Bid.cs                     # Bids
│   ├── Notification.cs            # Notifications
│   ├── Rating.cs                  # User ratings
│   └── ViewModels/               # ViewModels for forms
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml        # Main layout with Bootstrap 5
│   ├── Account/                   # Login/Register views
│   ├── Home/                      # Dashboard
│   ├── Items/                     # Item management views
│   ├── Categories/                # Category views
│   ├── Notifications/             # Notifications view
│   └── Admin/                     # Admin views
├── Data/
│   ├── ApplicationDbContext.cs    # EF Core DbContext
│   └── DbInitializer.cs          # Database seeding
├── Services/
│   └── AuctionMonitorService.cs  # Background service
└── wwwroot/
    ├── css/site.css               # Custom styles
    └── uploads/                   # File uploads directory
```

## 💾 Database Schema

### Main Tables
- **AspNetUsers** - Extended with Name, Rating, IsBlocked
- **Categories** - Category information
- **Items** - Auction items with all details
- **Bids** - All bids placed
- **Notifications** - User notifications
- **Ratings** - User ratings (seller rates buyer)

### Key Relationships
- User → Items (One-to-Many): A user can sell multiple items
- Item → Bids (One-to-Many): An item can have multiple bids
- Item → Category (Many-to-One): Items belong to categories
- User → Notifications (One-to-Many): Users have notifications
- Item → Ratings (One-to-Many): Items can have ratings

## 🎨 UI Features

- **Modern gradient navigation** - Purple gradient header with smooth transitions
- **Card-based layout** - Items displayed in attractive cards with hover effects
- **Responsive design** - Works on desktop, tablet, and mobile
- **Interactive category cards** - Hover effects with gradient backgrounds
- **Clean forms** - Easy-to-use forms with inline validation
- **Notification badge** - Real-time unread count in navigation
- **Time remaining display** - Shows days, hours, or minutes left in auctions
- **Status badges** - Visual indicators for active/inactive auctions

## 🔒 User Roles & Permissions

### Admin
- Access to Admin Dashboard
- Block/Unblock users
- Create and merge categories
- View all system statistics

### Normal User
- Register and login
- Create auction listings
- Place bids on items
- View notifications
- Rate other users
- Edit own items (limited fields)

## 📋 Business Rules

1. **Bidding Rules**
   - Bids must be higher than current highest bid + bid increment
   - Sellers cannot bid on their own items
   - Only active auctions accept bids
   - Minimum bid must be met

2. **Item Rules**
   - Item titles must be unique
   - Only sellers can edit their items
   - Sellers can only modify description, bid increment, and files (not price/title)

3. **Auction Rules**
   - Auctions automatically close when end date is reached
   - Notifications sent to seller and highest bidder
   - Background service checks every minute for expired auctions

4. **File Upload Rules**
   - Max file size: 10MB
   - Allowed image types: JPG, JPEG, PNG, GIF
   - Allowed document types: PDF, DOC, DOCX

##🛠️ Technologies Used

- **Framework:** ASP.NET Core MVC 8.0
- **ORM:** Entity Framework Core 8.0
- **Database:** SQL Server (LocalDB/SQL Server Express)
- **Authentication:** ASP.NET Core Identity
- **UI Framework:** Bootstrap 5.3
- **Icons:** Bootstrap Icons
- **Fonts:** Google Fonts (Inter)
- **Programming Language:** C# 12

## 🔧 Configuration

### Connection Strings
Edit `appsettings.json` to configure database connection:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=OnlineAuctionDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

### File Upload Settings
Configured in `appsettings.json`:
```json
{
  "FileUpload": {
    "MaxFileSizeInMB": 10,
    "AllowedImageExtensions": [".jpg", ".jpeg", ".png", ".gif"],
    "AllowedDocumentExtensions": [".pdf", ".doc", ".docx"]
  }
}
```

## 🐛 Troubleshooting

### Database Connection Issues
- Ensure SQL Server/LocalDB is running
- Check connection string in `appsettings.json`
- Run migrations: `dotnet ef database update`

### File Upload Not Working
- Verify `wwwroot/uploads/images` and `wwwroot/uploads/documents` folders exist
- Check file size limits
- Ensure file extensions are allowed

### Build Errors
- Clean the solution: `dotnet clean`
- Restore packages: `dotnet restore`
- Rebuild: `dotnet build`

## 📧 Contact & Support

This is a demo project for educational purposes.

---

**Built with ❤️ using ASP.NET Core MVC**
