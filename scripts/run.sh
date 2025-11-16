#!/bin/bash
# Bash script to run the Task Manager API
# Usage: ./scripts/run.sh

echo "Starting Task Manager API..."
echo ""

# Navigate to the API project directory
PROJECT_PATH="$(cd "$(dirname "$0")/../src/TaskManager.Api" && pwd)"

if [ ! -d "$PROJECT_PATH" ]; then
    echo "Error: Project directory not found at $PROJECT_PATH"
    exit 1
fi

cd "$PROJECT_PATH"

# Run the application
echo "Running: dotnet run"
echo ""
dotnet run

