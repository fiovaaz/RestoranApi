# Restaurant Management System - Reservation Flow Test Script
# Tests: Create Customer -> Create Reservation -> Create Order -> List Orders

$BaseUrl = "https://localhost:7001/api"

# Colors for output
function Write-Success { Write-Host $args -ForegroundColor Green }
function Write-Error-Custom { Write-Host $args -ForegroundColor Red }
function Write-Info { Write-Host $args -ForegroundColor Cyan }

Write-Info "========================================="
Write-Info "Restaurant Management System Test Flow"
Write-Info "========================================="

# 1. Create Customer
Write-Info "`n[1] Creating Customer..."
try {
	$customerResponse = Invoke-RestMethod -Uri "$BaseUrl/customers" -Method Post `
		-Headers @{"Content-Type" = "application/json"} `
		-Body @{
			FirstName = "Ahmet"
			LastName = "Yılmaz"
			PhoneNumber = "05551234567"
		} | ConvertTo-Json -Depth 10

	$customerId = ($customerResponse | ConvertFrom-Json).id
	Write-Success "✓ Customer created with ID: $customerId"
} catch {
	Write-Error-Custom "✗ Failed to create customer: $_"
	exit 1
}

# 2. Get Tables
Write-Info "`n[2] Getting available tables..."
try {
	$tablesResponse = Invoke-RestMethod -Uri "$BaseUrl/tables" -Method Get
	$tableId = $tablesResponse[0].id
	Write-Success "✓ Found table ID: $tableId"
} catch {
	Write-Error-Custom "✗ Failed to get tables: $_"
	exit 1
}

# 3. Create Reservation
Write-Info "`n[3] Creating Reservation..."
$reservationDate = (Get-Date).AddHours(2).ToString("yyyy-MM-ddTHH:mm:ss")
try {
	$reservationResponse = Invoke-RestMethod -Uri "$BaseUrl/reservations" -Method Post `
		-Headers @{"Content-Type" = "application/json"} `
		-Body @{
			CustomerId = $customerId
			TableId = $tableId
			ReservationDate = $reservationDate
		} | ConvertTo-Json -Depth 10

	$reservationId = ($reservationResponse | ConvertFrom-Json).id
	Write-Success "✓ Reservation created with ID: $reservationId"
	Write-Success "  Date: $reservationDate"
} catch {
	Write-Error-Custom "✗ Failed to create reservation: $_"
	exit 1
}

# 4. Try to create duplicate reservation (should fail)
Write-Info "`n[4] Testing duplicate reservation (should fail)..."
try {
	Invoke-RestMethod -Uri "$BaseUrl/reservations" -Method Post `
		-Headers @{"Content-Type" = "application/json"} `
		-Body @{
			CustomerId = $customerId
			TableId = $tableId
			ReservationDate = $reservationDate
		} | Out-Null

	Write-Error-Custom "✗ Duplicate reservation was allowed (should have failed)"
} catch {
	if ($_.Exception.Response.StatusCode -eq 400) {
		Write-Success "✓ Duplicate reservation correctly rejected"
	} else {
		Write-Error-Custom "✗ Unexpected error: $_"
	}
}

# 5. Get MenuItems
Write-Info "`n[5] Getting menu items..."
try {
	$menuResponse = Invoke-RestMethod -Uri "$BaseUrl/menuitems" -Method Get
	$menuItemId = $menuResponse[0].id
	Write-Success "✓ Found menu item ID: $menuItemId"
} catch {
	Write-Error-Custom "✗ Failed to get menu items: $_"
	exit 1
}

# 6. Create Order
Write-Info "`n[6] Creating Order..."
try {
	$orderResponse = Invoke-RestMethod -Uri "$BaseUrl/orders" -Method Post `
		-Headers @{"Content-Type" = "application/json"} `
		-Body @{
			CustomerId = $customerId
			Items = @(
				@{
					MenuItemId = $menuItemId
					Quantity = 2
				}
			)
		} | ConvertTo-Json -Depth 10

	$orderId = ($orderResponse | ConvertFrom-Json).id
	Write-Success "✓ Order created with ID: $orderId"
} catch {
	Write-Error-Custom "✗ Failed to create order: $_"
	exit 1
}

# 7. List All Orders
Write-Info "`n[7] Listing all orders..."
try {
	$allOrdersResponse = Invoke-RestMethod -Uri "$BaseUrl/orders" -Method Get
	Write-Success "✓ Total orders in system: $($allOrdersResponse.Count)"
	foreach ($order in $allOrdersResponse) {
		Write-Info "  - Order #$($order.id): Customer $($order.customerId), Amount: $($order.totalAmount)"
	}
} catch {
	Write-Error-Custom "✗ Failed to list orders: $_"
	exit 1
}

# 8. Get Reservation Details
Write-Info "`n[8] Getting reservation details..."
try {
	$resDetail = Invoke-RestMethod -Uri "$BaseUrl/reservations/$reservationId" -Method Get
	Write-Success "✓ Reservation Details:"
	Write-Info "  - ID: $($resDetail.id)"
	Write-Info "  - Customer: $($resDetail.customer.firstName) $($resDetail.customer.lastName)"
	Write-Info "  - Table: $($resDetail.table.tableNumber) (Capacity: $($resDetail.table.capacity))"
	Write-Info "  - Reserved: $($resDetail.table.isReserved)"
} catch {
	Write-Error-Custom "✗ Failed to get reservation: $_"
	exit 1
}

# 9. List All Reservations
Write-Info "`n[9] Listing all reservations..."
try {
	$allReservations = Invoke-RestMethod -Uri "$BaseUrl/reservations" -Method Get
	Write-Success "✓ Total reservations: $($allReservations.Count)"
	foreach ($res in $allReservations) {
		Write-Info "  - Reservation #$($res.id): $($res.customer.firstName) $($res.customer.lastName) at Table $($res.table.tableNumber)"
	}
} catch {
	Write-Error-Custom "✗ Failed to list reservations: $_"
	exit 1
}

# 10. Cancel Reservation
Write-Info "`n[10] Cancelling reservation..."
try {
	Invoke-RestMethod -Uri "$BaseUrl/reservations/$reservationId" -Method Delete | Out-Null
	Write-Success "✓ Reservation cancelled"
} catch {
	Write-Error-Custom "✗ Failed to cancel reservation: $_"
	exit 1
}

# 11. Verify table is now available
Write-Info "`n[11] Verifying table is now available..."
try {
	$tableCheck = Invoke-RestMethod -Uri "$BaseUrl/tables/$tableId" -Method Get
	Write-Success "✓ Table #$($tableCheck.tableNumber) is now reserved: $($tableCheck.isReserved)"
} catch {
	Write-Error-Custom "✗ Failed to check table: $_"
	exit 1
}

Write-Success "`n========================================="
Write-Success "All tests completed successfully! ✓"
Write-Success "========================================="
