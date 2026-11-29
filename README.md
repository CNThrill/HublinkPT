# HubLink — Regional Logistics Data Exchange

**ITSD81 Performance Task 5**  
Pair: _(fill in names)_

---

## Prerequisites

- .NET 10 SDK
- Windows x64 (the included local API server is Windows x64)

---

## Configuration

Open `appsettings.json` in the project root:

```json
{
  "HubLink": {
    "ServiceBaseAddress": "http://127.0.0.1:5080",
    "BranchCode": "BR-001",
    "TimeoutSeconds": 8
  }
}
```

| Key | Description |
|---|---|
| `ServiceBaseAddress` | Base URL of the HubLink API (no trailing slash) |
| `BranchCode` | Your assigned branch identifier (`BR-001`, `BR-002`, or `BR-003`) |
| `TimeoutSeconds` | HTTP request timeout in seconds (use a value < 10 to test timeout with `delay` mode) |

> **Note:** `appsettings.json` is copied to the output directory on every build. Edit the file in the project root, not in `bin/`.

---

## Running the Local API Server

1. Navigate to the `PT 5` folder.
2. Double-click **`Start-HubLink.cmd`** — keep that window open.
3. Verify the server is running by opening:  
   `http://127.0.0.1:5080/api/shipments?branchCode=BR-001`  
   You should see a JSON response with five shipments.

If port 5080 is in use, run **`Start-HubLink-5081.cmd`** instead and update `ServiceBaseAddress` to `http://127.0.0.1:5081`.

---

## Restoring Dependencies and Running the Application

```powershell
# From the HubLink project folder:
dotnet restore
dotnet run
```

Or to build and launch the executable directly:

```powershell
dotnet build -c Release
.\bin\Release\net10.0\HubLink.exe
```

---

## Testing Error Scenarios

Use the controlled test endpoint to verify error handling.  
Temporarily set `ServiceBaseAddress` to point at the test path, or construct the full URL manually:

| Scenario | URL to use |
|---|---|
| Normal retrieval | `http://127.0.0.1:5080/api/shipments?branchCode=BR-001` |
| Empty result | `http://127.0.0.1:5080/api/test/shipments?branchCode=BR-001&mode=empty` |
| HTTP 400 error | `http://127.0.0.1:5080/api/test/shipments?branchCode=BR-001&mode=bad-request` |
| HTTP 500 error | `http://127.0.0.1:5080/api/test/shipments?branchCode=BR-001&mode=server-error` |
| Invalid JSON | `http://127.0.0.1:5080/api/test/shipments?branchCode=BR-001&mode=invalid-json` |
| Timeout (set `TimeoutSeconds` < 10) | `http://127.0.0.1:5080/api/test/shipments?branchCode=BR-001&mode=delay` |
| Unreachable service | Stop the server window, then click Sync Data |

Restore `ServiceBaseAddress` to `http://127.0.0.1:5080` and the normal endpoint when done.

