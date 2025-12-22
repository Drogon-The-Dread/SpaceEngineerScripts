AutomaticOreDetector
=====================

Overview
--------
A vanilla Space Engineers programmable-block script that implements a simple scouting system using IGC broadcasts only.

Roles
-----
- Drone: runs on a scout drone programmable block. When commanded, it broadcasts its current coordinates, UTC timestamp, and the drone name.
- Base: runs on a base programmable block. Listens for broadcasts, deduplicates by coordinate string, persists results in `Storage`, and writes a human-readable list to text panels on the same construct.

Do I need two scripts?
----------------------
No — the same compiled script works for both roles. You set which role a programmable block should act as by setting its `CustomData` to `role=drone` or `role=base` (or run the PB with argument `role:drone` / `role:base` which stores it in `CustomData`). After changing role, re-run the PB once to apply.

Commands
--------
- Drone programmable block:
  - `mark` or `scan` — broadcast current position (X,Y,Z) with timestamp and drone name.
  - `help` — show drone commands via `Echo`.
- Base programmable block:
  - `list` — immediately write stored entries to any text panels on the same construct.
  - `clear` — clear stored entries.
  - `help` — show base commands via `Echo`.

Message format
--------------
Broadcast message payload (string):

coordX,coordY,coordZ|timestampISO|droneName

Example:

1234,56,-789|2025-12-18T12:34:56.7890000Z|Scout-1

Persistence
-----------
Entries are stored in the programmable block `Storage` field, one per-line, using the message format above.

Customization ideas
-------------------
- Use distance-based clustering instead of exact-string deduplication.
- Add a maximum number of stored entries.
- Format the LCD output into a simple grid map (requires more UI code and space math).

Installation
------------
- Build the MDK project and copy the compiled script into the programmable block (or use the MDK packaging tools).
- Put the script on the drone/base programmable block and set `CustomData` to the appropriate role or run with `role:drone` / `role:base`.

License
-------
MIT-style - use as you wish in vanilla Space Engineers.
