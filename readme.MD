# ARINC 429 Cockpit Dashboard

A real-time web dashboard that visualizes ARINC 429 flight data using cockpit-style instruments. Built with ASP.NET Core, SignalR, and HTML5 Canvas, this project simulates and displays key avionics parameters like airspeed, altitude, heading, pitch, roll, vertical speed, and turn rate.

---

##  Features

-  **Airspeed Gauge** — Circular needle-style indicator (Label 203)
-  **Altimeter Tape** — Vertical scroll showing altitude in feet (Label 204)
-  **Heading Compass** — 360° directional gauge (Label 260)
-  **Vertical Speed Tape** — Climb/descent rate in ft/min (Label 212)
-  **Attitude Indicator** — Pitch and roll visualization (Labels 320 & 321)
-  **Turn Rate Gauge** — Shows rate of turn in degrees/sec (Label 362)
-  **SignalR Streaming** — Real-time ARINC word updates from simulator
-  **Bit-Level Decoding** — Extracts label, SDI, data, SSM, and parity
-  **Canvas-Based UI** — Lightweight, responsive, and immersive

---

##  Architecture

```text
[Simulator] → SignalR → [ASP.NET Core Hub] → [Frontend Dashboard]
