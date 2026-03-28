Implement a clean Authentication system using the existing dbo.user_accounts table.

IMPORTANT: Follow enterprise-safe, minimal, and scalable architecture. Do NOT overcomplicate.

---------------------------------------
STEP 1: CREATE AuthService
---------------------------------------

Create a service called AuthService with the following responsibilities:

- Store CurrentUser (UserAccount model)
- Handle Login and Logout
- Provide role checks

Methods required:

1. Task<bool> Login(string loginName, string password)
   - Validate user from dbo.user_accounts
   - Conditions:
        - LoginName matches
        - Password matches (plain text for now - we will improve later)
        - AccountDisabled = false
        - LockedOut = false
   - If valid:
        - Store user in CurrentUser
        - return true
   - Else:
        - return false

2. void Logout()
   - Clear CurrentUser

3. Properties:
   - UserAccount? CurrentUser
   - bool IsAuthenticated => CurrentUser != null
   - bool IsAdmin => use AccountProfile or IntuitiveUserRole == "Admin"
   - bool IsResource => use AccountProfile or IntuitiveUserRole == "Resource"

Register AuthService as Scoped in Program.cs

---------------------------------------
STEP 2: CREATE LOGIN PAGE
---------------------------------------

Create a page: /login

UI Requirements:
- Input: LoginName
- Input: Password
- Button: Login

Behavior:
- On submit → call AuthService.Login()
- If success:
    - IF Admin → Navigate to "/"
    - IF Resource → Navigate to "/mytasks"
- If failed:
    - Show error message "Invalid credentials"

---------------------------------------
STEP 3: APP ENTRY CONTROL
---------------------------------------

Modify App.razor or main layout:

- If NOT AuthService.IsAuthenticated:
    → Redirect to /login

- Prevent accessing app without login

---------------------------------------
STEP 4: DISPLAY CURRENT USER
---------------------------------------

In MainLayout (top bar):

Display:
- CurrentUser.FullName
- Role (Admin / Resource)

Add Logout button:
- Calls AuthService.Logout()
- Redirect to /login

---------------------------------------
RULES (VERY IMPORTANT)
---------------------------------------

- DO NOT modify existing database schema
- DO NOT introduce Identity framework
- DO NOT hash password (for now)
- Keep everything simple and clean
- Follow existing project patterns (DbFactory, etc.)

---------------------------------------
EXPECTED RESULT
---------------------------------------

- User must login before accessing system
- AuthService stores current user
- Role is identified (Admin / Resource)
- Logout works
- System is now ready for assignment + My Tasks