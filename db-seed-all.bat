@echo off
REM =============================================
REM Matrix Authority BPM - Complete Database Seeding (Windows)
REM =============================================
REM Purpose: Execute all seed files in correct order
REM Date: 2025-11-18
REM =============================================

echo ======================================
echo Matrix Authority BPM - Database Seeding
echo ======================================
echo.

REM Database credentials
set DB_NAME=db_matrix_authority
set DB_USER=root

REM Prompt for password
set /p DB_PASS="Enter MySQL root password: "

echo.
echo Starting database seeding...
echo.

REM Execute seed files in order
echo ======================================
echo Step 1: Creating tables (migrations)
echo ======================================
echo Executing: db-migrations.sql
mysql -u%DB_USER% -p%DB_PASS% %DB_NAME% < db-migrations.sql
if errorlevel 1 (
    echo FAILED: Database Migrations
    pause
    exit /b 1
)
echo SUCCESS: Database Migrations
echo.

echo ======================================
echo Step 2: Seeding basic data
echo ======================================
echo Executing: db-seed.sql
mysql -u%DB_USER% -p%DB_PASS% %DB_NAME% < db-seed.sql
if errorlevel 1 (
    echo FAILED: Users and Applications
    pause
    exit /b 1
)
echo SUCCESS: Users and Applications (10 users, 6 apps)
echo.

echo ======================================
echo Step 3: Seeding roles
echo ======================================
echo Executing: db-seed-roles.sql
mysql -u%DB_USER% -p%DB_PASS% %DB_NAME% < db-seed-roles.sql
if errorlevel 1 (
    echo FAILED: Roles
    pause
    exit /b 1
)
echo SUCCESS: Roles (23 roles)
echo.

echo ======================================
echo Step 4: Seeding groups
echo ======================================
echo Executing: db-seed-groups.sql
mysql -u%DB_USER% -p%DB_PASS% %DB_NAME% < db-seed-groups.sql
if errorlevel 1 (
    echo FAILED: Groups
    pause
    exit /b 1
)
echo SUCCESS: Groups (21 groups)
echo.

echo ======================================
echo Step 5: Seeding approval templates (COMPREHENSIVE)
echo ======================================
echo Executing: db-seed-templates-comprehensive.sql
mysql -u%DB_USER% -p%DB_PASS% %DB_NAME% < db-seed-templates-comprehensive.sql
if errorlevel 1 (
    echo FAILED: Approval Templates
    pause
    exit /b 1
)
echo SUCCESS: Approval Templates (20 templates)
echo.

echo ======================================
echo Step 6: Seeding workflow rules (COMPREHENSIVE)
echo ======================================
echo Executing: db-seed-workflow-rules-comprehensive.sql
mysql -u%DB_USER% -p%DB_PASS% %DB_NAME% < db-seed-workflow-rules-comprehensive.sql
if errorlevel 1 (
    echo FAILED: Workflow Rules
    pause
    exit /b 1
)
echo SUCCESS: Workflow Rules (40+ rules)
echo.

echo ======================================
echo Step 7: Seeding sample approvals (COMPREHENSIVE)
echo ======================================
echo Executing: db-seed-approvals-sample.sql
mysql -u%DB_USER% -p%DB_PASS% %DB_NAME% < db-seed-approvals-sample.sql
if errorlevel 1 (
    echo FAILED: Sample Approval Requests
    pause
    exit /b 1
)
echo SUCCESS: Sample Approval Requests (43 requests)
echo.

echo.
echo ======================================
echo DATABASE SEEDING COMPLETED!
echo ======================================
echo.
echo Summary:
echo   - 10 Users created
echo   - 6 Applications created
echo   - 23 Roles created
echo   - 21 Groups created
echo   - 20 Approval Templates created (COMPREHENSIVE)
echo   - 40+ Workflow Rules created (COMPREHENSIVE)
echo   - 43 Approval Requests created (COMPREHENSIVE)
echo   - ~35 Pending Tasks (My Tasks)
echo   - ~18 Completed Requests (History)
echo.
echo You can now:
echo   1. Start backend: cd backend\MatrixAuthority.API ^&^& dotnet run
echo   2. Start frontend: cd frontend ^&^& npm run serve
echo   3. Login with: admin / admin123
echo.
echo ======================================
pause
