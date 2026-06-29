# apbd-cw10-auth-s34564

ASP.NET Core MVC application for APBD lab 10.

The application implements a simple user panel with local cookie authentication, password hashing, user roles and private notes stored in a local SQLite database using Entity Framework Core.

Users can register, log in, log out, access their private dashboard and create notes visible only to them. The admin panel is available only for users with the `Admin` role.

## Requirements

* .NET 9 SDK

## Database

The application uses a local SQLite database.

The default connection string is located in `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=lab10.db"
}
```

The database is created automatically on application startup using `EnsureCreated()`.

## Running

Restore dependencies:

```powershell
dotnet restore
```

Build the project:

```powershell
dotnet build
```

Run the application:

```powershell
dotnet run
```

## Test accounts

A regular test user can be created through:

```text
/Account/Register
```

A local administrator account is seeded on application startup:

```text
Email: admin@local.test
Password: Admin12345!
```

This account is used only for local demonstration purposes. It is not a production secret.

## Main features

* user registration,
* user login and logout,
* cookie authentication,
* password hashing,
* private user dashboard,
* private notes assigned to the currently logged-in user,
* role-based access to the admin panel.

## Implementation notes

Password hashing during registration is implemented in:

```text
Controllers/AccountController.cs
```

The local admin account is seeded in:

```text
Program.cs
```

Cookie authentication, login path, access denied path and authorization middleware are configured in:

```text
Program.cs
```

Entity Framework Core configuration is implemented in:

```text
Data/AppDbContext.cs
```

The main application models are located in:

```text
Models/AppUser.cs
Models/UserNote.cs
```

## Authorization

The user dashboard is protected with:

```text
[Authorize]
```

The admin panel is protected with:

```text
[Authorize(Roles = "Admin")]
```

The dashboard always uses the current user id from claims. The note owner id is not taken from the form or URL.

Hiding links in the layout is only a user interface improvement. Real access control is implemented on controllers using authorization attributes.

## Security notes

Passwords are not stored in plain text because a database leak would expose real user passwords. The application stores only password hashes.

Plain SHA-256 is not used for passwords because it is too fast and makes brute-force attacks easier. The application uses `PasswordHasher<AppUser>`, which is designed for password storage.

A salt makes identical passwords produce different hashes. A pepper is a separate application secret stored outside the database.

Authentication checks who the user is. Authorization checks what the authenticated user is allowed to access.

The login form uses one generic error message for invalid credentials. This avoids revealing whether a given email address exists in the system.

## Lab Questions

### 1. Why should passwords not be stored in plain text?

Passwords should not be stored in plain text because a database leak would immediately expose real user passwords. Users often reuse passwords in multiple systems, so such a leak could also compromise accounts outside this application.

### 2. Why is plain SHA-256 not a good choice for password storage?

Plain SHA-256 is not a good choice for password storage because it is designed to be fast. Fast hashing helps attackers test many password candidates quickly. Passwords should be stored using algorithms designed for password hashing, with salt and an appropriate computational cost.

### 3. What is a salt used for?

A salt is used to make identical passwords produce different hashes. It also makes precomputed attacks, such as rainbow tables, much less useful.

### 4. What is the difference between a salt and a pepper?

A salt is usually unique per password and can be stored together with the hash. A pepper is an additional application-wide secret stored outside the database, for example in environment configuration.

### 5. What is the difference between authentication and authorization?

Authentication verifies who the user is. Authorization verifies what the authenticated user is allowed to access or perform.

### 6. Why is hiding a link in a view not enough to secure access?

Hiding a link only changes the user interface. A user can still manually enter the URL or send a request directly. Access must be checked on the server side, for example with authorization attributes.

### 7. Why can the message "user does not exist" during login be a security problem?

Such a message can reveal which email addresses are registered in the system. A safer approach is to show one generic error message for both an invalid email and an invalid password.
