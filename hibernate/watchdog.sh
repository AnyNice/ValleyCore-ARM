#!/bin/sh
# ValleyCore hibernate watchdog:
# - freeze (docker pause) the game container after 0 players for 10 min
# - wake (docker unpause) when a real UDP packet to port 24644 is sniffed
# Safety valve: if /hibernate/DISABLED exists, do nothing at all.
#
# Wake logic (rewritten 2026-12-01): the previous version used
#   ( tcpdump -c 1 ... && touch /tmp/wake ) &
# and re-armed with `pkill tcpdump`. A tcpdump killed by SIGTERM exits 0,
# so every re-arm manufactured its own wake flag and the game woke itself
# ~40s after every freeze (6 out of 6 cycles). This version never trusts
# exit codes or flag files: the sniffer's stdout (packet lines only,
# stderr discarded) goes to /tmp/knock.out, and a wake counts as real
# only when that file is non-empty. The sniffer is tracked by PID and
# stopped with SIGKILL.

GAME=valleycore-arm
COUNT_FILE=/aos/ConnectionsCount.txt
LOG=/hibernate/watchdog.log
DISABLED=/hibernate/DISABLED
KNOCK_OUT=/tmp/knock.out
IDLE_FREEZE_SEC=600
GRACE_SEC=600
POLL=20

log() { echo "[$(date '+%F %T')] $*" >> "$LOG"; }
now() { date +%s; }

sniffer_pid=""

stop_sniffer() {
    if [ -n "$sniffer_pid" ]; then
        kill -9 "$sniffer_pid" 2>/dev/null
        sniffer_pid=""
    fi
}

start_sniffer() {
    stop_sniffer
    : > "$KNOCK_OUT"
    tcpdump -i any -nn -l -c 1 'udp and dst port 24644' > "$KNOCK_OUT" 2>/dev/null &
    sniffer_pid=$!
}

last_wake=$(now)
empty_since=0
armed=0

log "watchdog started (pid $$)"

while true; do
    if [ -f "$DISABLED" ]; then
        sleep $POLL
        continue
    fi

    st=$(docker inspect -f '{{.State.Paused}}' "$GAME" 2>/dev/null || echo unknown)
    n=$(tr -dc '0-9' < "$COUNT_FILE" 2>/dev/null)
    n=${n:-0}
    t=$(now)

    if [ "$st" = "true" ]; then
        if [ "$armed" -eq 0 ]; then
            start_sniffer
            armed=1
            log "ARMED: game is frozen, wake sniffer armed"
        elif [ -s "$KNOCK_OUT" ]; then
            pkt=$(head -1 "$KNOCK_OUT")
            stop_sniffer
            if docker unpause "$GAME" >>"$LOG" 2>&1; then
                log "WAKE: real UDP knock on 24644 ($pkt), container unpaused"
            else
                log "WAKE FAILED: docker unpause returned error"
            fi
            last_wake=$t
            empty_since=0
            armed=0
        elif ! kill -0 "$sniffer_pid" 2>/dev/null; then
            log "WARN: sniffer died without a capture, restarting it"
            start_sniffer
        fi
    elif [ "$st" = "false" ]; then
        armed=0
        stop_sniffer
        if [ "$n" -gt 0 ]; then
            empty_since=0
        else
            [ "$empty_since" -eq 0 ] && empty_since=$t
            idle_for=$((t - empty_since))
            since_wake=$((t - last_wake))
            if [ "$idle_for" -ge $IDLE_FREEZE_SEC ] && [ "$since_wake" -ge $GRACE_SEC ]; then
                if docker pause "$GAME" >>"$LOG" 2>&1; then
                    log "FREEZE: 0 players for ${idle_for}s, container paused"
                else
                    log "FREEZE FAILED: docker pause returned error"
                fi
                empty_since=0
            fi
        fi
    else
        log "WARN: cannot inspect game container state (state=$st)"
    fi

    sleep $POLL
done
