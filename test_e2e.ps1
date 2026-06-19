$ErrorActionPreference = "Stop"

# Configuration
$baseUrl = "http://localhost:8080"
Write-Host "==============================================" -ForegroundColor Cyan
Write-Host "Starting RESTful API End-to-End (E2E) Test Suite" -ForegroundColor Cyan
Write-Host "Target Base URL: $baseUrl" -ForegroundColor Cyan
Write-Host "==============================================" -ForegroundColor Cyan

# Helper to format and output json
function Show-Response ($title, $response) {
    Write-Host "`n[TEST] $title" -ForegroundColor Yellow
    $response | ConvertTo-Json -Depth 5 | Write-Host -ForegroundColor Gray
}

# Helper to check conditions
function Assert-True ($condition, $message) {
    if ($condition) {
        Write-Host "[PASS] $message" -ForegroundColor Green
    } else {
        Write-Host "[FAIL] $message" -ForegroundColor Red
        throw "Assertion failed: $message"
    }
}

try {
    # 1. Verify API is reachable and unauthorized request fails on protected endpoints
    Write-Host "`nChecking authentication requirement on protected endpoint..." -ForegroundColor Cyan
    try {
        $res = Invoke-RestMethod -Uri "$baseUrl/api/v1/semesters" -Method Get
        Assert-True $false "Expected Unauthorized (401) error, but got successful response."
    } catch {
        $statusCode = $_.Exception.Response.StatusCode.value__
        if ($statusCode -eq 401) {
            Assert-True $true "Endpoint correctly returned 401 Unauthorized for unauthenticated request."
        } else {
            throw "Expected 401 Unauthorized, but got $statusCode. Message: $_"
        }
    }

    # 2. Login to get Access Token
    Write-Host "`nLogging in as admin..." -ForegroundColor Cyan
    $loginBody = @{
        username = "admin"
        password = "123456"
    } | ConvertTo-Json

    $loginRes = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method Post -Body $loginBody -ContentType "application/json"
    Show-Response "Login Response" $loginRes
    
    Assert-True ($loginRes.success -eq $true) "Login should be successful"
    Assert-True ($loginRes.data.accessToken -ne $null) "Access token should be returned"
    
    $token = $loginRes.data.accessToken
    $headers = @{
        "Authorization" = "Bearer $token"
    }

    # 3. Get list of semesters
    Write-Host "`nRetrieving Semesters (Authenticated)..." -ForegroundColor Cyan
    $semestersRes = Invoke-RestMethod -Uri "$baseUrl/api/v1/semesters" -Method Get -Headers $headers
    Show-Response "Semesters List" $semestersRes
    Assert-True ($semestersRes.success -eq $true) "Semesters retrieved successfully"
    Assert-True ($semestersRes.data.items.Count -gt 0) "Semesters list should not be empty"

    # 4. Get list of students (V1 API)
    Write-Host "`nRetrieving Students V1 (Authenticated)..." -ForegroundColor Cyan
    $studentsRes = Invoke-RestMethod -Uri "$baseUrl/api/v1/students" -Method Get -Headers $headers
    Show-Response "Students V1 List (First 2)" @($studentsRes.data.items | Select-Object -First 2)
    Assert-True ($studentsRes.success -eq $true) "Students retrieved successfully (v1)"
    Assert-True ($studentsRes.data.items.Count -gt 0) "Students list should not be empty"

    # 5. Get list of students (V2 API)
    Write-Host "`nRetrieving Students V2 (Authenticated)..." -ForegroundColor Cyan
    $studentsV2Res = Invoke-RestMethod -Uri "$baseUrl/api/v2/students" -Method Get -Headers $headers
    Show-Response "Students V2 List (First 2)" @($studentsV2Res.data.items | Select-Object -First 2)
    Assert-True ($studentsV2Res.success -eq $true) "Students retrieved successfully (v2)"

    # 6. Create a new Student
    Write-Host "`nCreating a new Student..." -ForegroundColor Cyan
    $randNum = Get-Random -Minimum 10000 -Maximum 99999
    $studentCode = "SE$randNum"
    $email = "e2e_student_$randNum@fpt.edu.vn"
    $studentBody = @{
        fullName = "Test Student ETwoE"
        email = $email
        studentCode = $studentCode
        phone = "+84987654321"
        dateOfBirth = "2002-05-15T00:00:00"
    } | ConvertTo-Json

    $createRes = Invoke-RestMethod -Uri "$baseUrl/api/v1/students" -Method Post -Body $studentBody -ContentType "application/json" -Headers $headers
    Show-Response "Create Student Response" $createRes
    Assert-True ($createRes.success -eq $true) "Student should be created successfully"
    Assert-True ($createRes.data.studentId -ne $null) "Created student should have a StudentId"
    $newStudentId = $createRes.data.studentId

    # 7. Get the newly created Student by ID
    Write-Host "`nRetrieving newly created Student by ID: $newStudentId..." -ForegroundColor Cyan
    $getByIdRes = Invoke-RestMethod -Uri "$baseUrl/api/v1/students/$newStudentId" -Method Get -Headers $headers
    Show-Response "Get Student By ID Response" $getByIdRes
    Assert-True ($getByIdRes.success -eq $true) "Student details retrieved successfully"
    Assert-True ($getByIdRes.data.fullName -eq "Test Student ETwoE") "Full name matches the created student"

    # 8. Update the Student
    Write-Host "`nUpdating the newly created Student..." -ForegroundColor Cyan
    $updateEmail = "e2e_student_updated_$randNum@fpt.edu.vn"
    $updateBody = @{
        fullName = "Updated ETwoE Student"
        email = $updateEmail
        studentCode = $studentCode
        phone = "+84123456789"
        dateOfBirth = "2002-05-15T00:00:00"
    } | ConvertTo-Json

    $updateRes = Invoke-RestMethod -Uri "$baseUrl/api/v1/students/$newStudentId" -Method Put -Body $updateBody -ContentType "application/json" -Headers $headers
    Show-Response "Update Student Response" $updateRes
    Assert-True ($updateRes.success -eq $true) "Student updated successfully"
    Assert-True ($updateRes.data.fullName -eq "Updated ETwoE Student") "Full name updated successfully"
    Assert-True ($updateRes.data.email -eq $updateEmail) "Email updated successfully"

    # 9. Delete the Student
    Write-Host "`nDeleting the Student..." -ForegroundColor Cyan
    $deleteRes = Invoke-RestMethod -Uri "$baseUrl/api/v1/students/$newStudentId" -Method Delete -Headers $headers
    Show-Response "Delete Student Response" $deleteRes
    Assert-True ($deleteRes.success -eq $true) "Student deleted successfully"

    # 10. Verify student is deleted (Get should return 404)
    Write-Host "`nVerifying student is deleted (expecting 404)..." -ForegroundColor Cyan
    try {
        $res = Invoke-RestMethod -Uri "$baseUrl/api/v1/students/$newStudentId" -Method Get -Headers $headers
        Assert-True $false "Expected NotFound (404) error, but got successful response."
    } catch {
        $statusCode = $_.Exception.Response.StatusCode.value__
        if ($statusCode -eq 404) {
            Assert-True $true "Endpoint correctly returned 404 NotFound for deleted student."
        } else {
            throw "Expected 404 NotFound, but got $statusCode. Message: $_"
        }
    }

    Write-Host "`n==============================================" -ForegroundColor Green
    Write-Host "All tests PASSED successfully!" -ForegroundColor Green
    Write-Host "==============================================" -ForegroundColor Green
} catch {
    Write-Host "`n==============================================" -ForegroundColor Red
    Write-Host "E2E testing failed!" -ForegroundColor Red
    Write-Host "Details: $_" -ForegroundColor Red
    if ($_.Exception.Response) {
        try {
            $stream = $_.Exception.Response.GetResponseStream()
            if ($stream) {
                $reader = New-Object System.IO.StreamReader($stream)
                $body = $reader.ReadToEnd()
                Write-Host "Server Response: $body" -ForegroundColor DarkRed
            }
        } catch {}
    }
    Write-Host "==============================================" -ForegroundColor Red
    exit 1
}
