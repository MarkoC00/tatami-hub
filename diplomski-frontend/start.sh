#!/bin/bash
# Quick Start Guide for Diplomski Frontend

echo "==================================="
echo "Diplomski Frontend - Quick Start"
echo "==================================="
echo ""

# Check Node version
echo "Checking Node.js installation..."
node --version
npm --version
echo ""

# Navigate to project
cd "$(dirname "$0")" || exit

# Install dependencies
echo "Installing dependencies..."
npm install
echo ""

# Start development server
echo "Starting development server..."
echo "Frontend will be available at: http://localhost:4200"
echo "Make sure backend is running at: http://localhost:57699"
echo ""
npm start
