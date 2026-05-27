# Quick Start Guide for Diplomski Frontend - PowerShell

Write-Host "===================================" -ForegroundColor Cyan
Write-Host "Diplomski Frontend - Quick Start" -ForegroundColor Cyan
Write-Host "===================================" -ForegroundColor Cyan
Write-Host ""

# Check Node version
Write-Host "Checking Node.js installation..." -ForegroundColor Yellow
node --version
npm --version
Write-Host ""

# Navigate to project
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

# Install dependencies
Write-Host "Installing dependencies..." -ForegroundColor Yellow
npm install
Write-Host ""

# Start development server
Write-Host "Starting development server..." -ForegroundColor Green
Write-Host "Frontend will be available at: http://localhost:4200" -ForegroundColor Cyan
Write-Host "Make sure backend is running at: http://localhost:57699" -ForegroundColor Cyan
Write-Host ""
npm start
