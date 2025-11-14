#!/bin/bash

# Kill process on a specific port
# Usage: ./kill-port.sh 5100

if [ -z "$1" ]; then
    echo "Usage: ./kill-port.sh <port>"
    echo "Example: ./kill-port.sh 5100"
    exit 1
fi

PORT=$1

echo "Checking for processes on port $PORT..."
PID=$(lsof -ti:$PORT)

if [ -z "$PID" ]; then
    echo "No process found on port $PORT"
else
    echo "Killing process(es) on port $PORT: $PID"
    kill -9 $PID
    echo "Process killed successfully!"
fi
