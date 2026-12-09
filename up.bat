@echo off
chcp 65001 >nul
cd /d "%~dp0"
if not exist .env copy .env.example .env >nul
docker compose up -d --build
docker compose ps
start "" http://localhost:8080/swagger
start "" http://localhost:5050
pause
