FROM debian:12-slim
RUN apt-get update && apt-get install -y --no-install-recommends \
    libsdl2-2.0-0 libopenal1 libicu72 xvfb x11vnc fluxbox procps ca-certificates \
    libgl1-mesa-dri libglx-mesa0 libegl-mesa0 libgles2-mesa-dev \
    imagemagick xdotool novnc websockify \
    && apt-get clean && rm -rf /var/lib/apt/lists/*
COPY entrypoint.sh /entrypoint.sh
RUN chmod +x /entrypoint.sh
ENV DISPLAY=:0
ENTRYPOINT ["/entrypoint.sh"]
