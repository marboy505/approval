#!/bin/bash

# =============================================
# Matrix Authority BPM - Complete Database Seeding
# =============================================
# Purpose: Execute all seed files in correct order
# Date: 2025-11-18
# =============================================

echo "======================================"
echo "Matrix Authority BPM - Database Seeding"
echo "======================================"
echo ""

# Database credentials
DB_NAME="db_matrix_authority"
DB_USER="root"

# Prompt for password
echo "Enter MySQL root password:"
read -s DB_PASS

echo ""
echo "Starting database seeding..."
echo ""

# Function to execute SQL file
execute_sql() {
    local file=$1
    local description=$2

    echo "[$description]"
    echo "Executing: $file"

    mysql -u"$DB_USER" -p"$DB_PASS" "$DB_NAME" < "$file"

    if [ $? -eq 0 ]; then
        echo "✅ SUCCESS: $description"
    else
        echo "❌ FAILED: $description"
        exit 1
    fi
    echo ""
}

# Execute seed files in order
echo "======================================"
echo "Step 1: Creating tables (migrations)"
echo "======================================"
execute_sql "db-migrations.sql" "Database Migrations"

echo "======================================"
echo "Step 2: Seeding basic data"
echo "======================================"
execute_sql "db-seed.sql" "Users & Applications (10 users, 6 apps)"

echo "======================================"
echo "Step 3: Seeding roles"
echo "======================================"
execute_sql "db-seed-roles.sql" "Roles (23 roles)"

echo "======================================"
echo "Step 4: Seeding groups"
echo "======================================"
execute_sql "db-seed-groups.sql" "Groups (21 groups)"

echo "======================================"
echo "Step 5: Seeding approval templates (COMPREHENSIVE)"
echo "======================================"
execute_sql "db-seed-templates-comprehensive.sql" "Approval Templates (20 templates)"

echo "======================================"
echo "Step 6: Seeding workflow rules (COMPREHENSIVE)"
echo "======================================"
execute_sql "db-seed-workflow-rules-comprehensive.sql" "Workflow Rules (40+ rules)"

echo "======================================"
echo "Step 7: Seeding sample approvals (COMPREHENSIVE)"
echo "======================================"
execute_sql "db-seed-approvals-sample.sql" "Sample Approval Requests (43 requests)"

echo ""
echo "======================================"
echo "✅ DATABASE SEEDING COMPLETED!"
echo "======================================"
echo ""
echo "Summary:"
echo "  ✅ 10 Users created"
echo "  ✅ 6 Applications created"
echo "  ✅ 23 Roles created"
echo "  ✅ 21 Groups created"
echo "  ✅ 20 Approval Templates created (COMPREHENSIVE)"
echo "  ✅ 40+ Workflow Rules created (COMPREHENSIVE)"
echo "  ✅ 43 Approval Requests created (COMPREHENSIVE)"
echo "  ✅ ~35 Pending Tasks (My Tasks)"
echo "  ✅ ~18 Completed Requests (History)"
echo ""
echo "You can now:"
echo "  1. Start backend: cd backend/MatrixAuthority.API && dotnet run"
echo "  2. Start frontend: cd frontend && npm run serve"
echo "  3. Login with: admin / admin123"
echo ""
echo "======================================"
