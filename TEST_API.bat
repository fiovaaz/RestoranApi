@echo off
REM Restaurant Management System - API Test Script
REM This script contains curl commands to test all API endpoints

REM Set the base URL
set BASE_URL=https://localhost:5001/api

REM ========================================
REM CUSTOMER ENDPOINTS
REM ========================================

REM Get all customers
echo Getting all customers...
curl -X GET "%BASE_URL%/customers" ^
  -H "accept: application/json"

REM Create a customer
echo.
echo Creating a customer...
curl -X POST "%BASE_URL%/customers" ^
  -H "Content-Type: application/json" ^
  -d "{\"firstName\":\"Ahmet\",\"lastName\":\"Yilmaz\",\"phoneNumber\":\"5551234567\"}"

REM Get customer by ID (adjust ID as needed)
echo.
echo Getting customer by ID...
curl -X GET "%BASE_URL%/customers/1" ^
  -H "accept: application/json"

REM Update customer
echo.
echo Updating customer...
curl -X PUT "%BASE_URL%/customers/1" ^
  -H "Content-Type: application/json" ^
  -d "{\"firstName\":\"Ahmet\",\"lastName\":\"Demir\",\"phoneNumber\":\"5559876543\"}"

REM Delete customer
echo.
echo Deleting customer...
curl -X DELETE "%BASE_URL%/customers/1"

REM ========================================
REM MENU ENDPOINTS
REM ========================================

REM Get all menu items
echo.
echo Getting all menu items...
curl -X GET "%BASE_URL%/menu" ^
  -H "accept: application/json"

REM Create menu item
echo.
echo Creating menu item...
curl -X POST "%BASE_URL%/menu" ^
  -H "Content-Type: application/json" ^
  -d "{\"name\":\"Kebap\",\"category\":\"Yemek\",\"price\":45.50}"

REM Create another menu item
echo.
echo Creating another menu item...
curl -X POST "%BASE_URL%/menu" ^
  -H "Content-Type: application/json" ^
  -d "{\"name\":\"Tiramisu\",\"category\":\"Tattli\",\"price\":12.00}"

REM Create third menu item
echo.
echo Creating third menu item...
curl -X POST "%BASE_URL%/menu" ^
  -H "Content-Type: application/json" ^
  -d "{\"name\":\"Ayran\",\"category\":\"Icecek\",\"price\":3.50}"

REM Get menu item by ID
echo.
echo Getting menu item by ID...
curl -X GET "%BASE_URL%/menu/1" ^
  -H "accept: application/json"

REM Update menu item
echo.
echo Updating menu item...
curl -X PUT "%BASE_URL%/menu/1" ^
  -H "Content-Type: application/json" ^
  -d "{\"name\":\"Adana Kebap\",\"category\":\"Yemek\",\"price\":50.00}"

REM Delete menu item
echo.
echo Deleting menu item...
curl -X DELETE "%BASE_URL%/menu/1"

REM ========================================
REM RESERVATION ENDPOINTS
REM ========================================

REM Get all reservations
echo.
echo Getting all reservations...
curl -X GET "%BASE_URL%/reservations" ^
  -H "accept: application/json"

REM Create reservation
echo.
echo Creating reservation...
curl -X POST "%BASE_URL%/reservations" ^
  -H "Content-Type: application/json" ^
  -d "{\"customerId\":1,\"tableId\":1,\"reservationDate\":\"2026-06-15T19:00:00\"}"

REM Get reservation by ID
echo.
echo Getting reservation by ID...
curl -X GET "%BASE_URL%/reservations/1" ^
  -H "accept: application/json"

REM Cancel reservation
echo.
echo Canceling reservation...
curl -X DELETE "%BASE_URL%/reservations/1"

REM ========================================
REM ORDER ENDPOINTS
REM ========================================

REM Get all orders
echo.
echo Getting all orders...
curl -X GET "%BASE_URL%/orders" ^
  -H "accept: application/json"

REM Create order
echo.
echo Creating order...
curl -X POST "%BASE_URL%/orders" ^
  -H "Content-Type: application/json" ^
  -d "{\"customerId\":1,\"items\":[{\"menuItemId\":2,\"quantity\":2},{\"menuItemId\":3,\"quantity\":1}]}"

REM Get order by ID
echo.
echo Getting order by ID...
curl -X GET "%BASE_URL%/orders/1" ^
  -H "accept: application/json"

REM Get daily sales
echo.
echo Getting daily sales for today...
for /f "tokens=1-3 delims=/ " %%a in ('date /t') do (set mydate=%%c-%%b-%%a)
curl -X GET "%BASE_URL%/orders/daily-sales?date=%mydate%" ^
  -H "accept: application/json"

echo.
echo Test script completed!
pause
