#!/bin/bash
# ==============================================================================
# Security Fixes Test Script for MicroServicio-Evaluacion-Docente
# ==============================================================================
# Tests all 7 security fixes applied to the project.
# Requires: curl, the API running on localhost:5000
# Usage: bash test-security-fixes.sh
# ==============================================================================

BASE_URL="http://localhost:5000"
API_KEY="ev-docente-api-key-2026-secure"
PASSED=0
FAILED=0
TOTAL=0

# Colors
GREEN='\033[0;32m'
RED='\033[0;31m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color
BOLD='\033[1m'

pass() {
    PASSED=$((PASSED + 1))
    TOTAL=$((TOTAL + 1))
    echo -e "  ${GREEN}PASS${NC} $1"
}

fail() {
    FAILED=$((FAILED + 1))
    TOTAL=$((TOTAL + 1))
    echo -e "  ${RED}FAIL${NC} $1"
    echo -e "       ${YELLOW}Expected: $2${NC}"
    echo -e "       ${YELLOW}Got:      $3${NC}"
}

section() {
    echo ""
    echo -e "${BOLD}=== $1 ===${NC}"
}

# ==============================================================================
section "FIX 1: API Key Authentication"
# ==============================================================================

# Test 1.1: Health endpoint should work WITHOUT API key
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" "$BASE_URL/health")
if [ "$HTTP_CODE" = "200" ]; then
    pass "Health endpoint accessible without API key (HTTP $HTTP_CODE)"
else
    fail "Health endpoint should be accessible without API key" "200" "$HTTP_CODE"
fi

# Test 1.2: API endpoints should REJECT without API key
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" "$BASE_URL/api/Professors")
if [ "$HTTP_CODE" = "401" ]; then
    pass "Professors endpoint blocked without API key (HTTP $HTTP_CODE)"
else
    fail "Professors endpoint should return 401 without API key" "401" "$HTTP_CODE"
fi

# Test 1.3: API endpoints should REJECT with wrong API key
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" -H "X-Api-Key: wrong-key" "$BASE_URL/api/Students")
if [ "$HTTP_CODE" = "403" ]; then
    pass "Students endpoint blocked with wrong API key (HTTP $HTTP_CODE)"
else
    fail "Students endpoint should return 403 with wrong API key" "403" "$HTTP_CODE"
fi

# Test 1.4: API endpoints should ACCEPT with correct API key
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" -H "X-Api-Key: $API_KEY" "$BASE_URL/api/Professors")
if [ "$HTTP_CODE" = "200" ]; then
    pass "Professors endpoint accessible with correct API key (HTTP $HTTP_CODE)"
else
    fail "Professors endpoint should return 200 with correct API key" "200" "$HTTP_CODE"
fi

# Test 1.5: Multiple endpoints should be protected
for endpoint in "Students" "BaseQuestions" "Cuts" "Modules" "Programs" "Subjects" "Periods" "EvaluationSession"; do
    HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" "$BASE_URL/api/$endpoint")
    if [ "$HTTP_CODE" = "401" ]; then
        pass "$endpoint endpoint protected (HTTP $HTTP_CODE)"
    else
        fail "$endpoint endpoint should be protected" "401" "$HTTP_CODE"
    fi
done

# Test 1.6: Verify the 401 response body has correct format
BODY=$(curl -s "$BASE_URL/api/Professors")
if echo "$BODY" | grep -q "API Key is required"; then
    pass "401 response body contains proper error message"
else
    fail "401 response body should say 'API Key is required'" "contains 'API Key is required'" "$BODY"
fi

# Test 1.7: Verify data still works with API key
BODY=$(curl -s -H "X-Api-Key: $API_KEY" "$BASE_URL/api/Professors")
if echo "$BODY" | grep -q "totalCount"; then
    pass "Professors data returns correctly with API key"
else
    fail "Professors should return data with API key" "contains 'totalCount'" "$BODY"
fi

# ==============================================================================
section "FIX 2: WhatsApp Webhook Signature Validation"
# ==============================================================================

# Test 2.1: WhatsApp webhook GET should work without API key (Meta verification)
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" "$BASE_URL/api/WhatsApp/webhook?hub.mode=subscribe&hub.verify_token=qweMNB123*&hub.challenge=test123")
if [ "$HTTP_CODE" = "200" ]; then
    pass "WhatsApp webhook GET verification works without API key (HTTP $HTTP_CODE)"
else
    fail "WhatsApp webhook GET should work without API key" "200" "$HTTP_CODE"
fi

# Test 2.2: WhatsApp webhook GET with wrong token should fail
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" "$BASE_URL/api/WhatsApp/webhook?hub.mode=subscribe&hub.verify_token=wrong-token&hub.challenge=test123")
if [ "$HTTP_CODE" != "200" ]; then
    pass "WhatsApp webhook GET rejects wrong verify token (HTTP $HTTP_CODE)"
else
    fail "WhatsApp webhook GET should reject wrong verify token" "!= 200" "$HTTP_CODE"
fi

# Test 2.3: WhatsApp webhook POST without signature (no WHATSAPP_APP_SECRET configured = warning but passes)
# Since we didn't set WHATSAPP_APP_SECRET, it should still accept (with a logged warning)
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" -X POST \
    -H "Content-Type: application/json" \
    -d '{"object":"whatsapp_business_account","entry":[]}' \
    "$BASE_URL/api/WhatsApp/webhook")
if [ "$HTTP_CODE" = "200" ]; then
    pass "WhatsApp webhook POST works when WHATSAPP_APP_SECRET not set (graceful degradation) (HTTP $HTTP_CODE)"
else
    fail "WhatsApp webhook POST should work when WHATSAPP_APP_SECRET not set" "200" "$HTTP_CODE"
fi

# ==============================================================================
section "FIX 3: Hangfire Credentials - No Defaults"
# ==============================================================================

# Test 3.1: Verify the source code no longer has default credentials
if grep -q '"admin123"' "WebAPI/Filters/HangfireBasicAuthFilter.cs" 2>/dev/null; then
    fail "HangfireBasicAuthFilter.cs still contains 'admin123' default" "no 'admin123'" "found 'admin123'"
else
    pass "HangfireBasicAuthFilter.cs no longer contains default password 'admin123'"
fi

# Test 3.2: Verify it throws InvalidOperationException instead of using defaults
if grep -q 'throw new InvalidOperationException' "WebAPI/Filters/HangfireBasicAuthFilter.cs" 2>/dev/null; then
    pass "HangfireBasicAuthFilter.cs throws InvalidOperationException for missing credentials"
else
    fail "HangfireBasicAuthFilter.cs should throw InvalidOperationException" "throw InvalidOperationException" "not found"
fi

# ==============================================================================
section "FIX 4: Input Sanitization"
# ==============================================================================

# Test 4.1: Verify SanitizeInput method exists in WhatsAppController
if grep -q 'SanitizeInput' "WebAPI/Controllers/WhatsAppController.cs" 2>/dev/null; then
    pass "WhatsAppController.cs has SanitizeInput method"
else
    fail "WhatsAppController.cs should have SanitizeInput method" "SanitizeInput present" "not found"
fi

# Test 4.2: Verify ExtractMessageContent calls SanitizeInput
if grep -q 'SanitizeInput(raw)' "WebAPI/Controllers/WhatsAppController.cs" 2>/dev/null; then
    pass "ExtractMessageContent calls SanitizeInput"
else
    fail "ExtractMessageContent should call SanitizeInput" "calls SanitizeInput" "not found"
fi

# Test 4.3: Verify sanitization removes control characters
if grep -q 'char.IsControl' "WebAPI/Controllers/WhatsAppController.cs" 2>/dev/null; then
    pass "SanitizeInput removes control characters (char.IsControl check)"
else
    fail "SanitizeInput should remove control characters" "char.IsControl" "not found"
fi

# Test 4.4: Verify max length enforcement
if grep -q 'maxLength = 2000' "WebAPI/Controllers/WhatsAppController.cs" 2>/dev/null; then
    pass "SanitizeInput enforces max length of 2000"
else
    fail "SanitizeInput should enforce max length" "maxLength = 2000" "not found"
fi

# ==============================================================================
section "FIX 5: OpenAI Error Masking"
# ==============================================================================

# Test 5.1: Verify raw error content is NOT returned to client
if grep -q 'return \$"Error: {errorContent}"' "Infrastructure/Services/OpenAIService.cs" 2>/dev/null; then
    fail "OpenAIService.cs still exposes raw error content" "no raw error exposure" "found raw error return"
else
    pass "OpenAIService.cs no longer exposes raw error content"
fi

# Test 5.2: Verify generic error message is used instead
if grep -q 'El servicio de IA no está disponible temporalmente' "Infrastructure/Services/OpenAIService.cs" 2>/dev/null; then
    pass "OpenAIService.cs returns generic error message to client"
else
    fail "OpenAIService.cs should return generic error message" "generic message" "not found"
fi

# ==============================================================================
section "FIX 6: Global Soft Delete Query Filters"
# ==============================================================================

# Test 6.1: Verify global query filters are configured in DbContext
FILTER_COUNT=$(grep -c 'HasQueryFilter' "Infrastructure/Persistence/EvaluacionDocenteDbContext.cs" 2>/dev/null)
if [ "$FILTER_COUNT" -ge 15 ]; then
    pass "DbContext has $FILTER_COUNT global query filters configured (>= 15 expected)"
else
    fail "DbContext should have >= 15 global query filters" ">= 15" "$FILTER_COUNT"
fi

# Test 6.2: Verify Professor filter specifically
if grep -q "Entity<Professor>().HasQueryFilter" "Infrastructure/Persistence/EvaluacionDocenteDbContext.cs" 2>/dev/null; then
    pass "Professor entity has global query filter"
else
    fail "Professor entity should have global query filter" "HasQueryFilter on Professor" "not found"
fi

# Test 6.3: Verify Student filter specifically
if grep -q "Entity<Student>().HasQueryFilter" "Infrastructure/Persistence/EvaluacionDocenteDbContext.cs" 2>/dev/null; then
    pass "Student entity has global query filter"
else
    fail "Student entity should have global query filter" "HasQueryFilter on Student" "not found"
fi

# Test 6.4: Verify EvaluationSession filter
if grep -q "Entity<EvaluationSession>().HasQueryFilter" "Infrastructure/Persistence/EvaluacionDocenteDbContext.cs" 2>/dev/null; then
    pass "EvaluationSession entity has global query filter"
else
    fail "EvaluationSession entity should have global query filter" "HasQueryFilter on EvaluationSession" "not found"
fi

# Test 6.5: Functional test - data should still return correctly with query filters
BODY=$(curl -s -H "X-Api-Key: $API_KEY" "$BASE_URL/api/Professors")
COUNT=$(echo "$BODY" | python3 -c "import sys,json; print(json.load(sys.stdin).get('totalCount',0))" 2>/dev/null)
if [ "$COUNT" -gt 0 ]; then
    pass "Professors endpoint returns $COUNT records (query filters work correctly)"
else
    fail "Professors should return records with query filters" "> 0" "$COUNT"
fi

# ==============================================================================
section "FIX 7: Console.WriteLine replaced with ILogger"
# ==============================================================================

# Test 7.1: Verify no Console.WriteLine in DependencyInjection.cs
CONSOLE_COUNT=$(grep -c 'Console.WriteLine' "Infrastructure/DependencyInjection.cs" 2>/dev/null)
if [ "$CONSOLE_COUNT" = "0" ]; then
    pass "DependencyInjection.cs has 0 Console.WriteLine calls"
else
    fail "DependencyInjection.cs should have 0 Console.WriteLine" "0" "$CONSOLE_COUNT"
fi

# Test 7.2: Verify ILogger is used instead
LOGGER_COUNT=$(grep -c 'logger.Log' "Infrastructure/DependencyInjection.cs" 2>/dev/null)
if [ "$LOGGER_COUNT" -ge 5 ]; then
    pass "DependencyInjection.cs has $LOGGER_COUNT logger.Log calls (>= 5 expected)"
else
    fail "DependencyInjection.cs should have >= 5 logger.Log calls" ">= 5" "$LOGGER_COUNT"
fi

# ==============================================================================
section "ADDITIONAL FUNCTIONAL TESTS (with API key)"
# ==============================================================================

# Verify multiple endpoints still work correctly with authentication
for endpoint in "Students" "BaseQuestions" "Cuts" "Modules" "Programs"; do
    BODY=$(curl -s -H "X-Api-Key: $API_KEY" "$BASE_URL/api/$endpoint")
    if echo "$BODY" | grep -q "totalCount"; then
        pass "$endpoint endpoint returns data with API key"
    else
        fail "$endpoint should return data with API key" "contains 'totalCount'" "${BODY:0:100}"
    fi
done

# Verify Swagger still works
HTTP_CODE=$(curl -s -o /dev/null -w "%{http_code}" "$BASE_URL/swagger/v1/swagger.json")
if [ "$HTTP_CODE" = "200" ]; then
    pass "Swagger documentation still accessible"
else
    fail "Swagger should still be accessible" "200" "$HTTP_CODE"
fi

# ==============================================================================
# SUMMARY
# ==============================================================================
echo ""
echo -e "${BOLD}============================================${NC}"
echo -e "${BOLD}TEST RESULTS${NC}"
echo -e "${BOLD}============================================${NC}"
echo -e "  Total:  $TOTAL"
echo -e "  ${GREEN}Passed: $PASSED${NC}"
echo -e "  ${RED}Failed: $FAILED${NC}"
echo ""

if [ "$FAILED" = "0" ]; then
    echo -e "${GREEN}${BOLD}ALL TESTS PASSED!${NC}"
    exit 0
else
    echo -e "${RED}${BOLD}$FAILED TEST(S) FAILED${NC}"
    exit 1
fi
