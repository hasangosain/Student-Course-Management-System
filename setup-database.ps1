# PowerShell script to create PostgreSQL database
# Run this script before starting the application if database doesn't exist

$dbName = "scms_db"
$dbUser = "postgres"
$dbPassword = "H@yson#67890"
$dbHost = "localhost"
$dbPort = "5432"

Write-Host "Creating PostgreSQL database: $dbName" -ForegroundColor Green

# Check if psql is available
$psqlPath = Get-Command psql -ErrorAction SilentlyContinue
if (-not $psqlPath) {
    Write-Host "ERROR: psql command not found. Please ensure PostgreSQL is installed and in PATH." -ForegroundColor Red
    Write-Host "You can also create the database manually using pgAdmin or by running:" -ForegroundColor Yellow
    Write-Host "  psql -U postgres -c `"CREATE DATABASE $dbName;`"" -ForegroundColor Yellow
    exit 1
}

# Set PGPASSWORD environment variable
$env:PGPASSWORD = $dbPassword

# Create database (will fail if it already exists, which is fine)
$createDbCommand = "CREATE DATABASE $dbName;"
$result = & psql -h $dbHost -p $dbPort -U $dbUser -d postgres -c $createDbCommand 2>&1

if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Database '$dbName' created successfully!" -ForegroundColor Green
} else {
    if ($result -match "already exists") {
        Write-Host "✓ Database '$dbName' already exists." -ForegroundColor Yellow
    } else {
        Write-Host "✗ Error creating database:" -ForegroundColor Red
        Write-Host $result -ForegroundColor Red
        exit 1
    }
}

Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Start your application" -ForegroundColor White
Write-Host "2. The application will automatically create tables and seed data" -ForegroundColor White

