## 🛠️ Technologies Used

- **Framework**: .NET 8.0
- **UI Framework**: WPF (Windows Presentation Foundation)
- **Language**: C# 12.0
- **Database**: SQLite with Microsoft.Data.Sqlite
- **Architecture**: MVVM (Model-View-ViewModel)
- **Design Pattern**: Repository Pattern

### Key NuGet Packages

- `Microsoft.Data.Sqlite` - SQLite database provider
- Standard .NET 8 WPF libraries

---

## 🔒 Credentials

**Admin Credentials**:

- Username: admin
- Password: admin123

**Visitor Credentials**:

- Email: john@example.com
- Password: password123

- Email: jane@example.com
- Password: password123

---

## 🔧 Troubleshooting

### Database Issues

**Problem**: Database not found or connection errors

**Solution**:

- The database is auto-created on first run in the `Data` folder
- Location: `bin/Debug/net8.0-windows/Data/OBHP.db`
- Delete the `OBHP.db` file to reset and re-seed the database

### Login Issues

**Problem**: Cannot log in with provided credentials

**Solution**:

1. Ensure the database has been initialized (check for `OBHP.db` in Data folder)
2. Try deleting the database file and restarting the application
3. Check the Output window in Visual Studio for error messages

### Build Errors

**Problem**: Build fails with missing references

**Solution**:

1. Clean the solution: **Build → Clean Solution**
2. Restore NuGet packages: Right-click solution → **Restore NuGet Packages**
3. Rebuild: **Build → Rebuild Solution**

### Application Won't Start

**Problem**: Application crashes on startup

**Solution**:

1. Check the Output window for exceptions
2. Ensure .NET 8.0 SDK is installed
3. Try running as Administrator
4. Delete `bin` and `obj` folders, then rebuild

---

## 📝 Notes for Markers

### Database Seeding

The application automatically creates and seeds the database on first run with:

- 2 admin accounts
- 4 visitor accounts
- 6 events
- 4 attractions
- 10 park visits
- 8 event bookings

All sample data is for demonstration purposes.

### Password Storage

**Important**: In this demo application, passwords are stored in **plain text** for evaluation purposes only. In a production environment, passwords should be properly hashed using algorithms like BCrypt or PBKDF2.

### Testing Workflow

1. Start with the **Admin login** to explore administrative features
2. Create/edit events and view statistics
3. Log out and switch to a **Visitor account**
4. Book events and park visits
5. View bookings and test cancellation
6. Return to Admin dashboard to see updated data

---

## 📧 Support

For issues or questions related to this project, please contact:

- **Repository**: https://github.com/Yoobee270697583/OBHP_Management_System
- **Email**: Refer to project documentation

---

## 📄 License

This is an academic project developed for educational purposes.

---

**Last Updated**: November 2025
