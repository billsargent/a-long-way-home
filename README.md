# Long Way Home
Two cities, Alderton and Saltmere, the countryside around them and the Coast Highway between: 814 enterable places, traffic, weather and a day/night cycle. Unity 6000.6, URP.

![Saltmere Pier and the big wheel at dusk](docs/screenshots/pier.jpg)

## Screenshots
| | |
|:---:|:---:|
| ![Downtown Alderton](docs/screenshots/downtown.jpg) | ![Alderton after dark](docs/screenshots/night.jpg) |
| Downtown Alderton | Alderton after dark |
| ![Market Plaza at sunset](docs/screenshots/plaza.jpg) | ![A Saltmere tram](docs/screenshots/tram.jpg) |
| Market Plaza at sunset | A Saltmere tram |
| ![Saltmere harbor and the MS Wanderlight](docs/screenshots/harbor.jpg) | ![The lido deck aboard](docs/screenshots/pool.jpg) |
| Saltmere harbor and the MS Wanderlight | The lido deck aboard |
| ![The Golden Gull casino](docs/screenshots/casino.jpg) | ![Saltmere beach](docs/screenshots/beach.jpg) |
| The Golden Gull casino | Saltmere beach |
| ![The lighthouse at Gull Point](docs/screenshots/lighthouse.jpg) | ![The Coast Highway](docs/screenshots/highway.jpg) |
| The lighthouse at Gull Point | The Coast Highway |
| ![Hollow Farm](docs/screenshots/farm.jpg) | ![Blackpine Sawmill](docs/screenshots/sawmill.jpg) |
| Hollow Farm | Blackpine Sawmill |
| ![Snow in Maple Hollow](docs/screenshots/snow.jpg) | ![Inside a bookstore](docs/screenshots/bookstore.jpg) |
| Snow in Maple Hollow | Inside a bookstore |
| ![The carousel on Saltmere Pier](docs/screenshots/carousel.jpg) | ![Fishing off the pier head](docs/screenshots/fishing.jpg) |
| The carousel on Saltmere Pier | Fishing off the pier head |
| ![Autumn woods](docs/screenshots/autumn.jpg) | ![The Corner Market](docs/screenshots/grocery.jpg) |
| Autumn woods | The Corner Market |

## The world in numbers
Counted from the running game.

| Locations | |
|:---|---:|
| Enterable places | **814** |
| Alderton | 384 |
| Saltmere and its outskirts | 374 |
| Village, farms and countryside | 56 |
| Houses / apartment buildings | 244 / 47 |
| Restaurants / cafes / bars | 44 / 35 / 16 |
| Offices / banks / warehouses | 53 / 30 / 66 |
| Hotels / libraries / galleries | 26 / 13 / 18 |
| Subway stations / tram stops | 14 / 8 |
| Cabins on the cruise ship | 514 |

| Doors | |
|:---|---:|
| Building entrances that open | 807 |
| Moving door leaves on them | 1,614 |
| Cabin doors on the cruise ship | 514 |
| Barns and the chapel, always open | 7 |

| People | |
|:---|---:|
| Inside buildings | 2,441 |
| Buildings with somebody in | 685 of 807 |
| Aboard the cruise ship | 308 |
| Walking the streets around you at any time | 46 |
| Different character models | 19 |

There are also 11,975 things to use or look at inside the buildings.

Open `Assets/Scenes/City.unity` and press Play, or run the build in `Builds/LongWayHome`.

WASD walk, Shift jog, Space hop, E use, F drive, M map (wheel to zoom, drag to move, click to travel), N minimap, P photo mode, T skip time, F3 fps, Esc settings. Driving: WASD, Space brake, H horn, C view, F get out. Every key and gamepad button can be changed under **Settings > Controls**, which also has field of view and invert look; **Settings > Help** explains everything in game. Gamepads are supported.

- `City.cs` streets, blocks, building shells. Change the seed or `Kinds` to get a different city.
- `Interiors.cs` one method per shop type. `Place.cs`, `Streamer` (in `World.cs`) load rooms as you approach.
- `Drivable.cs` player driving, `Semi.cs` tractor and trailer models. `Traffic.cs` signals, cars, pedestrians. `World.cs` sun, sky, lights, audio. `GameUI.cs` menus, quality tiers.
- `Highway.cs` the Coast Highway and its services, `Coast.cs` sea, beach, pier, big wheel and lighthouse, `Tram.cs` Saltmere's trams. `Subway.cs`, `SubwayBuild.cs` both subway lines.
- `CityOuter.cs` suburbs, downtown towers, industrial blocks. `Country.cs` land, country roads and streaming; `CountryFlora.cs` trees, grass, rocks; `CountryPlaces.cs` village and farms; `CountryOutposts.cs` cabins, camp, lookout, wind farm; `Herds.cs` animals; `CountryExtras.cs` fields, co-op, cottages, hedges and undergrowth; `Farming.cs` crops and owned farms, `Machines.cs` tractors, tools and combines, `FarmUI.cs` farm screens.
- `Harbor.cs` harbor and the land around Saltmere, `Ship.cs` and `ShipDecks.cs` the cruise ship, `Airport.cs`, `Plane.cs` aircraft and flying.
- `Timber.cs` logging camps and mills, `CountryGreen.cs` hedges and thickets. `CityCasino.cs` the casino, `CasinoUI.cs` its games.
- Menu **Long Way Home** in the editor: rebuild catalog, preview the city without playing, build for Windows.

## Out and about
- **Minimap**: a round, heading-up map in the corner shows the streets, your next stop and north. **N** hides it.
- **Photo mode**: **P** freezes the world and frees the camera. Fly with WASD, Q/E, zoom with the wheel, **[ ]** shifts the time of day, **F** cycles looks (warm, black and white, faded film, cool night), **G** adds focus blur, **Enter** saves a PNG to Pictures/Long Way Home.
- **People** notice you: they glance your way, say hello now and then, and complain if you bump into them or lean on the horn.
- **Map travel** fades out and back, and the clock moves on by about the length of the trip.
- **Fishing**: from the end of Saltmere Pier or the Stillwater jetty, **E** casts and **E** again strikes when the float dips. Catches sell on the spot.
- **Carousel**: $3 a ride on Saltmere Pier.
- **Food and rest** drain slowly. Snacks, coffee, meals, showers and sleep top them up; running low only slows you down. Settings has a *Food & rest: off* switch for a relaxed game.

## Seasons and sound
Seasons turn every six game days (or pick one in Settings): spring blossom, summer green, autumn colour with leaves thinning, and bare winter trees. Weather follows the season. After dark, windows light up and go out one by one through the evening. Surf, gulls, lapping lake water, the sawmill and a calliope by the pier carousel play when you are near them. The sea has shallows and foam along every beach and lake shore.

## Jobs and money
Press **J** for the phone. Jobs: taxi, bus, freight, food courier, fire response, ambulance, farm runs (needs a pickup), field work (uses the farmer's machines), tram driver (in Saltmere), log hauling (needs a log truck). Follow the blue route to the gold beacon and stop there. **G** toggles the siren in emergency vehicles.
Earnings buy things at shop counters, a home, and vehicles. Progress saves automatically.

## Your own apartment

Rent or buy from the board inside any of the eight apartment buildings. Rent is taken at midnight; four days behind means eviction, with belongings kept. From **J > My home**, place furniture (left click places, wheel or **R** turns, right click cancels, **X** picks up), hang pictures, change walls, floors and kitchen fronts, and set the ceiling lights. Furniture is sold in shops around the city. A more comfortable home makes a full sleep worth up to 25% extra job pay until midnight. The game starts at home once you have one.

## Weather
Clear, cloudy, rain, storm, fog and snow, changing on their own every few game hours. Press **Y** for the next kind, or pick one (or Auto) in Settings; the choice is remembered. Roads get wet and slippery, snow builds up, traffic slows down and leaves more room, and people put up umbrellas.

## Subway
Two lines under Alderton, fourteen stations, marked by SUBWAY signs and on the map (**M**). The **City line** loops the centre; the **Ring line** loops the outer districts, and the two meet at City Park / Park West and Market Plaza / Plaza East, joined by walkways. A ride costs $2 at the fare gates, and the ticket covers a change of line for ten minutes. Walk on board, move between cars or sit down, and get off at any stop.

## Coast Highway
Leaves the east side of Alderton, crosses over Orchard Lane and runs through the mountains to Saltmere: four lanes, about a mile and a half. Vehicles go faster on it. Summit Pass Services has fuel, food and the only gap to turn round.

## Saltmere and its trams
The second city is on the sea, with its own streets, shops and houses, a beach, a pier with a big wheel (buy a ticket at the booth, $5, and ride once round) and the lighthouse at Gull Point. Jobs use whichever city you are in.

A tram loop of eight stops circles the centre. **E** at a stop boards a waiting tram ($2), **E** gets off. **F** takes the controls: **W** go, **S** brake, **Space** brake hard, **H** bell, **C** view, **F** leave the cab once stopped. Trams stop for people and cars, and drive themselves when nobody takes them. Tram driver on the phone pays per passenger, more for stopping square and on time.

## Harbor and cruise ship
Saltmere's harbor has a palm promenade, a container yard, a marina and the **MS Wanderlight**, 270 m long, at the cruise terminal. Walk up the gangway and explore all ten decks: engine room and crew quarters, atrium, dining room, casino, shops, cafe, pub, theatre, nightclub, library, arcade, 514 furnished cabins with balconies, lido pool, buffet, gym, spa, water slide, mini golf, sports court, sky lounge and bridge. Use the stairs or the lifts. Rooms are built as you get near.

## Saltmere Airfield
South of Saltmere on Airport Road. Walk up to any trainer, biplane, jet or airliner and press **F**. **Shift** / **Ctrl** throttle, **S** pull up, **W** push down, **A** **D** roll, **Q** **E** rudder, **Space** brakes, **C** view, **F** gets out once stopped. Fly anywhere, over both cities, and land on the runway or any flat ground. A crash puts the aircraft back on its stand.

## The Golden Gull
The casino faces the sea in Saltmere. Slots, blackjack (dealer stands on 17, pays 3 to 2), roulette, video poker and the Wheel of Tides, all played with the money you carry: **E** at a machine or table, **Space** deals or spins, **Esc** leaves. It is play money only. The slot machines aboard the cruise ship work the same way.

## Logging country
Timber Road loops through the pines north-west of Alderton. Log trucks run all day between **Blackpine Camp**, **Larch Ridge Camp**, **Blackpine Sawmill**, the **Alder Paper Mill** and **Hollowell Furniture**. Cut the pines with an orange band behind either camp, work the saw or the bench, or take a log truck and choose Log hauling on the phone.

## City and country
Alderton is 8 by 8 blocks: the old core, downtown towers to the north, suburbs at the edges and industrial blocks. Four roads lead out to a ring road through forests, farmland and foothills:

- **Maple Hollow**, a village with shops, a chapel and houses, on the East Road.
- Six farms with barns you can walk into, big fields and animals. Every farm can be bought.
- **Stillwater** lake with a dock and campground, cabins in the woods, the **Lookout** at the top of Summit Road, and the Ridge wind farm.

Every road can be driven, and the route line works across town and country. Vehicles are slower off road and stop at deep water and cliffs. Graphics quality in Settings also sets view distance, tree detail and grass.

### Farming

Use the board at a farm's gate to buy it. The price includes the land, animals and machinery in the yard. **J**, My farms shows every field, the silo and hired crews.

1. **Till**: get in the tractor (**F**), back up to the cultivator, **E** to hitch, **R** to lower it in the field.
2. **Seed**: **E** drops a tool, then hitch the seeder. **X** picks wheat, corn, soybeans or sunflowers.
3. **Feed** (optional): the sprayer adds a third more grain. Crops then grow with the clock, a little faster in rain; **T** or sleeping skips ahead.
4. **Harvest**: take the combine, **R** lowers the header. With the trailer on its left, **E** unloads.
5. **Sell**: empty into your silo and sell by phone, or haul it to the Grain Co-op by Maple Hollow for about a fifth more.

Fields are saved cell by cell. No money yet? Take Field work on the phone.

## Releases
Push a tag such as `0.2.0` (no "v"), or run **Release** on the Actions tab with a version. The workflow builds the Windows player and publishes it with notes from the merged pull requests.

It needs a Unity licence in the repository secrets: `UNITY_EMAIL`, `UNITY_PASSWORD`, and either `UNITY_LICENSE` (the contents of a Personal `.ulf` file) or `UNITY_SERIAL`.
