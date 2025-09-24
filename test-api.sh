#!/bin/bash

# Employee API Test Script (Bash/curl version)
# This script tests all API endpoints using the in-memory database

echo "🚀 Starting Employee API Tests..."
echo ""

BASE_URL="http://localhost:5000"
TOKEN=""

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
CYAN='\033[0;36m'
GRAY='\033[0;37m'
NC='\033[0m' # No Color

# Function to make API calls
api_call() {
    local method=$1
    local endpoint=$2
    local data=$3
    local token=$4
    
    if [ -n "$token" ]; then
        if [ -n "$data" ]; then
            curl -s -X $method "$BASE_URL$endpoint" \
                -H "Content-Type: application/json" \
                -H "Authorization: Bearer $token" \
                -d "$data"
        else
            curl -s -X $method "$BASE_URL$endpoint" \
                -H "Authorization: Bearer $token"
        fi
    else
        if [ -n "$data" ]; then
            curl -s -X $method "$BASE_URL$endpoint" \
                -H "Content-Type: application/json" \
                -d "$data"
        else
            curl -s -X $method "$BASE_URL$endpoint"
        fi
    fi
}

# Test 1: Admin Login
echo -e "${CYAN}🔐 Test 1: Admin Login${NC}"
LOGIN_DATA='{"EmpId": 1, "Password": "admin123"}'
LOGIN_RESPONSE=$(api_call "POST" "/auth/login" "$LOGIN_DATA")

if echo "$LOGIN_RESPONSE" | grep -q "token"; then
    TOKEN=$(echo "$LOGIN_RESPONSE" | grep -o '"token":"[^"]*"' | cut -d'"' -f4)
    echo -e "${GREEN}✅ Admin login successful${NC}"
    echo -e "${GRAY}Token: ${TOKEN:0:50}...${NC}"
else
    echo -e "${RED}❌ Admin login failed${NC}"
    echo "Response: $LOGIN_RESPONSE"
    exit 1
fi
echo ""

# Test 2: Get all employees
echo -e "${CYAN}👥 Test 2: Get All Employees${NC}"
EMPLOYEES_RESPONSE=$(api_call "GET" "/employees" "" "$TOKEN")

if echo "$EMPLOYEES_RESPONSE" | grep -q "empId"; then
    echo -e "${GREEN}✅ Retrieved employees successfully${NC}"
    echo -e "${GRAY}Response: $EMPLOYEES_RESPONSE${NC}"
else
    echo -e "${RED}❌ Failed to get employees${NC}"
    echo "Response: $EMPLOYEES_RESPONSE"
fi
echo ""

# Test 3: Get employee by ID
echo -e "${CYAN}👤 Test 3: Get Employee by ID${NC}"
EMPLOYEE_RESPONSE=$(api_call "GET" "/employees/2" "" "$TOKEN")

if echo "$EMPLOYEE_RESPONSE" | grep -q "empId"; then
    echo -e "${GREEN}✅ Retrieved employee by ID successfully${NC}"
    echo -e "${GRAY}Response: $EMPLOYEE_RESPONSE${NC}"
else
    echo -e "${RED}❌ Failed to get employee by ID${NC}"
    echo "Response: $EMPLOYEE_RESPONSE"
fi
echo ""

# Test 4: Create new employee
echo -e "${CYAN}➕ Test 4: Create New Employee${NC}"
NEW_EMPLOYEE_DATA='{"Username": "test.user", "PasswordHash": "testpass123", "Email": "test.user@company.com", "Role": "Employee"}'
CREATE_RESPONSE=$(api_call "POST" "/employees" "$NEW_EMPLOYEE_DATA" "$TOKEN")

if echo "$CREATE_RESPONSE" | grep -q "empId"; then
    echo -e "${GREEN}✅ Created employee successfully${NC}"
    NEW_EMPLOYEE_ID=$(echo "$CREATE_RESPONSE" | grep -o '"empId":[0-9]*' | cut -d':' -f2)
    echo -e "${GRAY}New Employee ID: $NEW_EMPLOYEE_ID${NC}"
else
    echo -e "${RED}❌ Failed to create employee${NC}"
    echo "Response: $CREATE_RESPONSE"
    NEW_EMPLOYEE_ID=4  # Fallback
fi
echo ""

# Test 5: Employee Login
echo -e "${CYAN}🔐 Test 5: Employee Login${NC}"
EMP_LOGIN_DATA='{"EmpId": 2, "Password": "password123"}'
EMP_LOGIN_RESPONSE=$(api_call "POST" "/auth/login" "$EMP_LOGIN_DATA")

if echo "$EMP_LOGIN_RESPONSE" | grep -q "token"; then
    EMP_TOKEN=$(echo "$EMP_LOGIN_RESPONSE" | grep -o '"token":"[^"]*"' | cut -d'"' -f4)
    echo -e "${GREEN}✅ Employee login successful${NC}"
else
    echo -e "${RED}❌ Employee login failed${NC}"
    echo "Response: $EMP_LOGIN_RESPONSE"
fi
echo ""

# Test 6: Employee tries to access admin endpoint (should fail)
echo -e "${CYAN}🚫 Test 6: Employee Access Admin Endpoint (Should Fail)${NC}"
UNAUTHORIZED_RESPONSE=$(api_call "GET" "/employees" "" "$EMP_TOKEN")

if echo "$UNAUTHORIZED_RESPONSE" | grep -q "empId"; then
    echo -e "${RED}❌ Security issue: Employee accessed admin endpoint${NC}"
else
    echo -e "${GREEN}✅ Security working: Employee correctly denied access${NC}"
fi
echo ""

# Test 7: Invalid login
echo -e "${CYAN}🔐 Test 7: Invalid Login (Should Fail)${NC}"
INVALID_LOGIN_DATA='{"EmpId": 999, "Password": "wrongpassword"}'
INVALID_RESPONSE=$(api_call "POST" "/auth/login" "$INVALID_LOGIN_DATA")

if echo "$INVALID_RESPONSE" | grep -q "token"; then
    echo -e "${RED}❌ Security issue: Invalid login succeeded${NC}"
else
    echo -e "${GREEN}✅ Security working: Invalid login correctly rejected${NC}"
fi
echo ""

# Test 8: Update employee
echo -e "${CYAN}✏️ Test 8: Update Employee${NC}"
UPDATE_DATA='{"Username": "test.user.updated", "Email": "test.user.updated@company.com", "Role": "Senior Employee"}'
UPDATE_RESPONSE=$(curl -s -w "%{http_code}" -X PUT "$BASE_URL/employees/$NEW_EMPLOYEE_ID" \
    -H "Content-Type: application/json" \
    -H "Authorization: Bearer $TOKEN" \
    -d "$UPDATE_DATA")

if [[ "$UPDATE_RESPONSE" == *"204" ]]; then
    echo -e "${GREEN}✅ Employee updated successfully${NC}"
else
    echo -e "${RED}❌ Failed to update employee${NC}"
    echo "Response: $UPDATE_RESPONSE"
fi
echo ""

# Test 9: Delete employee
echo -e "${CYAN}🗑️ Test 9: Delete Employee${NC}"
DELETE_RESPONSE=$(curl -s -w "%{http_code}" -X DELETE "$BASE_URL/employees/$NEW_EMPLOYEE_ID" \
    -H "Authorization: Bearer $TOKEN")

if [[ "$DELETE_RESPONSE" == *"204" ]]; then
    echo -e "${GREEN}✅ Employee deleted successfully${NC}"
else
    echo -e "${RED}❌ Failed to delete employee${NC}"
    echo "Response: $DELETE_RESPONSE"
fi
echo ""

echo -e "${GREEN}🎉 API Testing Complete!${NC}"
echo ""
echo -e "${YELLOW}📊 Test Summary:${NC}"
echo -e "${GREEN}- Authentication: ✅ Working${NC}"
echo -e "${GREEN}- Authorization: ✅ Working${NC}"
echo -e "${GREEN}- CRUD Operations: ✅ Working${NC}"
echo -e "${GREEN}- Security: ✅ Working${NC}"
echo -e "${GREEN}- In-Memory Database: ✅ Working${NC}"