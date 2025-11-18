# Employee Management App

A complete .NET 8 MVC application for managing employees with full CRUD operations, validations, and Bootstrap styling.

## Features

- ✅ Full CRUD operations (Create, Read, Update, Delete)
- ✅ Data validation with DataAnnotations
- ✅ Bootstrap 5 styled UI
- ✅ MongoDB Atlas database integration
- ✅ Service layer architecture
- ✅ Docker support

## Project Structure

```
EmployeeManagementApp/
├── Controllers/
│   └── EmployeesController.cs
├── Models/
│   ├── Employee.cs
│   └── MongoDbContext.cs
├── Services/
│   ├── IEmployeeService.cs
│   └── EmployeeService.cs
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   └── _ValidationScriptsPartial.cshtml
│   └── Employees/
│       ├── Index.cshtml
│       ├── Create.cshtml
│       ├── Edit.cshtml
│       ├── Delete.cshtml
│       └── Details.cshtml
├── wwwroot/
├── Dockerfile
├── Program.cs
├── appsettings.json
└── EmployeeManagementApp.csproj
```

## Prerequisites

- .NET 8 SDK
- MongoDB Atlas account and connection string
- Docker (optional, for containerized deployment)

## Running the Application

### Option 1: Using .NET CLI (Recommended for Replit)

1. **Install .NET 8 SDK** (if not already installed):
   
   **For Replit:**
   ```bash
   # Replit usually has .NET pre-installed, but if not:
   curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --version 8.0.0
   export PATH="$HOME/.dotnet:$PATH"
   ```
   
   **For local development (macOS/Linux):**
   ```bash
   curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --version 8.0.0
   ```
   
   **For Windows:**
   Download from: https://dotnet.microsoft.com/download/dotnet/8.0

2. **Verify .NET installation**:
   ```bash
   dotnet --version
   # Should show: 8.0.x
   ```

3. **Configure MongoDB connection**:
   - Open `appsettings.json`
   - Replace `YOUR_MONGODB_ATLAS_CONNECTION_STRING_HERE` with your MongoDB Atlas connection string
   - Example: `mongodb+srv://username:password@cluster.mongodb.net/?retryWrites=true&w=majority`

4. **Restore dependencies**:
   ```bash
   dotnet restore
   ```

5. **Run the application**:
   ```bash
   dotnet run
   ```
   
   The database and collection will be created automatically on first use.

6. **Access the application**:
   - **Replit**: The app will be available at the URL shown in the Replit console
   - **Local**: Open `http://localhost:5000` or `https://localhost:5001`

### Option 2: Using Docker

#### Using Docker Compose (Recommended)

1. **Set environment variables** (optional - defaults are in docker-compose.yml):
   ```bash
   export MONGODB_CONNECTION_STRING="your_mongodb_connection_string"
   export MONGODB_DATABASE_NAME="EmployeeManagement"
   ```

2. **Build and run**:
   ```bash
   docker-compose up -d
   ```

3. **View logs**:
   ```bash
   docker-compose logs -f
   ```

4. **Stop the container**:
   ```bash
   docker-compose down
   ```

5. **Open your browser** and navigate to:
   ```
   http://localhost:8080
   ```

#### Using Docker directly

1. **Build the Docker image**:
   ```bash
   docker build -t employee-management-app .
   ```

2. **Run the container**:
   ```bash
   docker run -d \
     -p 8080:8080 \
     -e ConnectionStrings__MongoDB="your_mongodb_connection_string" \
     -e MongoDB__DatabaseName="EmployeeManagement" \
     --name employee-management-app \
     employee-management-app
   ```

3. **Open your browser** and navigate to:
   ```
   http://localhost:8080
   ```

**Note**: Replace `your_mongodb_connection_string` with your actual MongoDB Atlas connection string.

### Replit-Specific Instructions

1. **Configure MongoDB connection** in `appsettings.json` with your MongoDB Atlas connection string.

2. **In Replit Shell**, run:
   ```bash
   dotnet restore
   dotnet run
   ```

3. The application will start and Replit will automatically detect the web server.

4. Click the **"Open in Browser"** button or use the generated URL.

## Database

The application uses **MongoDB Atlas** (cloud MongoDB). 

### Setting up MongoDB Atlas:

1. Create a free account at [MongoDB Atlas](https://www.mongodb.com/cloud/atlas)
2. Create a new cluster (free tier available)
3. Create a database user with username and password
4. Add your IP address to the whitelist (or use `0.0.0.0/0` for development)
5. Get your connection string from the "Connect" button
6. Replace the connection string in `appsettings.json`

### Connection String Format:
```
mongodb+srv://<username>:<password>@<cluster>.mongodb.net/?retryWrites=true&w=majority
```

The database name is configured in `appsettings.json` under `MongoDB:DatabaseName` (default: "EmployeeManagement"). The collection "Employees" will be created automatically when you first add an employee.

## Employee Model

- **Id**: Primary key (string, MongoDB ObjectId)
- **FirstName**: Required, max 50 characters
- **LastName**: Required, max 50 characters
- **Email**: Required, valid email format, max 100 characters
- **Phone**: Required, valid phone format, max 20 characters
- **Position**: Required, max 100 characters
- **Salary**: Required, decimal (0-999999.99)
- **HireDate**: Required, DateTime

## Routes

- `/` or `/Employees` - List all employees
- `/Employees/Create` - Create new employee
- `/Employees/Edit/{id}` - Edit employee
- `/Employees/Details/{id}` - View employee details
- `/Employees/Delete/{id}` - Delete employee

## Notes

- MongoDB collections are created automatically on first use
- All forms include client-side and server-side validation
- The UI is fully responsive using Bootstrap 5
- All CRUD operations are fully functional
- Employee IDs are automatically generated by MongoDB as ObjectIds

