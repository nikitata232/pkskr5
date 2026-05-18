#!/bin/bash

echo "Запуск BlazorServer (API) на http://localhost:5000 ..."
cd BlazorServer && dotnet run --urls="http://localhost:5000" &
SERVER_PID=$!

sleep 2

echo "Запуск BlazorClient на http://localhost:5001 ..."
cd ../BlazorClient && dotnet run --urls="http://localhost:5001" &
CLIENT_PID=$!

echo ""
echo "Приложение запущено:"
echo "  API:    http://localhost:5000/api/products"
echo "  Клиент: http://localhost:5001"
echo ""
echo "Нажмите Ctrl+C для остановки."

trap "kill $SERVER_PID $CLIENT_PID 2>/dev/null" EXIT
wait
