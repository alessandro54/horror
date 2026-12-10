# Narrative Horror — First Room

Unity 6.7 LTS (6000.7.0f1), Universal 3D / URP, using the installed Input System.

## Play

Open `Assets/_Game/Scenes/FirstRoom.unity`, press Play, and click **Enter the room**.
If the scene has not been generated yet, choose **Horror > Build First Room** from
the Unity menu. Running it again opens the existing scene without overwriting edits.

| Control | Action |
| --- | --- |
| WASD / arrow keys | Walk |
| Mouse | Look |
| Shift | Walk slowly |
| E | Inspect a note; press a door button; open or close the door |
| F | Toggle flashlight |
| Esc | Pause / camera settings; close note |

Losing application focus releases the cursor and pauses movement. Re-enter through
the pause screen. Mouse sensitivity, vertical field of view, optional head bob, and
inverted vertical look can be adjusted there. Settings currently last for the session.

## First playable scope

A furnished blockout with collision, warm desk lighting, cool window lighting, a
flashlight, one readable letter, and an opening door connecting to a corridor and
second room. The scene tests room scale,
first-person comfort, and the inspect/read loop. It has no completed story, enemies,
sound design, save system, or final art yet. Head bob defaults off, and the camera
does not apply motion blur or roll.

Runtime scripts live in `Assets/_Game/Scripts`; the scene generator and structural
validation command live in `Assets/_Game/Editor`. Scene objects and materials are
saved as ordinary editable Unity assets, not generated when the game runs.

Choose **Horror > Validate First Room** to check scene wiring, interaction objects,
floor collision under the player, camera count, and materials. Play-test movement,
interaction reach, pause/resume, and note closing in the Game view after changes.

In Play mode, **Horror > Run Play Mode Smoke Check** checks wall collision with
the actual character controller, note and door raycasts, reading state, and pause
state. It temporarily moves the player and restores the original position, leaving
the game paused. Successful results are written to `Logs/FirstRoomSmokeCheck.txt`.

## Corridor and second room

Choose **Horror > Add Corridor and Second Room** once to extend an existing first
room. The tool opens the north wall, adds a hinged door, and places illuminated
wall buttons on both sides. In Play mode, approach a button, aim at it, and press
**E**. Red means closed, amber means moving, and green means open. The door itself
also accepts **E**. Step clear of its swing; it stops if the player blocks it.

Walk through the opening, follow the lit corridor, and enter the second room.
Everything is in the same scene; there is no loading screen or teleport. You can
walk back and close the door using either button.

The extension is grouped under **Corridor and second room** in the Hierarchy.
Running the tool again validates the existing extension instead of duplicating it.
Choose **Horror > Validate Corridor** for structural checks, or in Play mode choose
**Horror > Test Corridor in Play Mode** to test the switch, door animation, collision,
and traversal in both directions. The test restores the player's starting position
and writes successful results to `Logs/CorridorSmokeCheck.txt`.
