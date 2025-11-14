#!/bin/bash

echo "🗑️  Resetting Matrix Authority Database..."
echo ""
echo "This will:"
echo "  1. Drop the existing database"
echo "  2. Create a new empty database"
echo "  3. Restart the backend (which will auto-seed data)"
echo ""

read -p "Are you sure you want to continue? (y/N): " -n 1 -r
echo
if [[ ! $REPLY =~ ^[Yy]$ ]]
then
    echo "❌ Cancelled"
    exit 1
fi

# MySQL credentials (sesuaikan dengan config.json)
MYSQL_USER="root"
MYSQL_PASS=""
DB_NAME="db_matrix"

echo "🔧 Dropping database if exists..."
mysql -u $MYSQL_USER -p$MYSQL_PASS -e "DROP DATABASE IF EXISTS $DB_NAME;" 2>/dev/null

echo "✨ Creating new database..."
mysql -u $MYSQL_USER -p$MYSQL_PASS -e "CREATE DATABASE $DB_NAME CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;" 2>/dev/null

echo "✅ Database reset complete!"
echo ""
echo "📋 Dummy data yang akan di-seed:"
echo "   ✅ 12 Users (dengan hierarchy manager)"
echo "   ✅ 11 Roles (CEO, Directors, Managers, Staff)"
echo "   ✅ 5 Approval Groups (Executive, Budget, IT Committee, dll)"
echo "   ✅ 5 Applications (PO System, Invoice, Budget, Leave, Asset)"
echo "   ✅ 3 Approval Templates dengan steps (4 types: SUPERVISORY, ROLE, GROUP, USER)"
echo "   ✅ 2 Workflow Rules (dengan conditions)"
echo "   ✅ 5 Approval Requests (Pending, Approved, Rejected)"
echo ""
echo "🚀 Restart backend untuk auto-seed data..."
echo "   Run: ./manage.py run backend dev"
echo ""
echo "📝 Login credentials:"
echo "   Username: admin"
echo "   Password: admin123"
echo ""
echo "   Other users (all with password: password123):"
echo "   - ceo, fin_director, fin_manager, fin_staff"
echo "   - it_director, it_manager"
echo "   - ops_director, ops_manager, ops_staff"
echo "   - hr_manager, purchasing_mgr"
