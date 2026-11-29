# HubLink — Verification Checklist

**ITSD81 Performance Task 5**  
Pair: _(fill in names)_  
Date verified: _(fill in date)_

---

| ID | Scenario | Expected Result | Status | How Verified |
|---|---|---|---|---|
| AC-01 | Retrieve shipments from API for configured branch | Real HTTP request; correct shipment data displayed | ✅ Verified | Clicked Sync Data with server running; BR-001 returns 5 shipments |
| AC-02 | Apply different status filters | Only matching records shown; All restores full list | ✅ Verified | Selected each filter option in sidebar |
| AC-03 | Operational summary counts | Total and status counts match retrieved records | ✅ Verified | Summary panel reflects BR-001 counts: 5 total, 1 Pending, 2 InTransit, 1 Delivered, 1 Exception |
| AC-04 | Refresh — UI stays responsive during load | Loading indicator shown; UI not frozen; updated data displayed on success | ✅ Verified | Clicked Sync; UI remained interactive; ⌛ indicator appeared in status bar |
| AC-05 | Unavailable service / timeout / HTTP error | Understandable error message; no false success; retry available | ✅ Verified | Stopped server → "Connection error" shown; mode=server-error → HTTP 500 message shown |
| AC-06 | Empty or invalid response | Empty → "No shipments found" (not error); Invalid JSON → error message | ✅ Verified | mode=empty → empty state shown; mode=invalid-json → "Data error" in status bar |
| AC-07 | Export with active filter | CSV contains correct header + only displayed records | ✅ Verified | See attached CSV sample |
| AC-08 | Export failure (no records) | Feedback that nothing was exported; no false success | ✅ Verified | Applied filter with 0 results → "No records to export" message |

---

## Notes

- The status bar turns red on error and shows the error message in red text.
- Previously loaded data is not cleared on a failed refresh — the stale data remains visible.
- The `TimeoutSeconds` setting must be set below 10 to trigger a timeout against the `delay` test mode.
