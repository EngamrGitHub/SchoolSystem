$token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1laWRlbnRpZmllciI6ImFkbWluIiwiaHR0cDovL3NjaGVtYXMubWljcm9zb2Z0LmNvbS93cy8yMDA4LzA2L2lkZW50aXR5L2NsYWltcy9yb2xlIjoiQWRtaW4iLCJleHAiOjE3Nzc0ODA4ODksImlzcyI6IlNjaG9vbFN5c3RlbUFQSSIsImF1ZCI6IlNjaG9vbFN5c3RlbUFwcCJ9.uBBo1X3VEwwDCeplN3YVBmZieBmlySwcnQtE1BSRs-0"
$headers = @{
    "Authorization" = "Bearer $token"
    "Content-Type" = "application/json"
}
$baseUrl = "http://localhost:5034/api"

function Safe-Post($url, $body) {
    try {
        return Invoke-RestMethod -Uri $url -Method Post -Headers $headers -Body $body
    } catch {
        Write-Error "Failed to POST to $url : $_"
        return $null
    }
}

Write-Host "Seeding Academic Year..."
$yearBody = @{
    yearLabel = "2023-2024"
    startDate = "2023-09-01"
    endDate = "2024-06-30"
} | ConvertTo-Json
$year = Safe-Post "$baseUrl/academicyears" $yearBody

Write-Host "Seeding Stage..."
$stageBody = @{
    stageName = "Primary Stage"
} | ConvertTo-Json
$stage = Safe-Post "$baseUrl/stages" $stageBody

if ($stage) {
    Write-Host "Seeding Class..."
    $classBody = @{
        className = "Grade 1"
        stageId = $stage.id
    } | ConvertTo-Json
    $class = Safe-Post "$baseUrl/classes" $classBody

    if ($class) {
        Write-Host "Seeding Section..."
        $sectionBody = @{
            sectionName = "Class A"
            gradeCount = 30
            classId = $class.id
        } | ConvertTo-Json
        $section = Safe-Post "$baseUrl/sections" $sectionBody

        if ($section) {
            Write-Host "Seeding Student..."
            $studentBody = @{
                name = "Ahmed Mohamed"
                nationalId = "12345678901234"
                birthDate = "2015-05-10"
                gender = "Male"
                nationality = "Egyptian"
                religion = "Muslim"
                sectionId = $section.id
            } | ConvertTo-Json
            Safe-Post "$baseUrl/students" $studentBody
        }
    }
}
