# Diplomski API - Automated Testing Script
# This script tests all seed data and API endpoints

$BaseURL = "https://localhost:5001"
$Results = @()

# Disable SSL certificate verification for self-signed certificates
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

function Test-Endpoint {
	param(
		[string]$Method,
		[string]$Endpoint,
		[string]$Description,
		[object]$Body = $null
	)

	$url = "$BaseURL$Endpoint"
	$testResult = [PSCustomObject]@{
		Endpoint = $Endpoint
		Description = $Description
		Status = "Unknown"
		StatusCode = $null
		ResponseTime = 0
		Data = $null
		Error = $null
	}

	try {
		$params = @{
			Uri = $url
			Method = $Method
			ContentType = "application/json"
			ErrorAction = "Stop"
			TimeoutSec = 30
		}

		if ($Body) {
			$params["Body"] = ($Body | ConvertTo-Json)
		}

		$stopwatch = [System.Diagnostics.Stopwatch]::StartNew()
		$response = Invoke-WebRequest @params
		$stopwatch.Stop()

		$testResult.Status = "✅ Success"
		$testResult.StatusCode = $response.StatusCode
		$testResult.ResponseTime = $stopwatch.ElapsedMilliseconds

		try {
			$testResult.Data = $response.Content | ConvertFrom-Json
		} catch {
			$testResult.Data = $response.Content
		}
	}
	catch {
		$testResult.Status = "❌ Failed"
		$testResult.Error = $_.Exception.Message
		if ($_.Exception.Response) {
			$testResult.StatusCode = $_.Exception.Response.StatusCode
		}
	}

	return $testResult
}

function Print-Results {
	param([object]$Result)

	Write-Host "`n================================"
	Write-Host "Endpoint: $($Result.Endpoint)"
	Write-Host "Description: $($Result.Description)"
	Write-Host "Status: $($Result.Status)"
	Write-Host "Status Code: $($Result.StatusCode)"
	Write-Host "Response Time: $($Result.ResponseTime)ms"

	if ($Result.Data) {
		Write-Host "Data:`n$(($Result.Data | ConvertTo-Json -Depth 3))"
	}

	if ($Result.Error) {
		Write-Host "Error: $($Result.Error)" -ForegroundColor Red
	}
}

# Start Testing
Write-Host "🚀 Starting Diplomski API Testing Suite" -ForegroundColor Cyan
Write-Host "Base URL: $BaseURL" -ForegroundColor Cyan
Write-Host "Time: $(Get-Date)" -ForegroundColor Cyan

# Test 1: Database Status
Write-Host "`n[1/5] Testing Database Connectivity..." -ForegroundColor Yellow
$result1 = Test-Endpoint -Method "GET" -Endpoint "/api/diagnostics/database-status" -Description "Database Status Check"
$Results += $result1
Print-Results $result1

# Test 2: Klubovi Count
Write-Host "`n[2/5] Testing Klubovi Count..." -ForegroundColor Yellow
$result2 = Test-Endpoint -Method "GET" -Endpoint "/api/diagnostics/klubovi-count" -Description "Count of Klubovi"
$Results += $result2
Print-Results $result2

# Test 3: Takmicari Count
Write-Host "`n[3/5] Testing Takmicari Count..." -ForegroundColor Yellow
$result3 = Test-Endpoint -Method "GET" -Endpoint "/api/diagnostics/takmicari-count" -Description "Count of Takmicari"
$Results += $result3
Print-Results $result3

# Test 4: Turniri Count
Write-Host "`n[4/5] Testing Turniri Count..." -ForegroundColor Yellow
$result4 = Test-Endpoint -Method "GET" -Endpoint "/api/diagnostics/turniri-count" -Description "Count of Turniri"
$Results += $result4
Print-Results $result4

# Test 5: Seed Status
Write-Host "`n[5/5] Testing Seed Status..." -ForegroundColor Yellow
$result5 = Test-Endpoint -Method "GET" -Endpoint "/api/test-data/seed-status" -Description "Overall Seed Status"
$Results += $result5
Print-Results $result5

# Summary
Write-Host "`n================================`n" -ForegroundColor Cyan
Write-Host "📊 TEST SUMMARY" -ForegroundColor Cyan
Write-Host "================================`n"

$successCount = ($Results | Where-Object { $_.Status -like "*Success*" }).Count
$failureCount = ($Results | Where-Object { $_.Status -like "*Failed*" }).Count

Write-Host "Total Tests: $($Results.Count)"
Write-Host "✅ Passed: $successCount"
Write-Host "❌ Failed: $failureCount"

if ($failureCount -eq 0) {
	Write-Host "`n✅ All tests passed!" -ForegroundColor Green
} else {
	Write-Host "`n⚠️  Some tests failed. Review errors above." -ForegroundColor Red
}

Write-Host "`n================================`n"

# Export results to JSON
$exportPath = ".\api-test-results-$(Get-Date -Format 'yyyy-MM-dd-HHmmss').json"
$Results | ConvertTo-Json | Out-File -FilePath $exportPath
Write-Host "📄 Results exported to: $exportPath`n"
