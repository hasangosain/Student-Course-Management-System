-- PostgreSQL script to manually create the database if needed
-- Run this in psql or pgAdmin if automatic creation fails

-- Create database (if it doesn't exist)
-- Note: You need to connect to 'postgres' database first to create scms_db
-- psql -U postgres -c "CREATE DATABASE scms_db;"

-- The application will create tables automatically using Entity Framework
-- But if you want to verify the database exists, run:
-- \l  (to list all databases)
-- \c scms_db  (to connect to scms_db)

