@echo off
rem Karnel Travel Guide - double-click to build the final submission ZIP (see make-zip.ps1)
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0make-zip.ps1"
