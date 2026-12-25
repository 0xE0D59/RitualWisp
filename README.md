# RitualWisp

ExileCore2 plugin for Path of Exile 2 that shows where the Ritual favour wisp is.

## How it works

- Finds `Metadata/Monsters/LeagueRitual/RitualWispDaemon` entities.
- Draws a circle around each wisp and a line from your character to it.
- When you have `ritual_wisp_buff`, the nearest wisp switches to the "inside" colour.
- If you lose the buff while monsters near the wisp are alive, a warning appears above your character.

## Install

Copy this folder to `Plugins/Source/RitualWisp` and enable the plugin in the HUD.

## Settings

| Setting | Description |
|---|---|
| Circle radius | Size of the drawn circle, in grid units |
| Line thickness | Width of the line and circle outline |
| Color when outside / inside | Colours for the two states |
| Fill circle, Fill opacity | Semi-transparent circle fill |
| Warn when buff is lost | On-screen warning text |

The radius is an estimate. To calibrate it, walk into the circle until you get the buff, then move the slider so the edge is where you are standing.
