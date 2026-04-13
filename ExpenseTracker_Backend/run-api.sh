#!/bin/bash

PORT=5192
echo "🔍 Checking if port $PORT is in use..."
lsof -i :$PORT | grep -v COMMAND | awk '{print $2}' | xargs kill -9 2>/dev/null || true
sleep 1

echo "🚀 Starting API..."
dotnet run --project src/SmartExpenseTracker.API/SmartExpenseTracker.API.csproj