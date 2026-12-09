@echo off
chcp 65001 >nul
cd /d "%~dp0"
rem Зупиняє і видаляє контейнери. Volume pgdata залишається, тож дані зберігаються.
docker compose down
docker volume ls
pause
