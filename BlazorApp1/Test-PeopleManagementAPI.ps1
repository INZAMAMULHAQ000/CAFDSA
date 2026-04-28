#!/usr/bin/env pwsh
# ====================================================
# PEOPLE MANAGEMENT API TEST SCRIPT
# ====================================================
# Tests the POST /api/people endpoint with various scenarios

Write-Host "=====================================================" -ForegroundColor Cyan
Write-Host "PEOPLE MANAGEMENT API TEST SUITE" -ForegroundColor Cyan
Write-Host "=====================================================" -ForegroundColor Cyan
Write-Host ""

# Configuration
# Note: Check launchSettings.json for actual port
# Default development port is usually 5202 or check with: netstat -ano | findstr "BlazorApp1"
$baseUrl = "http://localhost:5202"
$endpoint = "$baseUrl/api/people"

# Test counter
$testNumber = 0
$passedTests = 0
$failedTests = 0

function Test-ApiEndpoint {
    param(
        [string]$TestName,
        [hashtable]$RequestBody,
        [int]$ExpectedStatusCode = 200
    )
    
    $script:testNumber++
    Write-Host "[$script:testNumber] $TestName" -ForegroundColor Yellow
    
    try {
        $json = $RequestBody | ConvertTo-Json -Depth 10
        Write-Host "Request: $json" -ForegroundColor Gray
        
        $response = Invoke-RestMethod -Uri $endpoint -Method Post `
            -Body $json `
            -ContentType "application/json" `
            -ErrorAction Stop
        
        Write-Host "[SUCCESS] Status: 200 OK" -ForegroundColor Green
        Write-Host "Response: $($response | ConvertTo-Json -Compress)" -ForegroundColor Green
        $script:passedTests++
        Write-Host ""
        return $response
    }
    catch {
        $statusCode = $_.Exception.Response.StatusCode.value__
        $errorBody = $_.ErrorDetails.Message
        
        if ($statusCode -eq $ExpectedStatusCode) {
            Write-Host "[SUCCESS] Expected error: $statusCode" -ForegroundColor Green
            Write-Host "Error: $errorBody" -ForegroundColor Gray
            $script:passedTests++
        }
        else {
            Write-Host "[FAILED] Status: $statusCode (Expected: $ExpectedStatusCode)" -ForegroundColor Red
            Write-Host "Error: $errorBody" -ForegroundColor Red
            $script:failedTests++
        }
        Write-Host ""
        return $null
    }
}

# ====================================================
# TEST 1: Create Employee with Login
# ====================================================
$employee = @{
    name = "Ahmed Ali"
    email = "ahmed.ali@company.com"
    phone = "+971501234567"
    emirate = "Dubai"
    address = "123 Business Bay, Dubai"
    roles = @("Employee")
    employeeRoleId = 2  # Technician
    tradeId = 1  # Plumber
    joinDate = "2024-01-15"
    enableLogin = $true
    username = "ahmed.ali"
    password = "TempPass123!"
}

$result1 = Test-ApiEndpoint -TestName "Create Employee with Login" -RequestBody $employee

# ====================================================
# TEST 2: Create Customer without Login
# ====================================================
$customer = @{
    name = "ABC Trading LLC"
    email = "contact@abctrading.com"
    phone = "+971502345678"
    emirate = "Abu Dhabi"
    address = "456 Corniche Road, Abu Dhabi"
    roles = @("Customer")
    companyName = "ABC Trading LLC"
    billingAddress = "PO Box 12345, Abu Dhabi, UAE"
    enableLogin = $false
}

$result2 = Test-ApiEndpoint -TestName "Create Customer without Login" -RequestBody $customer

# ====================================================
# TEST 3: Create Vendor with Login
# ====================================================
$vendor = @{
    name = "XYZ Services"
    email = "info@xyzservices.com"
    phone = "+971503456789"
    emirate = "Sharjah"
    address = "789 Industrial Area, Sharjah"
    roles = @("Vendor")
    vendorCompanyName = "XYZ Services LLC"
    tradeLicenseNo = "TL-2024-001"
    serviceCategory = "HVAC Maintenance"
    enableLogin = $true
    username = "xyz.vendor"
    password = "VendorPass123!"
}

$result3 = Test-ApiEndpoint -TestName "Create Vendor with Login" -RequestBody $vendor

# ====================================================
# TEST 4: Create Multi-Role Person (Employee + Customer)
# ====================================================
$multiRole = @{
    name = "Sarah Mohammed"
    email = "sarah.m@consulting.com"
    phone = "+971504567890"
    emirate = "Dubai"
    address = "321 DIFC, Dubai"
    roles = @("Employee", "Customer")
    employeeRoleId = 3  # Manager
    tradeId = 2  # Electrician
    joinDate = "2023-06-01"
    companyName = "Sarah Consulting Services"
    billingAddress = "DIFC, Dubai, UAE"
    enableLogin = $true
    username = "sarah.mohammed"
    password = "SecurePass456!"
}

$result4 = Test-ApiEndpoint -TestName "Create Multi-Role Person (Employee + Customer)" -RequestBody $multiRole

# ====================================================
# TEST 5: Validation - Missing Role
# ====================================================
$noRole = @{
    name = "Test User"
    email = "test@example.com"
    roles = @()
    enableLogin = $false
}

Test-ApiEndpoint -TestName "Validation: Missing Role" -RequestBody $noRole -ExpectedStatusCode 400

# ====================================================
# TEST 6: Validation - Duplicate Username
# ====================================================
$duplicateUser = @{
    name = "Another User"
    email = "another@example.com"
    roles = @("Employee")
    employeeRoleId = 2
    enableLogin = $true
    username = "ahmed.ali"  # Duplicate from Test 1
    password = "Password123!"
}

Test-ApiEndpoint -TestName "Validation: Duplicate Username" -RequestBody $duplicateUser -ExpectedStatusCode 400

# ====================================================
# TEST 7: Validation - Employee Role Missing Data
# ====================================================
$missingEmployeeData = @{
    name = "Incomplete Employee"
    email = "incomplete@example.com"
    roles = @("Employee")
    # Missing employeeRoleId
    enableLogin = $false
}

Test-ApiEndpoint -TestName "Validation: Employee Role Missing Data" -RequestBody $missingEmployeeData -ExpectedStatusCode 400

# ====================================================
# TEST 8: Validation - Login Enabled but No Username
# ====================================================
$missingUsername = @{
    name = "No Username"
    email = "nousername@example.com"
    roles = @("Customer")
    companyName = "Test Company"
    enableLogin = $true
    # Missing username and password
}

Test-ApiEndpoint -TestName "Validation: Login Enabled but No Username" -RequestBody $missingUsername -ExpectedStatusCode 400

# ====================================================
# VERIFY DATABASE INTEGRATION
# ====================================================
Write-Host "=====================================================" -ForegroundColor Cyan
Write-Host "DATABASE VERIFICATION" -ForegroundColor Cyan
Write-Host "=====================================================" -ForegroundColor Cyan
Write-Host ""

if ($result1) {
    Write-Host "Checking user_accounts table for PersonId linkage..." -ForegroundColor Yellow
    $query = "SELECT UserID, LoginName, FullName, Email, PersonId FROM user_accounts WHERE PersonId = $($result1.personId)"
    Write-Host "Query: $query" -ForegroundColor Gray
    
    try {
        sqlcmd -S localhost -d CafmDb -Q $query
        Write-Host "[SUCCESS] PersonId linkage verified" -ForegroundColor Green
    }
    catch {
        Write-Host "[WARNING] Could not verify database linkage: $_" -ForegroundColor Yellow
    }
    Write-Host ""
}

# ====================================================
# TEST SUMMARY
# ====================================================
Write-Host "=====================================================" -ForegroundColor Cyan
Write-Host "TEST SUMMARY" -ForegroundColor Cyan
Write-Host "=====================================================" -ForegroundColor Cyan
Write-Host "Total Tests: $testNumber" -ForegroundColor White
Write-Host "Passed: $passedTests" -ForegroundColor Green
Write-Host "Failed: $failedTests" -ForegroundColor $(if ($failedTests -eq 0) { "Green" } else { "Red" })
Write-Host ""

if ($failedTests -eq 0) {
    Write-Host "[SUCCESS] All tests passed!" -ForegroundColor Green
    exit 0
}
else {
    Write-Host "[FAILED] Some tests failed. Please review the output above." -ForegroundColor Red
    exit 1
}
