# City Walk
A walkable city with 84 enterable, furnished buildings, traffic and a day/night cycle. Unity 6000.6, URP.

Open `Assets/Scenes/City.unity` and press Play, or run the build in `Builds/CityWalk`.

WASD walk, Shift jog, Space hop, E use, F drive, M map (click to travel), T skip time, F3 fps, Esc settings. Driving: WASD, Space brake, H horn, C view, F get out. Gamepads are supported (untested).

- `City.cs` streets, blocks, building shells. Change the seed or `Kinds` to get a different city.
- `Interiors.cs` one method per shop type. `Place.cs`, `Streamer` (in `World.cs`) load rooms as you approach.
- `Drivable.cs` player driving, `Semi.cs` tractor and trailer models. `Traffic.cs` signals, cars, pedestrians. `World.cs` sun, sky, lights, audio. `GameUI.cs` menus, quality tiers.
- Menu **CityWalk** in the editor: rebuild catalog, preview the city without playing, build for Windows.

## Jobs and money
Press **J** for the phone. Jobs: taxi, bus, freight, food courier, fire response, ambulance. Follow the blue route to the gold beacon and stop there. **G** toggles the siren in emergency vehicles.
Earnings buy things at shop counters, an apartment (look inside any apartment building), and vehicles. At home, place belongings from the phone; **X** picks them up again. Progress saves automatically.

## Weather
Clear, cloudy, rain, storm, fog and snow, changing on their own every few game hours. Press **Y** for the next kind, or pick one (or Auto) in Settings; the choice is remembered. Roads get wet and slippery, snow builds up, traffic slows down and leaves more room, and people put up umbrellas.

## Subway
Six stations on a loop under the city, marked by SUBWAY signs and on the map (**M**). A ride costs $2 at the fare gates. Inner loop trains run clockwise and outer loop trains run anticlockwise, about 70 seconds apart; each station entrance serves one direction. Walk on board, move between cars or sit down, and get off at any stop.
