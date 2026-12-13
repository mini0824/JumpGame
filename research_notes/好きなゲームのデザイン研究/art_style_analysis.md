# Visual-design analysis of reference games (Crossy Road, Subway Surfers, Mario Kart Tour, Fall Guys, Stumble Guys, Animal Crossing: New Horizons, Zooba) and voxel vs rounded style for an AI-agent-built 3D casual game

> Scope note for the report writer: primary sources (developer talks and art-director interviews) about these games' art direction are **thin**. Studios have said very little publicly about shading, palettes or camera numbers. Anything below marked "Observation" in the Inferences sections comes from the researcher's general knowledge of how these games look, not from a cited source. Treat it as a hypothesis to check against screenshots or gameplay, not as fact. Everything in "Cited Findings" has a source. Where the source was only a search-result excerpt and the full page was not read (403, 404 or 410), this is flagged.

---

## Q1. Per-game visual breakdown: shape language, proportions, scale, color/value, lighting, outlines, texture, camera, density

### Takeaway
The public record confirms only a few deliberate art decisions. Crossy Road rotated its camera because voxels look better at an angle, and it wanted obvious hitboxes and sharp edges. Fall Guys' characters were designed as "the funniest version", with stubby feet, big arms and round bean bodies, drawing on vinyl toys and simple shapes. Subway Surfers built tooling for cartoony squash-and-stretch. Zooba unified all characters under one art direction and replaced texture-swapped faces with rigged faces. Detailed shading and palette specifics are not documented publicly for any of the seven games.

### Cited Findings

**Crossy Road (Hipster Whale, 2014)**
- Art by Ben Weatherall, made in **Qubicle**, a voxel editor. He had "mastered" it within about a year. — [PocketGamer.biz, "Making of Crossy Road"](https://www.pocketgamer.biz/making-of-crossy-road/)
- Matt Hall wanted a **rotated camera because voxels look better at an angle**. Andy Sum feared it would hurt movement precision, but after Hall prototyped it Sum said "there was no denying that it looked 100 times better". Sum named the rotated camera and procedural generation as two pivotal moments in development. — [PocketGamer.biz](https://www.pocketgamer.biz/making-of-crossy-road/)
- Sum wanted "really obvious hit boxes and sharp edges" so players could judge hops precisely, and said finding a style that worked with the core gameplay was a particular challenge. — [PocketGamer.biz](https://www.pocketgamer.biz/making-of-crossy-road/)
- Characters are purely cosmetic but bring visual and audio quirks and environmental effects (e.g., a wizard zapping trees, a wolf switching day to night). — [PocketGamer.biz](https://www.pocketgamer.biz/making-of-crossy-road/)
- Crossy Road is the prime example of **"vector voxel art"**: curves are drawn only with 90-degree steps, giving a clean look that reads well at varying scales and suits low-spec devices. — [Game Developer, "Voxel art styles in video games"](https://gamedeveloper.com/art/voxelart-styles-in-video-games)
- Hyper-casual titles use highly simplified, clean geometric forms, as in Crossy Road, with bright but limited (often pastel) palettes and simple, soft-shadow lighting. — [80.lv, Alexey Shiyan, "Stylization in Video Games: A Deep Dive Analysis" (Feb 2025)](https://80.lv/articles/stylization-in-video-games-a-deep-dive-analysis/)
- GDC 2015 Free-to-Play Summit talk: "Crossy Road: A Whale of a Time" (Andy Sum and Matt Hall). It is mainly about business and design, and its art content was not verified. — [GDC Vault](https://gdcvault.com/play/1021897/Crossy-Road-A-Whale-of)
- The game was planned as a ~6-week project and took 12+ weeks. — search-result excerpt; see [Hipster Whale, Wikipedia](https://www.Wikipedia.org/wiki/Hipster_Whale) and [Thumbsticks](https://www.thumbsticks.com/crossy-road-how-hipster-whale-reinvented-free-to-play/)
- Characters had a slight squash-and-stretch when jumping. — fan-run site, low reliability: [shapes.inc fandom page](https://shapes.inc/fandom/crossy-road/author)

**Fall Guys (Mediatonic, 2020)**
- Design started from "what is the funniest, most hilarious version of this character", which led to "stubby little feet and big arms and round baked bean-style bodies". The team wanted the characters to fall over, not to be hyper-athletic. — search-result excerpt from [GGRecon, "Fall Guys developers reveal what makes their jelly beans so lovable"](https://www.ggrecon.com/articles/fall-guys-developers-reveal-what-makes-their-jelly-beans-so-lovable) (page now returns HTTP 410; quotes not verified first-hand)
- The style came from the lead artist and UI artist; one is "a fan of vinyl toys and likes simple shapes". The "floppy and jelly-like" feel was a big part of the appeal. (Attributed to "Pessina" in the excerpt.) — search-result excerpt, [ESPN, "Meet the minds behind Fall Guys costumes"](https://africa.espn.com/esports/story/_/id/29734365/meet-minds-fall-guys-costumes) / GGRecon (exact source of each quote unclear)
- Creative director Jeff Tanton: the characters are meant to fail for amusement but always get back up. Early prototype beans were "slightly more terrifying" before the cuter final look. — search-result excerpts; [Gfinity, concept art by the creative director](https://www.gfinityesports.com/article/fall-guys-concept-art-behind-the-scenes-creative-director-ps4-pc); [Kotaku, "The Art of Fall Guys"](https://kotaku.com/the-art-of-fall-guys-1845500683)
- Fall Guys is cited as a hyper-casual example of "minimalist shapes, and quirky characters". — [80.lv, Shiyan](https://80.lv/articles/stylization-in-video-games-a-deep-dive-analysis/)
- No Mediatonic tech-art talk on shaders, rim light or bevels was found.

**Stumble Guys (Kitka Games → Scopely, 2020)**
- Developed by the Finnish studio Kitka Games, reportedly with a team of about nine people. Acquired by Scopely on 8 Sept 2022. — [PocketGamer.biz](https://www.pocketgamer.biz/news/79575/scopely-acquires-stumble-guys-from-kitka-games/); [Scopely blog](https://scopely.com/blog/welcome-stumble-guys-to-the-scopely-portfolio/)
- Described as a "bright stylized chibi art style" with simple, expressive characters and cheerful level themes. — search-result excerpt ([App Store listing](https://apps.apple.com/sg/app/stumble-guys/id1541153375?uo=4) / [Scopely](https://www.scopely.com/en/news/scopely-reveals-what-makes-stumble-guys-a-success))
- TCRF found unused graphics, including a plate from Unity's Standard Assets and Unity primitives, which suggests the game is a Unity title. — [The Cutting Room Floor](https://www.tcrf.net/Stumble_Guys)

**Subway Surfers (SYBO/Kiloo, 2012)**
- SYBO built custom tooling in Maya and Unity, including its own Maya rigging system, "to create a cartoony style and energy" with squash-and-stretch. — [Unity case study, Subway Surfers](https://unity.com/resources/subway-surfers)
- The founders came from an animation school and made a Subway Surfers graduation film before the game. They came from graffiti, breakdancing and street-art subculture. — [PocketGamer.biz, "SYBO on the evolution of Subway Surfers"](https://www.pocketgamer.biz/sybo-on-the-evolution-of-subway-surfers); Unity blog Q&A (search-result excerpt only; [now 404](https://unity.com/blog/games/behind-the-scenes-of-subway-surfers-a-qa-with-sybo))
- The 2024 "Subway Surfers Classic" update temporarily returned the game to its 2012 design, including a "Pixel Jake" character that nods to the original art style. This shows the art has been reworked substantially since launch. — [BusinessWire press release, May 2024](https://www.businesswire.com/news/home/20240509909003/en/Subway-Surfers-Goes-Retro-with-Subway-Surfers-Classic%E2%80%9D-Taking-Players-Back-to-the-Original-Game-Design-In-Biggest-Update-Yet)
- Jonas Georgakakis was SYBO art director for 13 years. An interview exists, but its art-direction content was not read. — [We Animate](https://www.weanimate.dk/jonas-georgakakis/)

**Mario Kart Tour (Nintendo, 2019)**
- It reuses many assets and the aesthetic of Mario Kart 7/8, adapted for mobile. Original courses are based on real cities (New York, Tokyo, etc.), with character variants reflecting local flavor. — [Super Mario Wiki](https://www.mariowiki.com/Mario_Kart_Tour); [Nintendo AU](https://www.nintendo.com.au/games/mobile/mario-kart-tour)
- Per the wiki, an announcement on 8 July 2026 said the game would shut down worldwide on 30 Sept 2026. — [Super Mario Wiki](https://www.mariowiki.com/Mario_Kart_Tour) (not verified against a Nintendo source)
- No art-direction interview for Tour was found.

**Animal Crossing: New Horizons (Nintendo, 2020)**
- Digital Foundry analyzed the Switch version (1080p docked, 720p portable) and judged the frame-rate cut a worthy trade for the visual upgrade. — [Nintendo Life summarizing Digital Foundry](https://www.nintendolife.com/news/2020/03/video_digital_foundry_delivers_its_verdict_on_animal_crossing_new_horizons)
- Fan and press commentary: the style is "fairly simple, but solid, perhaps carried by its lighting", and the world looks like plasticine, "everything looks pliable". — [Bell Tree Forums](https://www.belltreeforums.com/threads/a-hot-take-on-the-nh-art-style.476780) (opinion, low authority)
- The "curved world" (rolling horizon) is recognized as part of the look. A third-party Unity asset recreates the "Animal Crossing style toony look" with a world-bending vertex shader. — [itch.io asset](https://keysataniel.itch.io/animal-crossing-style-curved-world-toon-shader-for-unity)
- No Nintendo developer statement on ACNH shading was found.

**Zooba (Wildlife Studios, 2019)**
- Julia Bax describes herself as a co-creator and art director of Zooba. The project began when Marco Furtado sent paintings of his vision of the characters. — search-result excerpts from Wildlife's Zooba blog posts, e.g. [Dev blog: 2 years of Zooba](https://wildlifestudios.com/games/zooba/news/dev-blog-2-years-of-zooba/) (full page not read)
- "If we had a single person dedicated to building a character from scratch, it would take 240 days." Instead, several teams work on each character, and each new character is checked against existing ones so it fits the cast. The art team says that the more characters exist, the harder it is for a new one to "stand out as NEW". — search-result excerpts, Wildlife Zooba blog ([2 years](https://wildlifestudios.com/games/zooba/news/dev-blog-2-years-of-zooba/), [game designer insight](https://wildlifestudios.com/games/zooba/news/game-designer-insight))
- Fuzzy revamp: the V1 pipeline targeted roughly 2k polys. Limbs were separate from the body, faces were flat with no facial geometry, and expressions came from animated textures. When polycount proved not to be the bottleneck, the art team attached limbs to the body and added full facial rigs for wider, more exaggerated expressions. The goal was for every character to follow the same art direction, unifying three pipelines, with an auto-rig system. — [Wildlife Studios, "Fuzzy revamp insight"](https://wildlifestudios.com/games/zooba/news/fuzzy-revamp-insight/)

### Inferences
- **Observation (unsourced), Crossy Road:** a high, three-quarter camera looks down at roughly 45-60 degrees and is yawed off-axis (the confirmed "rotated camera"), with a narrow FOV that reads almost isometric. There are no outlines. Colors are flat per voxel face. Separation comes from a fixed light direction that gives top, left and right faces three distinct values. Shadows are soft and blob-like or projected. Terrain is banded into strongly contrasting lanes (grass, road, water, rail), so the background is made of **large flat value fields** and the small hero pops against them. Trees and props are 1-3 tiles tall, clearly taller than the 1-tile hero, so the hero always reads as small.
- **Observation, Fall Guys / Stumble Guys:** smooth, heavily rounded or bevelled forms, glossy "vinyl/inflatable" material with broad soft specular and a fresnel rim, saturated candy colors on a bright sky, large chunky obstacles that dwarf the character, and heavy secondary motion (wobble, ragdoll). The premium feel comes mostly from material response and motion, not from geometric detail.
- **Observation, Animal Crossing NH:** soft, warm key light with strong ambient occlusion in creases. Ground and props carry **subtle material textures** (fabric weave, wood grain, felt-like grass) rather than flat color. There is a strong curved horizon and DOF-like falloff. Proportions are about 2 heads tall with big heads. Most of the premium read comes from lighting, AO and micro-texture over simple shapes.
- **Observation, Zooba:** top-down to high-angle MOBA camera. Animals have exaggerated proportions (huge heads or hands, tiny legs), saturated hand-painted-looking color blocks, and clear team-color indicators under characters. The arena is a darker, lower-saturation ground plane so characters pop.
- **Observation, Subway Surfers:** the world bends away toward the horizon (curved-world shader), with saturated graffiti-colored trains and a cartoony, big-headed hero with strong squash-and-stretch. The camera sits behind and above the hero, and the background is busy but lower in contrast than the hero and coins.
- **Observation, Mario Kart Tour:** inherits Nintendo's clean, saturated, lightly glossy PBR-lite look with very strong character silhouettes, adapted to portrait framing.
- **Cross-game pattern (inference):** in every one of these games, the **hero is the highest-contrast, most saturated or most "special-material" object on screen**, and the environment is built from **few, large, low-detail value masses**. Props are scaled to **dwarf the hero** (trees, obstacles, trains, buildings), which sells the hero as small and cute.

### Gaps
- No primary source gives camera FOV or angle numbers, palette counts, or shader specifics for any of the seven games.
- No Mediatonic, Nintendo, Kitka/Scopely or DeNA talk on rendering or art direction was found. The Fall Guys quotes come only from search-result excerpts of pages now gone (GGRecon 410).
- The Zooba blog pages were read only as search excerpts, except the Fuzzy revamp page, which says nothing about shape, color or silhouette.
- Subway Surfers' art-evolution history (2012 → present) has no detailed source. The Unity Q&A blog is now 404.

---

## Q2. Why Crossy Road's voxel style reads well, and how hard it is to make many consistent assets in it

### Takeaway
Crossy Road's look works because a gameplay grid, a single voxel scale, flat colors and an angled camera all reinforce each other. The developers explicitly chose "obvious hit boxes and sharp edges" and rotated the camera because voxels look better at an angle. Voxel assets are structurally easy to keep consistent, since everything is locked to one grid. The real limits are scale discipline (one voxel size everywhere) and silhouette design at low resolution.

### Cited Findings
- The rotated camera was chosen because "voxels look better at an angle". Sum: it "looked 100 times better". — [PocketGamer.biz](https://www.pocketgamer.biz/making-of-crossy-road/)
- Gameplay-driven readability: "really obvious hit boxes and sharp edges". — [PocketGamer.biz](https://www.pocketgamer.biz/making-of-crossy-road/)
- "Vector voxel" style: 90-degree-only curves, clean, readable at varying scales, suited to low-spec devices. Voxels must be "perfect at the pixel level", with no cubes bleeding into or clipping through each other, because they "are stuck in a grid throughout the creation process". Flat-shaded voxel work benefits from vibrant colors, and **hard shadows can ruin flat-shaded pieces**. — [Game Developer, voxel art styles](https://gamedeveloper.com/art/voxelart-styles-in-video-games)
- Blocky (Minecraft-like) voxels are "forgiving to build technically and artistically" but still need skill. Raw voxel meshes can hurt performance. Rigid-body voxel rigs risk Z-fighting and clipping. — [Game Developer](https://gamedeveloper.com/art/voxelart-styles-in-video-games)
- Crossy Road's art tool was Qubicle, not MagicaVoxel. — [PocketGamer.biz](https://www.pocketgamer.biz/making-of-crossy-road/)
- MagicaVoxel (by ephtracy) is widely used by voxel indie teams. — [Game Developer, "How a new wave of developers are using voxels"](https://gamedeveloper.com/design/how-a-new-wave-of-developers-are-using-voxels-to-create-jaw-dropping-worlds) (search excerpt)
- General low-poly or voxel consistency rule: pick a facet or detail density per asset class and keep it. A 300-triangle tree beside a 30,000-triangle rock clashes. Use **one small palette texture** (a grid of flat colors) and UV every model onto it, so a recolor means editing one image and everything shares one material. — [Bugnet, "Low-poly 3D: a style guide for small teams"](https://bugnet.io/blog/low-poly-3d-a-style-guide-for-small-teams)

### Inferences
- **Why it reads:** (1) **One grid unit everywhere**: hero, cars, trees and lanes share the same cube size, so nothing looks off-model. (2) **Flat colors + three-face lighting**: every block shows a light top and two darker sides, which gives free form definition with no textures. (3) **Iconic simplification**: each object is reduced to its 2-3 most identifying features (e.g., a car = body + windows + wheels in contrasting colors), and detail is placed only where it identifies the object. (4) **Limited palette per biome**, with lanes as big flat value bands. (5) **Angled camera**: shows top and two sides at once, which maximizes the three-value read.
- **Ease of mass-producing consistent assets:** a voxel model is just a 3D array of palette indices. That makes it **very well suited to an AI agent writing code**: models can be generated as arrays (or `.vox` files) with an enforced single voxel size and a single shared palette, which mechanically guarantees consistency. The hard part shifts to *design*, meaning which voxels to place so the silhouette says "teacup" or "sandwich" at about 8-16 voxels across.
- Crossy Road's own production pace (per-asset time) is undocumented, but the full game shipped in roughly 12 weeks with a small team ([Wikipedia/Thumbsticks excerpt](https://www.Wikipedia.org/wiki/Hipster_Whale)). That suggests one experienced voxel artist could produce a whole biome plus dozens of characters in that window.
- **Originality caution:** voxel style is now strongly associated with Crossy Road. A picnic game in pure Crossy-style voxels risks reading as a clone, which conflicts with the project's originality rule. A distinct twist would be needed, e.g. a different voxel scale, beveled voxels, material texture on faces, or a non-cube primitive.

### Gaps
- No source documents Crossy Road's palette size, voxel resolution per asset, or per-asset production time.
- No source confirms Crossy Road's exact shading (whether face shading is baked into colors or done with real-time lighting) or the camera FOV and projection type.

---

## Q3. Rounded toy-like style (Fall Guys, Stumble Guys, Animal Crossing, Zooba): what makes it "premium" rather than "programmer art"?

### Takeaway
Rounded styles look premium when simple shapes are given **deliberate caricatured proportions** (Fall Guys' stubby feet, big arms and bean body; Zooba's rigged faces for exaggerated expression), a **unified art direction across all assets**, and rendering that carries the form: soft lighting, AO in contact areas, rim or fresnel separation, and subtle material texture. Bevels are a technical prerequisite for rim and edge-highlight shaders to have anything to catch. Raw primitives fail because they lack proportion design, contact shadows, material response and motion.

### Cited Findings
- Fall Guys' bodies came from asking what the "funniest" version is: stubby feet, big arms, round bodies. The look was inspired by vinyl toys and simple shapes, and the floppy, jelly-like feel was core to its appeal. — search-result excerpts, [GGRecon (410)](https://www.ggrecon.com/articles/fall-guys-developers-reveal-what-makes-their-jelly-beans-so-lovable), [ESPN](https://africa.espn.com/esports/story/_/id/29734365/meet-minds-fall-guys-costumes)
- Zooba's upgrade from "V1" (separate floating limbs, flat textured faces, ~2k polys) to attached limbs plus facial rigs was framed as raising the "aesthetic bar" and making characters more polished, with "more exaggerated animation that better shows personality". — [Wildlife, Fuzzy revamp](https://wildlifestudios.com/games/zooba/news/fuzzy-revamp-insight/)
- Subway Surfers built dedicated rigging tools for squash-and-stretch to achieve "a cartoony style and energy". — [Unity case study](https://unity.com/resources/subway-surfers)
- ACNH's appeal is often attributed to lighting over simple forms, with a "plasticine", pliable feel. — [Bell Tree Forums](https://www.belltreeforums.com/threads/a-hot-take-on-the-nh-art-style.476780) (opinion)
- Cheap, high-impact upgrades for stylized 3D: gradient skies, baked or blob ambient occlusion to ground objects, rim light to separate actors from backgrounds, a strong directional key light, colored ambient light and shadows, fog for depth, and a deliberate color grade. Example rule: "three values per material, warm light, cool shadows". — [Bugnet low-poly guide](https://bugnet.io/blog/low-poly-3d-a-style-guide-for-small-teams)
- Edge-band and rim shaders need **beveled geometry or smooth normals**. Hard, split-normal edges "have nothing to paint". One bevel segment is enough. — search excerpt from a [Fab/Unreal marketplace edge-band shader listing](https://www.fab.com/listings/150bf056-1900-4ca0-8e75-e615ab354023?lang=fr)
- Rim light technique: a fresnel term masked by N·L so it does not appear in shadow. Alternatively, compute the rim angle from the sun direction projected on screen. — [Unreal forum](https://forums.unrealengine.com/t/trying-to-make-toon-shader-material-on-ue4/262/3); [80.lv Spider-Verse UE5 breakdown](https://80.lv/articles/bringing-the-spider-verse-into-unreal-engine-5) (search excerpts)
- Unity's own URP toon reference (Open Project 1, "Chop Chop"): a ShaderGraph toon model, multiplied by flat object colors, with **2 hard tones for dynamic characters** (light and shadow, Light Probes adjust brightness without adding bands) and **3 softer, lower-contrast bands for static scenery**, which uses paler baked-lightmap shadows. Characters cast near-black shadows onto the scenery. Outlines were tried on characters and later removed. — [Unity open-project-1 wiki, Shading Model](https://github.com/UnityTechnologies/open-project-1/wiki/Shading-Model)
- Stylization allows deliberate inconsistency: characters may be more detailed or higher contrast than environments, so backgrounds don't clutter and characters read in fast action. — [80.lv, Shiyan](https://80.lv/articles/stylization-in-video-games-a-deep-dive-analysis/)

### Inferences
- **Premium checklist for rounded assets (inference from the above):**
  1. *Proportion design first:* caricature with big head or body and tiny feet, and decide the funniest version before modeling. A sphere or capsule at natural proportions reads as a placeholder.
  2. *Bevels on every hard edge*, so rim, specular and AO have a gradient to work with. Unbevelled Blender cubes and cylinders are a primary "programmer art" tell.
  3. *Contact shadows and AO:* a blob shadow under every object, plus AO in creases. Objects without contact shadows "float".
  4. *Material response:* soft broad specular or fresnel on characters (vinyl, marshmallow), and matte, slightly textured surfaces for environment (fabric, wood, grass). ACNH's micro-texture is the opposite of flat untextured color.
  5. *Separation logic:* hero is high-saturation with rim light, the world is lower contrast (the Chop Chop 2-tone vs 3-soft-band split is a ready-made URP precedent).
  6. *Secondary motion:* squash-and-stretch, wobble and jiggle (Fall Guys' jelly feel, Subway's rig tools). For a marshmallow hero this is the single cheapest premium signal.
- **For a marshmallow hero:** the material should read as soft and powdery, not glossy plastic. That suggests a high-roughness surface, a fake subsurface or wrap-lighting term (light bleeding into the shadow side), a slightly warm shadow color, and a faint powdered noise texture. Squash on landing is mandatory.

### Gaps
- No primary source describes Fall Guys', Stumble Guys' or ACNH's actual shaders (subsurface, fresnel strength, ramp), so the material claims above are observation-based.
- No source quantifies bevel width or ratio for toy-like styles.

---

## Q4. Voxel/blocky vs rounded for a non-artist solo dev using AI-agent-driven procedural modeling (Blender Python): which reaches high quality more reliably, and how to handle object readability in each

### Takeaway
No source directly compares these for AI-agent pipelines, so this section is largely inference grounded in the cited craft principles. Voxel or "beveled-block" styles are **more reliable for code-generated assets**: the grid enforces consistency, a shared palette enforces color unity, and silhouettes are easy to describe numerically. Rounded toy styles have a higher ceiling but depend on sculpted proportion, material and lighting judgment, where code-driven primitive assembly tends to produce exactly the "rounded Blender primitives" look the owner dislikes. A hybrid, **chunky beveled blocks** on one grid with soft toon lighting, AO and rim, is likely the most reliable route to a premium, original look.

### Cited Findings
- Blocky voxels are "forgiving to build technically and artistically". Vector voxel style reads cleanly at varying scales. — [Game Developer](https://gamedeveloper.com/art/voxelart-styles-in-video-games)
- Consistency beats detail: "a modest style executed consistently reads as deliberate; a patchwork of great assets reads as cheap". Mixed-density assets clash. — [Bugnet low-poly guide](https://bugnet.io/blog/low-poly-3d-a-style-guide-for-small-teams); [Bugnet, readable game art](https://bugnet.io/blog/readable-game-art-why-clarity-beats-detail) (search excerpt)
- With interior detail stripped away, the silhouette carries the read. Test every object as a filled shape, because objects with the same silhouette get confused. — [Bugnet readable art](https://bugnet.io/blog/readable-game-art-why-clarity-beats-detail) (search excerpt)
- "Timid geometry reads as unfinished rather than stylized." Exaggerate trunks, rocks and proportions. — [Bugnet low-poly guide](https://bugnet.io/blog/low-poly-3d-a-style-guide-for-small-teams)
- Zooba (a large professional team) estimates 240 person-days for one character from scratch. Rich rounded character art is expensive even for professionals. — Wildlife Zooba blog, search excerpt ([2 years of Zooba](https://wildlifestudios.com/games/zooba/news/dev-blog-2-years-of-zooba/))
- Stylization means changing shapes while keeping objects recognizable. Hyper-casual games use highly simplified clean geometry. — [80.lv, Shiyan](https://80.lv/articles/stylization-in-video-games-a-deep-dive-analysis/)

### Inferences
- **Voxel/blocky via code:** strengths are guaranteed grid consistency, trivial palette enforcement, deterministic and reviewable output (an array), easy LOD and collisions, and a natural fit with a hop-on-tiles gameplay grid. Weaknesses are a strong Crossy Road association (an originality risk), difficulty with organic forms (ostrich neck, marshmallow puffiness) at low resolution, and a tendency to look generic unless the palette and lighting are authored.
- **Rounded via code:** strengths are high appeal and a better fit for a soft marshmallow. Weaknesses: Blender primitives (UV sphere, cylinder, torus) assembled by script look like primitives unless proportions are caricatured, edges are beveled, forms are merged (booleans or remesh plus smoothing), and materials are authored. The owner's specific complaints ("stacked plates", rounded primitives) are this failure mode.
- **Recommended hybrid for this project (inference):** "**soft-block**" modeling. Build on a coarse grid (e.g., 1 unit = 1/8 of the hero's height), use boxes and extruded profiles with **one consistent bevel radius** (a Blender Bevel modifier with a fixed width and 2-3 segments, plus weighted normals), one shared palette texture, and toon or soft lighting with AO and rim in URP. This keeps voxel-like consistency and code-friendliness, avoids a pure Crossy Road clone, and reads as a toy. Reserve true smooth or round geometry for the hero (marshmallow) and the ostrich, so they stand out from the blocky world (applying the 80.lv "characters can differ from environments" principle).
- **Readability in voxel/blocky:** define each object by its **2-3 identifying features in contrasting colors**. A sandwich = bread-colored slabs + green lettuce edge sticking out + red tomato edge. A cup = an open top that shows a dark interior + a handle. A pie = a lattice on top + a crimped rim. Avoid stacks of identical discs ("stacked plates") by making the top surface carry the identity.
- **Readability in rounded:** the same rule plus *silhouette-first modeling*. Check a black-fill render from the gameplay camera. If two props share a silhouette (plate vs cake vs cushion), change the outline (add a handle, a candle, a cherry, a bite mark, a tassel).
- **Scale ladder (fixes "trees the same size as the hero"):** in all the reference games, environment props dwarf the hero. For a small marshmallow at a picnic, picnic items are the platforms (cups, sandwiches, lunchbox, roughly 1-3x hero height). Grass tufts and flowers should be about 0.5-2x the hero. Trees should be **8-20x the hero** and mostly shown as trunks, canopy shadows or background shapes. The ostrich should be roughly 4-6x the hero, so the chase reads as menacing.
- **Agent workflow implications:** have the agent render a **thumbnail plus a silhouette (black-fill) plus a grayscale** pass of every asset from the in-game camera angle, and compare side by side with neighboring assets before accepting. This operationalizes the cited thumbnail, silhouette and value tests.

### Gaps
- No published comparison exists of AI-agent or procedural (Blender Python) asset quality across voxel and rounded styles. The recommendations above are reasoned, not evidenced.
- No data on the time it takes a solo non-artist to reach shippable quality in either style.

---

## Q5. Common reasons stylized indie 3D looks "cheap" or "AI-like", and the fixes

### Takeaway
The sourced consensus (mostly indie art guides, not studio postmortems) is that cheapness comes from **value failures, weak silhouettes, timid proportions, mixed styles or densities, and flat neutral lighting**, not from lack of detail. Fixes are a grayscale value check, silhouette tests, bolder exaggeration, a single shared palette, one detail density, and deliberate lighting (directional key, colored shadows, AO, rim, fog, grade). Check everything at thumbnail size.

### Cited Findings
- "Most readability failures are value failures": a detailed background in the same mid-tones swallows the actors. Audit grayscale screenshots and keep gameplay elements bright against muted backgrounds. — [Bugnet readable art](https://bugnet.io/blog/readable-game-art-why-clarity-beats-detail) (search excerpt)
- Common mistakes and fixes: smooth shading on low geometry → commit to the style. Photo textures or mixed styles → a shared palette. Inconsistent density → targets per asset class. Timid realistic shapes → exaggerate. Flat neutral lighting → directional key, colored shadows, fog. Detail lost at small sizes → simplify, raise contrast, one focal point. — [Bugnet low-poly guide](https://bugnet.io/blog/low-poly-3d-a-style-guide-for-small-teams)
- Test art at thumbnail size, because players first see it small. — [Bugnet low-poly guide](https://bugnet.io/blog/low-poly-3d-a-style-guide-for-small-teams)
- Write explicit rules by studying admired styles (palette size, line weight, value range, detail placement). — [Bugnet low-poly guide](https://bugnet.io/blog/low-poly-3d-a-style-guide-for-small-teams)
- A game can feel unfinished even when each piece looks good, if the parts don't match. — search excerpt, [Unity, "Finding a visual style for your game"](https://unity.com/blog/game-art-styles-guide) / Bugnet (attribution unclear)
- Hard shadows can ruin flat-shaded stylized pieces. — [Game Developer, voxel styles](https://gamedeveloper.com/art/voxelart-styles-in-video-games)
- Stylized textures should be clearly non-photographic and deliberate. — [80.lv, Shiyan](https://80.lv/articles/stylization-in-video-games-a-deep-dive-analysis/)

### Inferences
- **Mapping to the owner's complaints:**
  - *"Rounded Blender primitives"* → no caricatured proportions, default sphere or cylinder topology, no bevel or material design. Fix: proportion sheet first, soft-block modeling, a consistent bevel, merged forms, authored materials.
  - *"Flat green meadow"* → one mid-value hue over the whole background, competing with the hero. Fix: break the ground into large value fields (blanket, path, darker grass, flower patches), use a lower-saturation and lower-contrast ground than the hero, add a gradient sky, fog or aerial perspective, cloud shadows, and AO under props. Introduce **micro-texture** (grass noise, fabric weave) at low contrast.
  - *"Trees the same size as the hero"* → a broken scale ladder. Fix: an explicit size chart (see Q4).
  - *"Objects that don't read (stacked plates)"* → identity features are missing from the silhouette and top surface. Fix: 2-3 iconic features per object, a silhouette test from the gameplay camera, contrasting accent colors on the identifying parts.
- **"AI-like" tells to avoid (inference):** default URP lighting (neutral white sun, gray ambient) with no grade; generic gradients; uniform detail spread evenly everywhere instead of concentrated at focal points; every object having the same roundness and bevel regardless of material; perfect symmetry and perfectly regular placement (fix with authored jitter in rotation, scale and placement, plus clustering); default fonts and rounded UI; and asset sets where each piece was generated independently with no shared palette.
- **Suggested concrete art rules (synthesized, for the developer to adopt or reject):**
  1. One world grid and one bevel radius; the hero and the ostrich are the only "soft" organic forms.
  2. One palette texture of about 24-32 swatches. Each material uses at most 3 values. Warm key light, cool shadows.
  3. Hero = the highest saturation and value contrast plus rim light; ground = lower contrast; background = fogged and desaturated.
  4. Every prop has 2-3 identity features and passes black-silhouette and grayscale thumbnail tests from the game camera.
  5. Scale ladder fixed in a table (hero 1, platforms 1-3, flora 0.5-2, ostrich 4-6, trees 8-20).
  6. Contact shadow or AO under everything; no floating objects.
  7. Secondary motion on the hero (squash on charge, stretch on jump, wobble on land).
  8. Camera: a high three-quarter angle yawed off-axis with a relatively narrow FOV, which shows top plus two sides of blocks (supported by Crossy Road's rotated-camera finding). Validate in a prototype.

### Gaps
- Sources for Q5 are mostly indie blogs and tutorials (Bugnet, 80.lv), not studio postmortems, so treat them as practical heuristics.
- No source specifically defines an "AI-generated look" in 3D games. Those points are the researcher's inference.
