#!/bin/bash

# Tic-Tac-Toe Game - Build and Run Script
# This script helps you build and test the application

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Project directory
PROJECT_DIR="/home/muhammad-fasih/Downloads/Game_Project/TicTacToeGame"

echo -e "${BLUE}"
echo "╔════════════════════════════════════════════════════════════╗"
echo "║         TIC-TAC-TOE GAME - BUILD & RUN SCRIPT             ║"
echo "╚════════════════════════════════════════════════════════════╝"
echo -e "${NC}"

# Function to display menu
show_menu() {
    echo -e "${YELLOW}Select an option:${NC}"
    echo "1) Build the project"
    echo "2) Run as SERVER"
    echo "3) Run as CLIENT"
    echo "4) Clean build artifacts"
    echo "5) Run tests (start server + 2 clients)"
    echo "6) View database contents"
    echo "7) Reset database"
    echo "8) Exit"
    echo
    read -p "Enter choice [1-8]: " choice
}

# Function to build project
build_project() {
    echo -e "${BLUE}Building project...${NC}"
    cd "$PROJECT_DIR"
    dotnet build
    
    if [ $? -eq 0 ]; then
        echo -e "${GREEN}✓ Build successful!${NC}"
    else
        echo -e "${RED}✗ Build failed!${NC}"
        return 1
    fi
}

# Function to run server
run_server() {
    echo -e "${BLUE}Starting server...${NC}"
    read -p "Enter port (default 5000): " port
    port=${port:-5000}
    
    cd "$PROJECT_DIR"
    dotnet run server $port
}

# Function to run client
run_client() {
    echo -e "${BLUE}Starting client...${NC}"
    read -p "Enter host (default 127.0.0.1): " host
    host=${host:-127.0.0.1}
    
    read -p "Enter port (default 5000): " port
    port=${port:-5000}
    
    cd "$PROJECT_DIR"
    dotnet run client $host $port
}

# Function to clean build
clean_build() {
    echo -e "${BLUE}Cleaning build artifacts...${NC}"
    cd "$PROJECT_DIR"
    dotnet clean
    
    echo -e "${GREEN}✓ Clean complete!${NC}"
}

# Function to run full test
run_test() {
    echo -e "${BLUE}Starting full test scenario...${NC}"
    echo -e "${YELLOW}This will open multiple terminal windows.${NC}"
    echo -e "${YELLOW}Make sure you have a terminal emulator installed.${NC}"
    echo
    
    read -p "Press Enter to continue or Ctrl+C to cancel..."
    
    # Detect terminal emulator
    if command -v gnome-terminal &> /dev/null; then
        TERM_CMD="gnome-terminal"
    elif command -v xterm &> /dev/null; then
        TERM_CMD="xterm -e"
    elif command -v konsole &> /dev/null; then
        TERM_CMD="konsole -e"
    else
        echo -e "${RED}No suitable terminal emulator found!${NC}"
        echo "Please run server and clients manually in separate terminals."
        return 1
    fi
    
    cd "$PROJECT_DIR"
    
    # Start server
    echo -e "${GREEN}Starting server...${NC}"
    $TERM_CMD bash -c "cd $PROJECT_DIR && dotnet run server; exec bash" &
    sleep 2
    
    # Start client 1
    echo -e "${GREEN}Starting client 1...${NC}"
    $TERM_CMD bash -c "cd $PROJECT_DIR && echo 'Commands: REGISTER alice pass123, !join, MOVE 0 0, etc.' && dotnet run client; exec bash" &
    sleep 1
    
    # Start client 2
    echo -e "${GREEN}Starting client 2...${NC}"
    $TERM_CMD bash -c "cd $PROJECT_DIR && echo 'Commands: REGISTER bob pass456, !join, MOVE 1 1, etc.' && dotnet run client; exec bash" &
    
    echo -e "${GREEN}✓ Test environment started!${NC}"
    echo -e "${YELLOW}Check the new terminal windows to interact.${NC}"
}

# Function to view database
view_database() {
    DB_FILE="$PROJECT_DIR/TicTacToeGame.db"
    
    if [ ! -f "$DB_FILE" ]; then
        echo -e "${YELLOW}Database file not found. Run the server first to create it.${NC}"
        return
    fi
    
    if ! command -v sqlite3 &> /dev/null; then
        echo -e "${RED}sqlite3 command not found!${NC}"
        echo "Install with: sudo apt install sqlite3"
        return
    fi
    
    echo -e "${BLUE}Database contents:${NC}"
    echo -e "${YELLOW}Users Table:${NC}"
    sqlite3 "$DB_FILE" "SELECT * FROM Users;" -header -column
    
    echo
    echo -e "${YELLOW}User Count:${NC}"
    sqlite3 "$DB_FILE" "SELECT COUNT(*) as TotalUsers FROM Users;"
}

# Function to reset database
reset_database() {
    DB_FILE="$PROJECT_DIR/TicTacToeGame.db"
    
    if [ ! -f "$DB_FILE" ]; then
        echo -e "${YELLOW}Database file not found. Nothing to reset.${NC}"
        return
    fi
    
    echo -e "${RED}WARNING: This will delete all user data!${NC}"
    read -p "Are you sure? (yes/no): " confirm
    
    if [ "$confirm" == "yes" ]; then
        rm "$DB_FILE"
        echo -e "${GREEN}✓ Database reset complete!${NC}"
        echo "The database will be recreated when you start the server."
    else
        echo -e "${YELLOW}Reset cancelled.${NC}"
    fi
}

# Main loop
while true; do
    show_menu
    
    case $choice in
        1)
            build_project
            ;;
        2)
            run_server
            ;;
        3)
            run_client
            ;;
        4)
            clean_build
            ;;
        5)
            run_test
            ;;
        6)
            view_database
            ;;
        7)
            reset_database
            ;;
        8)
            echo -e "${GREEN}Goodbye!${NC}"
            exit 0
            ;;
        *)
            echo -e "${RED}Invalid option!${NC}"
            ;;
    esac
    
    echo
    read -p "Press Enter to continue..."
    clear
done
