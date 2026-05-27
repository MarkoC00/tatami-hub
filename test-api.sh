#!/bin/bash
# Diplomski API - Testing Script (Bash/cURL version)
# For Linux/macOS or Git Bash on Windows

set -e

BASE_URL="https://localhost:5001"
RESULTS_FILE="api-test-results-$(date +%Y-%m-%d-%H%M%S).txt"

# For self-signed certificates
CURL_OPTS="--insecure --silent --show-error"

echo "🚀 Starting Diplomski API Testing Suite" | tee $RESULTS_FILE
echo "Base URL: $BASE_URL" | tee -a $RESULTS_FILE
echo "Time: $(date)" | tee -a $RESULTS_FILE
echo "" | tee -a $RESULTS_FILE

# Test 1: Database Status
echo "[1/7] Testing Database Connectivity..." | tee -a $RESULTS_FILE
echo "Endpoint: GET /api/diagnostics/database-status" | tee -a $RESULTS_FILE
curl $CURL_OPTS -X GET "$BASE_URL/api/diagnostics/database-status" \
  -H "Content-Type: application/json" | jq . | tee -a $RESULTS_FILE
echo "" | tee -a $RESULTS_FILE

# Test 2: Klubovi Count
echo "[2/7] Testing Klubovi Count..." | tee -a $RESULTS_FILE
echo "Endpoint: GET /api/diagnostics/klubovi-count" | tee -a $RESULTS_FILE
curl $CURL_OPTS -X GET "$BASE_URL/api/diagnostics/klubovi-count" \
  -H "Content-Type: application/json" | jq . | tee -a $RESULTS_FILE
echo "" | tee -a $RESULTS_FILE

# Test 3: Takmicari Count
echo "[3/7] Testing Takmicari Count..." | tee -a $RESULTS_FILE
echo "Endpoint: GET /api/diagnostics/takmicari-count" | tee -a $RESULTS_FILE
curl $CURL_OPTS -X GET "$BASE_URL/api/diagnostics/takmicari-count" \
  -H "Content-Type: application/json" | jq . | tee -a $RESULTS_FILE
echo "" | tee -a $RESULTS_FILE

# Test 4: Turniri Count
echo "[4/7] Testing Turniri Count..." | tee -a $RESULTS_FILE
echo "Endpoint: GET /api/diagnostics/turniri-count" | tee -a $RESULTS_FILE
curl $CURL_OPTS -X GET "$BASE_URL/api/diagnostics/turniri-count" \
  -H "Content-Type: application/json" | jq . | tee -a $RESULTS_FILE
echo "" | tee -a $RESULTS_FILE

# Test 5: Seed Status
echo "[5/7] Testing Seed Status..." | tee -a $RESULTS_FILE
echo "Endpoint: GET /api/test-data/seed-status" | tee -a $RESULTS_FILE
curl $CURL_OPTS -X GET "$BASE_URL/api/test-data/seed-status" \
  -H "Content-Type: application/json" | jq . | tee -a $RESULTS_FILE
echo "" | tee -a $RESULTS_FILE

# Test 6: Get All Klubovi
echo "[6/7] Retrieving All Klubovi..." | tee -a $RESULTS_FILE
echo "Endpoint: GET /api/test-data/klubovi" | tee -a $RESULTS_FILE
curl $CURL_OPTS -X GET "$BASE_URL/api/test-data/klubovi" \
  -H "Content-Type: application/json" | jq . | tee -a $RESULTS_FILE
echo "" | tee -a $RESULTS_FILE

# Test 7: Get All Takmicari
echo "[7/7] Retrieving All Takmicari..." | tee -a $RESULTS_FILE
echo "Endpoint: GET /api/test-data/takmicari" | tee -a $RESULTS_FILE
curl $CURL_OPTS -X GET "$BASE_URL/api/test-data/takmicari" \
  -H "Content-Type: application/json" | jq . | tee -a $RESULTS_FILE
echo "" | tee -a $RESULTS_FILE

echo "================================" | tee -a $RESULTS_FILE
echo "✅ Testing Complete!" | tee -a $RESULTS_FILE
echo "📄 Results saved to: $RESULTS_FILE" | tee -a $RESULTS_FILE
echo "================================" | tee -a $RESULTS_FILE
