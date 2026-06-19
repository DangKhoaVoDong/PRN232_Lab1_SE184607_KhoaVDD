$ErrorActionPreference = "Continue"

$baseUrl = "http://localhost:8080"
Write-Host "==============================================" -ForegroundColor Cyan
Write-Host "Running comprehensive check on all grading items..." -ForegroundColor Cyan
Write-Host "==============================================" -ForegroundColor Cyan

# Login to get token
$loginBody = @{
    username = "admin"
    password = "123456"
} | ConvertTo-Json

try {
    $loginRes = Invoke-RestMethod -Uri "$baseUrl/api/auth/login" -Method Post -Body $loginBody -ContentType "application/json"
    $token = $loginRes.data.accessToken
    $headers = @{
        "Authorization" = "Bearer $token"
    }
    Write-Host "Logged in successfully. Token acquired." -ForegroundColor Green
} catch {
    Write-Host "Failed to login: $_" -ForegroundColor Red
    if ($_.Exception.Response) {
        $stream = $_.Exception.Response.GetResponseStream()
        if ($stream) {
            $reader = New-Object System.IO.StreamReader($stream)
            Write-Host "Response: $($reader.ReadToEnd())" -ForegroundColor DarkRed
        }
    }
    exit 1
}

function Test-Endpoint ($name, $method, $path, $body = $null) {
    Write-Host "`nTesting: $name" -ForegroundColor Yellow
    Write-Host "Request: $method $baseUrl$path" -ForegroundColor Gray
    
    try {
        $params = @{
            Uri = "$baseUrl$path"
            Method = $method
            Headers = $headers
        }
        if ($body) {
            $params.Body = ($body | ConvertTo-Json)
            $params.ContentType = "application/json"
        }
        
        # Using Invoke-RestMethod to avoid HTML parsing hangs
        $res = Invoke-RestMethod @params
        
        Write-Host "Result: PASS (HTTP 200/201 OK)" -ForegroundColor Green
        $json = $res | ConvertTo-Json -Depth 5
        if ($json.Length -gt 500) {
            Write-Host ($json.Substring(0, 500) + "`n...") -ForegroundColor Gray
        } else {
            Write-Host $json -ForegroundColor Gray
        }
    } catch {
        Write-Host "Result: FAIL" -ForegroundColor Red
        Write-Host "Error Details: $_" -ForegroundColor Red
        if ($_.Exception.Response) {
            $stream = $_.Exception.Response.GetResponseStream()
            if ($stream) {
                $reader = New-Object System.IO.StreamReader($stream)
                Write-Host "Server Response Body: $($reader.ReadToEnd())" -ForegroundColor DarkRed
            }
        }
    }
}

# 1. GET student collection with search, sort, paging, and field selection
Test-Endpoint "GET Student Collection with Search/Sort/Paging/Fields" "GET" "/api/v1/students?search=Student&sort=fullName&page=1&pageSize=3&fields=studentId,fullName"

# 2. GET single student details by explicit seed ID
Test-Endpoint "GET Single Student by ID" "GET" "/api/v1/students/1"

# 3. GET enrollment list with search, sort, paging
Test-Endpoint "GET Enrollment List" "GET" "/api/v1/enrollments?search=Active&sort=enrollmentId&page=1&pageSize=3"

# 4. POST create a new enrollment entity
$newEnrollment = @{
    studentId = 2
    courseId = 3
    enrollDate = "2025-06-20T00:00:00"
    status = "Active"
}
Test-Endpoint "POST Create Enrollment" "POST" "/api/v1/enrollments" $newEnrollment

# 5. GET list of courses
Test-Endpoint "GET Course List" "GET" "/api/v1/courses?search=SE&sort=courseName&page=1&pageSize=3"

# 6. POST create a new course structure attached to a specific semester ID
$newCourse = @{
    courseName = "New Course E2E Check"
    semesterId = 1
}
Test-Endpoint "POST Create Course" "POST" "/api/v1/courses" $newCourse

# 7. GET collection of curricular subjects
Test-Endpoint "GET Curricular Subjects" "GET" "/api/v1/subjects?search=Programming&sort=subjectName&page=1&pageSize=3"

# 8. GET list of academic planning semesters
Test-Endpoint "GET Semesters" "GET" "/api/v1/semesters?search=Spring&sort=semesterName&page=1&pageSize=3"

Write-Host "`n==============================================" -ForegroundColor Cyan
Write-Host "Comprehensive Check Done!" -ForegroundColor Cyan
Write-Host "==============================================" -ForegroundColor Cyan
