# Restaurant Management System - API Test Script (PowerShell)
# This script contains commands to test all API endpoints

# Set the base URL
$BaseURL = "https://localhost:5001/api"

# Ignore SSL certificate warnings (for development)
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

# ========================================
# CUSTOMER ENDPOINTS
# ========================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "CUSTOMER ENDPOINTS TEST" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Get all customers
Write-Host "`n[1] Getting all customers..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$BaseURL/customers" -Method Get -Headers @{"accept"="application/json"}

# Create customers
Write-Host "`n[2] Creating customers..." -ForegroundColor Yellow
$customer1 = @{
	firstName = "Ahmet"
	lastName = "Yilmaz"
	phoneNumber = "5551234567"
} | ConvertTo-Json

$response1 = Invoke-RestMethod -Uri "$BaseURL/customers" -Method Post -ContentType "application/json" -Body $customer1
$customer1Id = $response1.id
Write-Host "Created customer ID: $customer1Id" -ForegroundColor Green

$customer2 = @{
	firstName = "Mehmet"
	lastName = "Kaya"
	phoneNumber = "5559876543"
} | ConvertTo-Json

$response2 = Invoke-RestMethod -Uri "$BaseURL/customers" -Method Post -ContentType "application/json" -Body $customer2
$customer2Id = $response2.id
Write-Host "Created customer ID: $customer2Id" -ForegroundColor Green

# Get customer by ID
Write-Host "`n[3] Getting customer by ID ($customer1Id)..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$BaseURL/customers/$customer1Id" -Method Get -Headers @{"accept"="application/json"}

# Update customer
Write-Host "`n[4] Updating customer ($customer1Id)..." -ForegroundColor Yellow
$updateCustomer = @{
	firstName = "Ahmet"
	lastName = "Demir"
	phoneNumber = "5555555555"
} | ConvertTo-Json

Invoke-RestMethod -Uri "$BaseURL/customers/$customer1Id" -Method Put -ContentType "application/json" -Body $updateCustomer
Write-Host "Customer updated successfully" -ForegroundColor Green

# ========================================
# MENU ENDPOINTS
# ========================================

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "MENU ENDPOINTS TEST" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Get all menu items
Write-Host "`n[5] Getting all menu items..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$BaseURL/menu" -Method Get -Headers @{"accept"="application/json"}

# Create menu items
Write-Host "`n[6] Creating menu items..." -ForegroundColor Yellow

$menu1 = @{
	name = "Kebap"
	category = "Yemek"
	price = 45.50
} | ConvertTo-Json

$menuResponse1 = Invoke-RestMethod -Uri "$BaseURL/menu" -Method Post -ContentType "application/json" -Body $menu1
$menuId1 = $menuResponse1.id
Write-Host "Created menu item ID: $menuId1" -ForegroundColor Green

$menu2 = @{
	name = "Tiramisu"
	category = "Tattli"
	price = 12.00
} | ConvertTo-Json

$menuResponse2 = Invoke-RestMethod -Uri "$BaseURL/menu" -Method Post -ContentType "application/json" -Body $menu2
$menuId2 = $menuResponse2.id
Write-Host "Created menu item ID: $menuId2" -ForegroundColor Green

$menu3 = @{
	name = "Ayran"
	category = "Icecek"
	price = 3.50
} | ConvertTo-Json

$menuResponse3 = Invoke-RestMethod -Uri "$BaseURL/menu" -Method Post -ContentType "application/json" -Body $menu3
$menuId3 = $menuResponse3.id
Write-Host "Created menu item ID: $menuId3" -ForegroundColor Green

# Get menu item by ID
Write-Host "`n[7] Getting menu item by ID ($menuId1)..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$BaseURL/menu/$menuId1" -Method Get -Headers @{"accept"="application/json"}

# Update menu item
Write-Host "`n[8] Updating menu item ($menuId1)..." -ForegroundColor Yellow
$updateMenu = @{
	name = "Adana Kebap"
	category = "Yemek"
	price = 50.00
} | ConvertTo-Json

Invoke-RestMethod -Uri "$BaseURL/menu/$menuId1" -Method Put -ContentType "application/json" -Body $updateMenu
Write-Host "Menu item updated successfully" -ForegroundColor Green

# ========================================
# RESERVATION ENDPOINTS
# ========================================

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "RESERVATION ENDPOINTS TEST" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Get all reservations
Write-Host "`n[9] Getting all reservations..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$BaseURL/reservations" -Method Get -Headers @{"accept"="application/json"}

# Create reservation
Write-Host "`n[10] Creating reservation..." -ForegroundColor Yellow
$reservation = @{
	customerId = $customer1Id
	tableId = 1
	reservationDate = (Get-Date).AddDays(5).ToString("yyyy-MM-ddT19:00:00")
} | ConvertTo-Json

$reservationResponse = Invoke-RestMethod -Uri "$BaseURL/reservations" -Method Post -ContentType "application/json" -Body $reservation
$reservationId = $reservationResponse.id
Write-Host "Created reservation ID: $reservationId" -ForegroundColor Green

# Get reservation by ID
Write-Host "`n[11] Getting reservation by ID ($reservationId)..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$BaseURL/reservations/$reservationId" -Method Get -Headers @{"accept"="application/json"}

# ========================================
# ORDER ENDPOINTS
# ========================================

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "ORDER ENDPOINTS TEST" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Get all orders
Write-Host "`n[12] Getting all orders..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$BaseURL/orders" -Method Get -Headers @{"accept"="application/json"}

# Create order
Write-Host "`n[13] Creating order..." -ForegroundColor Yellow
$order = @{
	customerId = $customer1Id
	items = @(
		@{
			menuItemId = $menuId1
			quantity = 2
		},
		@{
			menuItemId = $menuId3
			quantity = 1
		}
	)
} | ConvertTo-Json

$orderResponse = Invoke-RestMethod -Uri "$BaseURL/orders" -Method Post -ContentType "application/json" -Body $order
$orderId = $orderResponse.id
Write-Host "Created order ID: $orderId" -ForegroundColor Green

# Get order by ID
Write-Host "`n[14] Getting order by ID ($orderId)..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$BaseURL/orders/$orderId" -Method Get -Headers @{"accept"="application/json"}

# Get daily sales
Write-Host "`n[15] Getting daily sales..." -ForegroundColor Yellow
$todayDate = (Get-Date).ToString("yyyy-MM-dd")
Invoke-RestMethod -Uri "$BaseURL/orders/daily-sales?date=$todayDate" -Method Get -Headers @{"accept"="application/json"}

# ========================================
# CLEANUP (Optional)
# ========================================

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "CLEANUP OPERATIONS (Optional)" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Cancel reservation
Write-Host "`n[16] Canceling reservation ($reservationId)..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$BaseURL/reservations/$reservationId" -Method Delete
Write-Host "Reservation canceled successfully" -ForegroundColor Green

# Delete menu item
Write-Host "`n[17] Deleting menu item ($menuId2)..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$BaseURL/menu/$menuId2" -Method Delete
Write-Host "Menu item deleted successfully" -ForegroundColor Green

# Delete customer
Write-Host "`n[18] Deleting customer ($customer2Id)..." -ForegroundColor Yellow
Invoke-RestMethod -Uri "$BaseURL/customers/$customer2Id" -Method Delete
Write-Host "Customer deleted successfully" -ForegroundColor Green

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "API TEST COMPLETED SUCCESSFULLY!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan

# Summary
Write-Host "`nTest Summary:" -ForegroundColor Yellow
Write-Host "- Created $customer1Id customer successfully" -ForegroundColor Green
Write-Host "- Created 3 menu items successfully" -ForegroundColor Green
Write-Host "- Created reservation successfully" -ForegroundColor Green
Write-Host "- Created order with total amount: $($orderResponse.totalAmount)" -ForegroundColor Green
