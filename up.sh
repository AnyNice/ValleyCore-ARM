#!/bin/bash
cd "$(dirname "$0")"
export HOME=$PWD/.dockerhome
docker compose up -d > up.log 2>&1
echo "EXIT:$?" >> up.log
