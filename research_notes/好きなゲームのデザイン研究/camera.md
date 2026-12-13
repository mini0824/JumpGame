# Camera angle and framing for a 3D charge-and-jump game (sky and horizon vs. distance judgment)

Context: the current camera has pitch 50°, yaw 45°, vertical FOV 22° and distance 31, and shows no sky. Platforms alternate between +X and +Z. The game runs on PC at 16:9 landscape for now, with mobile planned later.

Research note: the web search tool returned few primary sources with exact camera numbers for commercial games. Where a number below is calculated rather than sourced, it is marked as an inference. Viewing footage was not possible.

---

## 1. What camera setups do known charge-jump and distance-judgment games use, and why?

### Takeaway
Jump Jump (跳一跳)-style games use a fixed, non-rotating, orthographic or near-orthographic diagonal view, with blocks spawning only along the two ground axes. The camera only translates after each landing. Depth readability comes from consistent scale, a fixed angle, and a shadow directly under the airborne character, not from perspective cues. Side views are the clearest for judging jump distance, which is why the purest distance-judgment game (Stick Hero) is 2D side-on.

### Cited Findings
- **Jump Jump clone, camera type.** A detailed Three.js reverse-engineering of 跳一跳 uses an **orthographic camera**. The author's reasoning: with an orthographic camera, an object's on-screen size doesn't depend on its distance from the camera, which matches the flat look of the original. — [深度解析,用Threejs临摹微信跳一跳 (juejin)](https://juejin.cn/post/6844903966573068302)
- **Jump Jump clone, camera angles.** The same clone places the camera at a **35° vertical angle and a 225° horizontal angle** (a 45° diagonal) and calls `lookAt` on the origin. The author chose these by observing the game, not from a spec. — [juejin](https://juejin.cn/post/6844903966573068302)
- **Jump Jump clone, camera motion.** After each spawn or landing, the camera **only translates**, in a 500 ms tween toward the midpoint of the last two props plus a fixed offset, with Y fixed. The viewing angle never changes. The light, its target and the ground also move so shadows stay stable. — [juejin](https://juejin.cn/post/6844903966573068302)
- **Jump Jump clone, spawn directions.** New props spawn along either X or Z, chosen at random, with a random gap. This is the same structure as our game. — [juejin](https://juejin.cn/post/6844903966573068302)
- **Other clones.** Other clones use a perspective camera instead, for example a 75° FOV with a hand-set offset, so the clone landscape isn't uniform. — search result summary of [gitee aquajerry/miniplane](https://gitee.com/aquajerry/miniplane) (not fetched directly)
- **Crossy Road.** It is commonly described as isometric. I found no developer source confirming whether it uses orthographic or perspective projection, or what its FOV is. — [Roblox DevForum thread (unsourced claim)](https://devforum.roblox.com/t/how-would-i-make-a-camera-like-crossy-road/1839291)
- **Isometric tradeoff.** Unity's own guidance: in isometric views "Objects don't shrink as they get farther away... The catch is that depth can be harder to judge." It also says side views make jumps and distances relative to the character easiest to judge, but "give less information about what's far ahead." — [Unity blog: Camera 101](https://unity.com/blog/video-game-camera-perspectives)
- **What each view handles badly.** "first-person poorly handles distance, isometric poorly handles height, and side-view poorly handles depth". Also, "side-view games give excellent information about ballistic trajectories." — [Game Developer: The Curse of the Camera](https://gamedeveloper.com/design/the-curse-of-the-camera)
- **Mario 3D Land / 3D World camera.** Nintendo's 3D Mario team moved to a camera that keeps a set distance in a set direction from Mario, which doesn't revolve around the course, so players are less likely to get lost. — search summary of [Iwata Asks: Super Mario 3D World](https://www.nintendo.co.uk/Iwata-Asks/Iwata-Asks-Super-Mario-3D-World/Super-Mario-3D-World/3-An-Instinctively-Good-Feeling-/3-An-Instinctively-Good-Feeling--829583.html) (direct fetch failed on a certificate error, so this is a paraphrase)
- **Shadow rule in 3D Mario.** Hayashida (3D Land): "if an object is in the air, there is a shadow directly beneath it", and "If you look at the shadow of a Coin or Block, you know that is where you should jump." — [Iwata Asks: Super Mario 3D Land, "It's So High I'm Scared"](https://www.nintendo.com/en-gb/Iwata-Asks/Iwata-Asks-SUPER-MARIO-3D-LAND/Vol-1-SUPER-MARIO-3D-LAND/4-It-s-So-High-I-m-Scared-/4-It-s-So-High-I-m-Scared--216999.html)
- **Blob shadows.** They are described as a "generous lie": a dark circle projected straight down that shows where the player will land, with an example spec of a 50-unit raycast, a 0.01 surface offset, and a shrink rate of 0.05 per unit of height down to a minimum scale of 0.5. Without one, players can't tell whether they are above a platform or well to the side. The same module lists other distance aids: consistent scale, collectible trails toward the next platform, and a fixed camera like Crash Bandicoot's for readability. — [Game Bootcamp: 3D Platformer module](https://seanking11.github.io/gamebootcamp/modules/12-3d-platformer)
- **Developer reports.** One developer write-up says jump and run games usually rely on a blob shadow to show players where they will land. An indie developer said players struggled with depth in their 3D platformer and wished they had added a blob shadow. — search summaries of [simonschreibt.de](https://simonschreibt.de/page/3/) and [itch.io post](https://itch.io/post/11541516) (anecdotal)
- **Stick Hero (Ketchapp).** You hold to extend a stick to exactly the length that reaches the next platform. Its listings confirm the mechanic (precise distance judgment) but don't state the camera; it's a 2D side-on game. — [App Store: Stick Hero](https://apps.apple.com/us/app/stick-hero/id918338898?l=ru)
- **Nesky's GDC talk.** John Nesky (camera designer on *Journey*) gave the GDC 2014 talk "50 Game Camera Mistakes". Its one quoted line: "Cameras are most noticeable when they fail." The written sources don't list the 50 points. — [Game Developer](https://gamedeveloper.com/design/video-50-common-game-camera-mistakes----and-how-to-fix-them), [GDC Vault](https://gdcvault.com/play/1020460/50-Camera)

### Inferences
- The 35°/225° orthographic Jump Jump setup is close to our current 50°/45° view with a 22° telephoto FOV, which is near-orthographic. The genre convention is a fixed diagonal camera with no rotation. Its benefit is that both jump axes look symmetric on screen, so a learned "hold time to screen distance" mapping transfers between X and Z jumps.
- A blob or drop shadow, plus a fixed scale, matters more for landing judgment than the exact angle. Nintendo states a design rule that anything airborne casts a shadow directly beneath it.

### Gaps
- No primary source for Jump Jump's exact official camera numbers. The 35° figure is a clone author's estimate.
- No verified camera numbers for Helix Jump, Stack, Jump Ball, Crossy Road or Getting Over It. Helix and Stack are vertical, single-axis games, so their camera problem differs: they look down or across a tower, with no horizontal distance judgment.
- The full list from Nesky's talk wasn't accessible as text; the video is on GDC's YouTube channel.

---

## 2. Tradeoffs of a lower pitch (20–35°) and a more side-on yaw, and how to fix them

### Takeaway
Lowering the pitch shrinks the on-screen length of forward (depth) distances in proportion to sin(pitch), which makes "how far is it" harder to read. Keeping the jump mostly along the screen's horizontal axis avoids that problem. With a telephoto FOV like our 22°, the sky only appears at a very low pitch, so seeing the horizon effectively means widening the FOV or lowering the pitch a lot. Shadows, landing markers and keeping jumps across the screen are the standard fixes.

### Cited Findings
- **FOV and flattening.** A smaller FOV makes the camera appear to zoom in, flattens perspective and makes edges less angled. — [GDQuest glossary: field of view](https://school.gdquest.com/glossary/field_of_view)
- **Isometric means orthographic.** Isometric games usually use an orthographic camera with no perspective at all. — [Unity 2D perspectives reference](https://docs.unity.com/en-us/engine/6000.3/manual/unity2d/2d-game-development/2d-game-perspective-reference.md)
- **Wide FOV and speed.** A wider field of view can make movement feel faster. — [Unity blog: Camera 101](https://unity.com/blog/video-game-camera-perspectives)
- **Depth cues.** Monocular depth cues create an illusion of depth but are weaker for judging exact 3D position, which matters for jumping. — search summary of [Game Developer: Farewell bad 3D](https://gamedeveloper.com/design/farewell-bad-3d)
- **Side views.** Side views keep everything on one depth plane and give "excellent information about ballistic trajectories". The cost is poor information about depth. — [The Curse of the Camera](https://gamedeveloper.com/design/the-curse-of-the-camera)
- **Outlines.** Outline the stepping platforms in views where platforms may be obscured. — [The Curse of the Camera](https://gamedeveloper.com/design/the-curse-of-the-camera)

### Inferences (geometry, calculated, not sourced)
- **Foreshortening.** A world distance d along the camera's ground-forward axis appears on screen with length of about d·sin(pitch). A distance along the screen's horizontal axis appears at full length d.
  - Pitch 50° gives 0.77, pitch 35° gives 0.57, pitch 25° gives 0.42 and pitch 20° gives 0.34.
  - At 25° pitch, a forward gap looks less than half as long as the same sideways gap. Perspective also shrinks it further with distance.
- **Current yaw of 45°.** Both +X and +Z jumps are diagonal on screen. Each jump has a horizontal component of 0.71·d and a vertical component of 0.71·d·sin(pitch).
  - At 50° pitch, the on-screen vector is about (0.71, 0.54), an angle of about 37° above horizontal.
  - At 25° pitch it becomes (0.71, 0.30), about 23° above horizontal. Jumps look more sideways, and the length is still mostly carried by the horizontal component.
  - So lowering the pitch at the current 45° yaw hurts distance judgment less than it would for a pure "into the screen" jump. Most of the readable length is already horizontal.
- **When the horizon becomes visible.** On a flat ground plane, the horizon is visible only if pitch < vFOV/2. With vFOV 22°, that means pitch < 11°.
  - The horizon sits at a normalized height of tan(pitch)/tan(vFOV/2) above screen center.
  - Some concrete setups:

| Setup | tan(pitch)/tan(vFOV/2) | Sky band at top of frame |
|---|---|---|
| vFOV 22°, pitch 8° | 0.72 | about 14% |
| vFOV 35°, pitch 12° | 0.67 | about 16% |
| vFOV 45°, pitch 15° | 0.65 | about 18% |
| vFOV 50°, pitch 20° | 0.78 | about 11% |
| vFOV 60°, pitch 25° | 0.81 | about 10% |

  - A pitch of 20–35° with the current 22° FOV will never show sky over flat ground. Tall scenery (trees, distant hills, clouds placed on a backdrop) would be needed instead.
- **Wider FOV costs.** A wider FOV adds perspective size change: near platforms look bigger than far ones. That breaks the "consistent scale" rule that helps learned distance judgment. A middle ground is a vFOV of about 30–40°, a pitch of about 12–20°, and a camera placed so that every jump runs mostly across the screen.
- **Fixes, roughly in order of impact:**
  1. Make jumps mostly horizontal on screen: a side-on yaw or a per-jump camera rotation, covered in question 3.
  2. A blob or drop shadow under the airborne character (already present), plus a subtle landing ring or highlight on the target platform.
  3. Keep the platform scale consistent and the camera angle fixed while the player is charging.
  4. Use telephoto (narrow) FOV for the gameplay plane and push the scenery into far layers.
  5. Optionally, show a charge preview such as an arc or a distance tick, if it fits the design. That makes the game easier and reduces the skill element.

### Gaps
- I found no published player study measuring distance-judgment error against camera pitch for this genre. The numbers above are geometry, not playtest data.
- The shadow-vs-depth thesis ([DiVA](https://www.diva-portal.org/smash/get/diva2:1441836/FULLTEXT01.pdf)) couldn't be parsed, so its results aren't included.

---

## 3. Could the camera rotate so each jump is seen mostly from the side, showing horizon and sky?

### Takeaway
Geometrically yes. Two options work with alternating +X/+Z platforms:
- **(a)** A fixed yaw looking perpendicular to the overall direction of progress, so the path runs left to right across the screen.
- **(b)** A camera that rotates 90° at each landing so the next jump is always seen from the side.

A side view gives the best trajectory readability (sourced). However, I found no documented commercial charge-jump example of option (b), and the genre's precedent is a fixed, non-rotating camera.

### Cited Findings
- **Side views and trajectories.** Side views give "excellent information about ballistic trajectories", which makes them the natural platformer view. — [The Curse of the Camera](https://gamedeveloper.com/design/the-curse-of-the-camera)
- **Unity on side views.** Side views make it easiest to judge jumps and distances relative to the character, but show less of what's far ahead. — [Unity blog](https://unity.com/blog/video-game-camera-perspectives)
- **Fixed vs. rotating cameras.** Nintendo reported that a camera fixed in direction and distance means players are less likely to get lost than with a camera that revolves around the course. That argues against frequent rotation. — [Iwata Asks: 3D World](https://www.nintendo.co.uk/Iwata-Asks/Iwata-Asks-Super-Mario-3D-World/Super-Mario-3D-World/3-An-Instinctively-Good-Feeling-/3-An-Instinctively-Good-Feeling--829583.html) (paraphrase via search summary)
- **Jump Jump never rotates.** The Jump Jump clone's camera never rotates; it only translates. — [juejin](https://juejin.cn/post/6844903966573068302)
- **Stick Hero.** A side-on precedent for pure distance judgment, in 2D. — [App Store](https://apps.apple.com/us/app/stick-hero/id918338898?l=ru)

### Inferences
- **Option (a): fixed perpendicular yaw.** The camera looks horizontally along (1,0,−1)/√2 or its opposite, perpendicular to the average progress direction (1,0,1). Both +X and +Z jumps then go to the right on screen.
  - Each jump has a horizontal component of 0.71·d.
  - One jump type comes slightly toward the camera and the other slightly away, with a depth component of ±0.71·d·sin(pitch).
  - Pros: horizon and sky can show (low pitch plus wider FOV), the world scrolls like a side-scroller, the camera is stable, and the 16:9 landscape width is used for the run.
  - Con: the two jump types tilt in opposite screen directions, a mild asymmetry the player must learn.
  - This seems the lowest-risk way to show the meadow and horizon.
- **Option (b): per-jump 90° rotation.** For +X jumps the camera looks along ±Z; for +Z jumps it looks along ∓X. Every jump becomes a pure left-to-right side view with no depth component, so it is the best for judgment.
  - Costs: a 90° swing every 1–2 seconds can disorient players and feel busy, the background sweeps past constantly, and the rotation must finish before the player starts charging.
  - Mitigations: rotate only during the landing settle (around 300–500 ms, comparable to the clone's 500 ms tween), use an ease-in-out curve, and keep the horizon line at a constant screen height so the sky stays put.
- **A hybrid** may be the best compromise: option (a) as the base, plus a small yaw nudge of ±10–20° toward side-on for the upcoming jump.
- Treat all of this as hypotheses for a quick A/B prototype. The Unity Cinemachine blend options make this cheap to try.

### Gaps
- No sourced commercial example of a charge-jump game that rotates the camera per jump.
- No sourced example of a 3D Jump Jump-like game using a fixed side-on yaw with a visible horizon.

---

## 4. How Subway Surfers, Mario Kart Tour, Fall Guys and Stumble Guys show sky and horizon while staying readable

### Takeaway
I found reliable sourced detail only for Subway Surfers. It hides the infinite draw distance with a curved-world effect: the track bends down with distance to create an artificial horizon. No sourced pitch or FOV numbers were found for any of the four games.

### Cited Findings
- **Subway Surfers.** The track is curved to deal with the infinite draw distance, which creates an artificial horizon the player can't see past. Implementations use a curved-world vertex shader. — [Curved World lab write-up](https://tac382-20253.github.io/lab06_03.html)
- **FOV axis.** FOV numbers depend on the axis. On 16:9, a vertical FOV of about 59–60° equals a horizontal FOV of about 90°, so published "FOV" numbers must be checked for axis. Unity's Camera FOV is vertical by default. — search summaries of [Steam discussion](https://steamcommunity.com/app/801800/discussions/0/592892605319107944) and [itch.io post](https://itch.io/post/7703200)
- **FOV defaults.** Set an FOV default suited to the expected viewing environment, since a single default can't account for screen size or viewing distance. — [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/if-the-game-uses-field-of-view-3d-engine-only-set-an-appropriate-default-for-the-expected-viewing-environment/)
- **Parallax.** Background layers that move more slowly than foreground layers give a sense of depth. — [Unity blog](https://unity.com/blog/video-game-camera-perspectives)

### Inferences
- Techniques that apply to our game, based on general practice and not specific to these titles:
  - a curved-world or downward-bend shader for distant ground to make a clean horizon;
  - a separate far backdrop layer (sky gradient, distant hills, clouds) that moves at a reduced rate (parallax), or a skybox;
  - distance fog that fades distant ground into the sky color, so the horizon reads as depth rather than a hard edge;
  - the character placed in the lower third of the frame, with the horizon in the upper quarter.
- The art direction rules in the project forbid generic gradients, so the sky and fog treatment should follow `docs/ART_DIRECTION.md`.

### Gaps
- No sourced camera pitch, FOV or character screen position for Subway Surfers, Mario Kart Tour, Fall Guys or Stumble Guys. Searches returned only general engine and forum material. Getting these would need footage frame analysis or community wiki pages.

---

## 5. Landscape vs portrait framing for later mobile support

### Takeaway
Portrait is the norm for one-handed hypercasual mobile games. A common multiplatform pattern is portrait on mobile and landscape on PC. Supporting both orientations costs extra design work. A side-on camera that runs the path left to right suits landscape. In portrait it needs a tighter follow or a diagonal path, while Jump Jump's diagonal, into-the-screen progress fits portrait naturally.

### Cited Findings
- **One hand vs. two.** Portrait games are typically designed to be playable with one hand; landscape typically uses both thumbs. — search summary of [itch.io post](https://itch.io/post/1886024)
- **Hypercasual fit.** One-hand portrait design may suit most hypercasual titles. — [GameAnalytics: mobile vs desktop UI](https://www.gameanalytics.com/blog/mobile-desktop-ui-design)
- **Hybrid pattern.** Portrait on mobile with landscape on PC is described as a good option for multiplatform releases. — search summary of [Myoden devlog: Screen Orientation](https://myoden.itch.io/myoden/devlog/170959/devlog-002-screen-orientation)
- **Cost of both orientations.** Supporting both orientations requires a lot of extra design work. — search summary of [Unity Learn: Selecting an orientation](https://learn.unity.com/pathway/mobile-ar-development/unit/ar-experience-design/tutorial/selecting-an-orientation-for-your-ar-game)
- **Industry claims.** Colonist.io claims that 95% of mobile games are portrait-first. This is a company claim and should be treated with caution. — [Colonist blog](https://blog.colonist.io/why-colonist-is-going-portrait-on-mobile)
- **Allow both.** Accessibility guidance recommends allowing play in both orientations where possible. — [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/allow-play-in-both-landscape-and-portrait/)

### Inferences
- If mobile will be portrait, the camera design should hold up in a 9:16 frame:
  - Jump Jump's diagonal view puts the next platform up and to the side, which fits a tall frame.
  - A pure side-on camera in portrait leaves a short horizontal span for the next platform. It needs a tighter zoom or the camera centered between the current and next platform.
- In portrait, sky and horizon get a larger share of a tall frame. A low-pitch camera could show a big sky band while the gameplay sits in the lower half.
- Unity keeps the vertical FOV fixed, so switching from 16:9 to 9:16 shrinks the horizontal view a lot. Plan to drive the FOV from aspect ratio, or frame by the needed horizontal span, for example with Cinemachine's group framing.

### Gaps
- No sourced data on whether charge-jump games specifically perform better in portrait or in landscape.
