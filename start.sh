#!/usr/bin/env bash

CYAN='\033[0;36m'
YELLOW='\033[1;33m'
GREEN='\033[0;32m'
RED='\033[0;31m'
MAGENTA='\033[0;35m'
GRAY='\033[0;90m'
NC='\033[0m'

for dir in Backend Frontend; do
    if [ ! -d "$dir" ]; then
        echo -e "${RED}Error: '${dir}/' directory not found in repository root.${NC}"
        exit 1
    fi
done

if ! command -v dotnet &> /dev/null; then
    echo -e "${RED}Error: 'dotnet' is not installed.${NC}"
    exit 1
fi

if ! command -v npm &> /dev/null; then
    echo -e "${RED}Error: 'npm' is not installed.${NC}"
    exit 1
fi

if [ ! -d "Frontend/node_modules" ]; then
    echo -e "${YELLOW}Frontend dependencies missing — running 'npm install'...${NC}"
    if ! (cd Frontend && npm install); then
        echo -e "${RED}Error: 'npm install' failed inside Frontend/.${NC}"
        exit 1
    fi
    echo -e "${GREEN}Frontend dependencies installed.${NC}\n"
fi

kill_port() {
    local port="$1"
    if ! command -v lsof &> /dev/null; then
        return 0
    fi
    local pid
    pid=$(lsof -ti:${port} 2>/dev/null)
    if [ -n "$pid" ]; then
        echo -e "${YELLOW}Killing process on port ${port} (PID: ${pid})${NC}"
        kill -9 "$pid" 2>/dev/null || true
        sleep 1
    fi
}

echo -e "\n${CYAN}=== Starting VorshanPass ===${NC}"
echo -e "${YELLOW}Backend : Backend/VorshanPass.Api/ -> http://localhost:5049${NC}"
echo -e "${YELLOW}Frontend: Frontend/                -> http://localhost:3000${NC}\n"

pids=()
names=()

echo -e "${GRAY}Checking ports...${NC}"
kill_port 5049   # backend
kill_port 3000   # frontend

cleanup() {
    echo -e "\n${YELLOW}Stopping processes...${NC}"

    for pid in "${pids[@]}"; do
        if kill -0 "$pid" 2>/dev/null; then
            echo -e "${MAGENTA}Stopping PID: ${pid}${NC}"
            kill "$pid" 2>/dev/null || true
        fi
    done

    for pid in "${pids[@]}"; do
        wait "$pid" 2>/dev/null || true
    done

    echo -e "${GREEN}All processes stopped.${NC}\n"
    exit 0
}

trap cleanup SIGINT SIGTERM

(
    cd Backend/VorshanPass.Api
    dotnet watch run
) &
pids+=($!)
names+=("Backend")

(
    cd Frontend
    npm run dev
) &
pids+=($!)
names+=("Frontend")

echo -e "${GREEN}Processes started:${NC}"
for i in "${!pids[@]}"; do
    echo -e "  ${names[$i]}  PID: ${pids[$i]}"
done
echo ""
echo -e "${GRAY}Press Ctrl+C to stop both processes.${NC}"

declare -A notified=()
while true; do
    sleep 1
    running=0

    for i in "${!pids[@]}"; do
        if kill -0 "${pids[$i]}" 2>/dev/null; then
            running=$((running + 1))
        elif [ -z "${notified[$i]}" ]; then
            notified[$i]=1
            echo -e "${YELLOW}${names[$i]} (PID: ${pids[$i]}) exited unexpectedly.${NC}"
        fi
    done

    if [ "$running" -eq 0 ]; then
        break
    fi
done

cleanup
