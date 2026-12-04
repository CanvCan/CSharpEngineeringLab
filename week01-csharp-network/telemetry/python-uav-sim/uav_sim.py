import socket
import struct
import time
import math
import random

TARGET_IP = "127.0.0.1"
TARGET_PORT = 9000
HZ = 20
PACKET_LOSS_RATE = 0.05  # 5% simulated UDP packet loss

# 32-byte Big-Endian layout matching C# TelemetryPacket:
# > : Big-Endian (Network Byte Order)
# I : uint32  Seq         (4 bytes)
# Q : uint64  TimestampMs (8 bytes)
# f : float32 Altitude    (4 bytes)
# f : float32 Speed       (4 bytes)
# f : float32 Battery     (4 bytes)
# f : float32 Lat         (4 bytes)
# f : float32 Lon         (4 bytes)
PACKET_FORMAT = ">IQfffff"


def main():
    sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    seq = 0
    battery = 35.0  # Starts at 35% so low-battery alert triggers quickly
    lat, lon = 38.4622, 27.2165  # Bornova / Izmir

    print(f"[UAV Sim] Sending 32-byte UDP telemetry to {TARGET_IP}:{TARGET_PORT} at {HZ} Hz...")
    print("[UAV Sim] Press Ctrl+C to stop.\n")

    try:
        while True:
            seq += 1
            timestamp_ms = int(time.time() * 1000)
            altitude = 120.0 + 15.0 * math.sin(seq * 0.1)
            speed = 18.0 + 2.5 * math.cos(seq * 0.05)
            battery = max(0.0, battery - 0.15)
            lat += 0.0001
            lon += 0.0001

            # Simulate random UDP packet loss
            if random.random() < PACKET_LOSS_RATE:
                print(f"[UAV Sim] (Simulated drop) Skipped Seq #{seq}")
                time.sleep(1.0 / HZ)
                continue

            payload = struct.pack(
                PACKET_FORMAT,
                seq,
                timestamp_ms,
                altitude,
                speed,
                battery,
                lat,
                lon,
            )
            sock.sendto(payload, (TARGET_IP, TARGET_PORT))

            if seq % 20 == 0:
                print(f"[UAV Sim] Sent Seq #{seq} | Bat: {battery:.1f}%")

            time.sleep(1.0 / HZ)
    except KeyboardInterrupt:
        print(f"\n[UAV Sim] Stopped after {seq} packets.")
    finally:
        sock.close()


if __name__ == "__main__":
    main()