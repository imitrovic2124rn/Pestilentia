# Depth chart | Pilot guide and implementation

## Phase 18 | Tracking

Select a ready action in the map notes or B journal. The asterisk marks the tracked room and a plus indicates another opportunity in a visited room. Unknown destinations show a question mark. Select a room to see records, VF-4 findings and sealed passages. Use suggested priority to clear manual tracking. A local source investigation appears on discovery.

Press **M** during an active expedition. Press M again, use Return, or press Esc to leave. Opening pauses the simulation, releases the cursor and stops ordinary equipment input. The keyboard shortcut is fixed. No rebinding UI was added.

- Drag to pan. Drag with the right button or use Rotate to orbit around the vertical axis.
- Use the wheel or slider for magnification. On player centers the pilot. Reset fits discovered rooms.
- Select ALL or 0–5 to isolate an ecological band. Adjacent connections remain for context. Physical elevations in metres and ascent or descent labels distinguish local changes within one band.
- Pick a room to read its habitat, links, gate state, completed actions and recorded VF-4 entries. The white marker follows the real pilot position and facing. An asterisk marks a known objective room. Amber indicates a seal or raised shelf.
- Open **B** and the field journal to review the chapter, equipment, milestones, readings and optional fieldwork.

![Scripted expedition map](Phase17/Chart7843.png)

## Data flow

DepthChart is part of Voyage. It projects actual world coordinates onto an oblique view after yaw rotation. Vertical motion changes projected height. The display draws the graph's sampled path and shelf vertices and vertical reference lines. It is a schematic 3D projection. No extra world camera, mesh copy or persistent render texture is allocated by the map. ChartPlate exists only for Editor test captures.

Journey.Visited records entered rooms. A connection becomes known when both endpoints have been entered and the path is open. A selected room can show an uncharted exit without showing its destination. Gates are indicated from a known endpoint. The pilot can see the current task wording before locating its region. Exact unknown supplies and live creature positions are omitted. VF-4 records are room-level readings, never a live tracker. The journal uses those same records. A scan in a neighboring room can record a reading without revealing that room's full topology.

The layout fits a 1000 × 620 design surface into the current screen. At very low output resolutions, text can be small. Dense or projected-overlapping nodes can be separated by rotating, selecting a band or zooming. The chart uses immediate-mode controls. Pan, zoom and focus are transient. Save data consists of discovery lists and quest state.
