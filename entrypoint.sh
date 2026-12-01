#!/bin/bash
export HOME=/root
export DISPLAY=:0
export SMAPI_USE_CURRENT_SHELL=true
if [ "$DISPLAY_STACK" != "off" ]; then
rm -f /tmp/.X0-lock /tmp/.X11-unix/X0
Xvfb :0 -screen 0 1200x900x24 > /tmp/xvfb.log 2>&1 &
sleep 2
fluxbox > /tmp/fluxbox.log 2>&1 &
x11vnc -storepasswd "${VNC_PASSWORD:-changeme}" /tmp/vnc.pass >/dev/null 2>&1
x11vnc -forever -shared -rfbport 5900 -display :0 -rfbauth /tmp/vnc.pass -noxdamage > /tmp/vnc.log 2>&1 &
websockify --web=/usr/share/novnc/ 5800 localhost:5900 > /tmp/novnc.log 2>&1 &
sleep 1
fi
cd /game
exec bash -c 'tail -f /dev/null | ./smapi-wrapper.sh'
