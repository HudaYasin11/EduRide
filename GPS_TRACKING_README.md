# EduRide — Live Bus Tracking Module

A minimal, demo-ready Live Bus Tracking module added to EduRide with **no external hardware**, **no new NuGet packages**, and **no EF Core migrations**.

---

## Files Changed

| File | Summary of Change |
| --- | --- |
| `EduRideCode/EduRideCode/Program.cs` | Added thread-safe in-memory `ConcurrentDictionary<int, (double Lat, double Lng, DateTime UpdatedAt)>`, `BusLocationDto` record, and 3 Minimal API endpoints (`POST /api/bus/location`, `GET /api/bus/{busId:int}/location`, `GET /api/buses/locations`) right before `app.Run();`. |
| `EduRideCode/EduRideCode/Pages/Driver/Dashboard.cshtml` | Added a compact **Live Bus Location Sharing** card with Bus ID input (default `1`, displaying `@Model.AssignedBusNumber` for reference), **Start Live GPS** (`navigator.geolocation.watchPosition`), **Simulate Demo Route** (5 sample Lahore coordinates every 3s), **Stop**, and live status readout. |
| `EduRideCode/EduRideCode/Pages/Student/TrackETA.cshtml` | Added a compact **Live Bus Map** card (reusing the page's existing Leaflet `1.9.4` CDN imports) with a Bus ID input (default `1`), polling `GET /api/bus/{busId}/location` every 3s, auto-panning moving marker, and status badge (`Waiting for signal...` / `Offline` / `Live` / `Connection Error`). |
| `EduRideCode/EduRideCode/Pages/Admin/Dashboard.cshtml` | Added a compact **Live Fleet Map** card at the bottom loading Leaflet `1.9.4` from unpkg CDN and polling `GET /api/buses/locations` every 3s to show/update markers for all broadcasting buses (`Bus #<id> (Live)` popups). |
| `GPS_TRACKING_README.md` | Added this documentation file at the repo root. |

### Untouched Areas Confirmation

No changes were made to:
- Existing business logic or `BL/` services
- `Services/`
- Database models (`Models/`) or `EduRideDbContext`
- EF Core migrations (`Migrations/`)
- Authentication, session configuration, or existing page models (`.cshtml.cs`)
- Existing layout, styles, widgets, or ETA calculations

---

## How the Live GPS Flow Works

```text
Driver Phone GPS / Simulate Demo Route
        │
        ▼  POST /api/bus/location  { busId, latitude, longitude }
In-Memory Store (ConcurrentDictionary in Program.cs)
        │
        ├──► GET /api/bus/{busId}/location   ──► Student Live Bus Map (Leaflet.js, 3s poll)
        └──► GET /api/buses/locations        ──► Admin Live Fleet Map (Leaflet.js, 3s poll)
```

- **Storage:** Thread-safe `ConcurrentDictionary<int, (double Lat, double Lng, DateTime UpdatedAt)>` inside `Program.cs`. Locations reset when the server restarts (no database writes required).
- **Validation:** `POST /api/bus/location` requires `busId > 0` and stores the timestamp as `DateTime.UtcNow`.
- **API Endpoints:**
  - `POST /api/bus/location` → accepts `{ "busId": 1, "latitude": 31.5204, "longitude": 74.3587 }`, returns `200 OK { "status": "saved", "busId": 1 }` (or `400 Bad Request` if `busId <= 0`).
  - `GET /api/bus/{busId:int}/location` → returns `{ "busId": 1, "latitude": ..., "longitude": ..., "updatedAt": "..." }` or `404 Not Found` if not broadcasting.
  - `GET /api/buses/locations` → returns a JSON array of all currently broadcasting buses.

---

## How to Run the App

From inside `EduRideCode/EduRideCode`:

```powershell
cd EduRideCode/EduRideCode

# Set your MySQL / TiDB Cloud connection string using User Secrets
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_HOST;Port=4000;Database=eduride;Uid=YOUR_USER;Pwd=YOUR_PASSWORD;SslMode=Required;"

# Run the application
dotnet run
```

*(Note: `EduRideCode.csproj` already defines a `<UserSecretsId>`, so no `dotnet user-secrets init` is needed.)*

---

## How to Demo It Live

### Option A: Indoors / Localhost (Side-by-Side Browser Tabs)
1. Start the app locally with `dotnet run` (e.g., `https://localhost:<port>` or `http://localhost:<port>`).
2. Open three browser tabs (or side-by-side windows):
   - **Tab 1 — Driver Dashboard** (`/Driver/Dashboard`): Keep Bus ID set to `1` and click **Simulate Demo Route**. It loops through 5 Lahore coordinates every 3 seconds and shows the last sent coordinates.
   - **Tab 2 — Student Track ETA** (`/Student/TrackETA`): Keep Bus ID set to `1` in the **Live Bus Map** card. The badge switches from `Waiting for signal...` to `Live`, and the marker moves smoothly across Lahore.
   - **Tab 3 — Admin Dashboard** (`/Admin/Dashboard`): Scroll to the **Live Fleet Map** card. You will see `Bus #1 (Live)` updating every 3 seconds.
3. *(Optional)* Change Bus ID to `2` in a second Driver tab and click **Simulate Demo Route** to see multiple buses moving simultaneously on the Admin fleet map.
4. Click **Stop** on the Driver tab to stop broadcasting.

### Option B: Real Phone GPS (HTTPS Required)
Mobile browsers require a secure context (`https://`) for `navigator.geolocation.watchPosition()`:
1. Deploy EduRide to **Render** (or another HTTPS host) using the existing `Dockerfile` / `render.yaml`.
2. Open the deployed HTTPS URL on a phone, log in as a Driver, and navigate to `/Driver/Dashboard`.
3. Confirm the Bus ID and tap **Start Live GPS**, granting location permission when prompted.
4. Open `/Student/TrackETA` and `/Admin/Dashboard` on a laptop (or another device) to watch the real GPS marker move live.
