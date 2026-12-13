# Toolchains for an AI coding agent plus a non-artist owner to make original stylized 3D game art (Unity URP, picnic / marshmallow / ostrich charge-and-jump game)

Research date: 2026-12-13. All pricing and licensing facts are "as fetched on 2026-12-13" unless another date is given. Several official pages (Tripo pricing and docs) returned HTTP 403 to automated fetching, so some facts rely on secondary sources and are flagged.

## 1. AI image-to-3D / text-to-3D tools (2026): quality, topology, consistency, API, price, license

### Takeaway
Meshy (paid) and Rodin (Creator+) have the clearest "you own the output" commercial terms; Meshy's free tier outputs are CC BY 4.0 (attribution required). TRELLIS.2 is MIT-licensed and the cleanest open option, but it needs a 24 GB+ NVIDIA GPU on Linux. Hunyuan3D 2.1 is open-weights, but its license excludes the EU, UK and South Korea, including *display of outputs* there, which is a real problem for a globally viewable portfolio game. None of the tools reliably produce "one-click game-ready" stylized low-poly meshes. Expect dense triangle meshes that need remeshing or cleanup.

### Cited Findings
**Meshy**
- Plans (JPY, page showed Christmas-sale prices on 2026-12-13): Free ¥0 / 100 credits / up to 10 assets per month; Pro ¥1,850/mo billed yearly (1,000 credits); Premium ¥3,084/mo; Ultra ¥12,336/mo; Studio ¥8,600/mo. The page itself lists inconsistent figures (e.g., Pro also shown as ¥3,084), so verify before buying. — [Meshy pricing](https://www.meshy.ai/pricing)
- Free-plan outputs are licensed CC BY 4.0 ("If you are on a free plan, we grant you a CC BY 4.0 license instead"), so commercial use is allowed with attribution. Paid plans: "Private & Customer owned"; "If you are on a premium plan, you own all assets you create with Meshy." — [Meshy pricing](https://www.meshy.ai/pricing)
- API access: not on Free; included from Pro upward ("API & MCP access"), 20 req/s; docs at docs.meshy.ai. — [Meshy pricing](https://www.meshy.ai/pricing)
- Meshy 6 is described as offering quad meshes, A/T-pose control for rigging, texture guidance, and built-in remesh. A cited "blind test" in which senior artists preferred Meshy 6 over Tripo 3.1 by 63.8% could not be verified. — [vi3w.in comparison](https://vi3w.in/guides/meshy-vs-tripo-vs-hunyuan) (secondary, vendor-neutral-ish blog)

**Tripo (Tripo3D)**
- The official pricing page and product docs returned 403. Secondary sources (mid-2026) list a Free tier of about 300 credits/month and Pro at about $19.90–$20/month. One aggregator lists a $15.90 tier, which is inconsistent. — [Costbench](https://www.costbench.com/software/ai-3d-generation/tripo-ai/), [Toolradar](https://toolradar.com/tools/tripo-ai/pricing)
- Free-plan commercial use is **contradictory across Tripo's own pages**. The product docs (per search snippet) say Free allows commercial use with attribution, with output IP belonging to Tripo. Tripo's FAQ says Free-plan models do not support commercial use. A Tripo blog post describes free outputs as public under CC BY 4.0. Tripo's own blog admits the Free-plan wording is "not fully aligned between the pricing page and the Terms" and recommends a paid plan for commercial work. — [Tripo docs: pricing-credits](https://www.tripo3d.ai/product-doc/getting-started/pricing-credits) (403 when fetched; snippet only), [Tripo blog: commercial-use license](https://www.tripo3d.ai/blog/ai-3d-commercial-use-license), [Tripo blog: free plan limits](https://www.tripo3d.ai/blog/illustration-to-stl-free-plan-limits)
- Topology: Tripo P1/P2 are reported to return low-poly meshes by default (~4.5–5.3K faces). Tripo 3.1, Tripo 3.1 Ultra, Meshy 6 and Hunyuan 3.1 reportedly return dense 0.3–2M-face meshes that need remeshing. Tripo's light-mesh option reportedly gives native quads up to 25,000 faces. — [vi3w.in comparison](https://vi3w.in/guides/meshy-vs-tripo-vs-hunyuan) (secondary)

**Rodin / Hyper3D (Deemos)**
- Plans: Free $0 (free previews for some models, 10 private assets, pay-by-result); Creator $30/mo or $24/mo yearly (~60 models, multi-image-to-3D, **Smart Low-Poly**, HD textures, unlimited export); Business $120/mo or $96/mo yearly (~416 models, **full API access**, High-Poly Quads); Enterprise custom. Direct credits cost $1.5 each. The page also showed "Prices can't be shown right now", so verify. — [Hyper3D pricing](https://hyper3d.ai/pricing)
- API: Business tier and above only. Free-plan output ownership is not stated on the pricing page. — [Hyper3D pricing](https://hyper3d.ai/pricing)

**Hunyuan3D (Tencent, open weights)**
- Hunyuan3D 2.1 license: "DOES NOT APPLY IN THE EUROPEAN UNION, UNITED KINGDOM AND SOUTH KOREA". The grant covers the "Territory" only (worldwide minus those regions). You may not "use, distribute, or display outputs outside the Territory" (Sec. 5(c)). Products with more than 1M MAU must request a license from Tencent. Tencent "claims no rights in Outputs". Outputs may not be used to improve other AI models. The Acceptable Use Policy requires clear labeling of machine-generated content in public contexts. — [Hunyuan3D-2.1 LICENSE (GitHub)](https://github.com/Tencent-Hunyuan/Hunyuan3D-2.1/blob/main/LICENSE)
- Hunyuan3D 2.1 (June 2025) released weights, training/inference code and data pipelines. — [CGWORLD news](https://cgworld.jp/flashnews/01-202506-Hunyuan3D21.html), [arXiv 2506.15442](https://arxiv.org/html/2506.15442v1)
- Hunyuan 3.1 exists as a hosted model (e.g., on Replicate), but I found no confirmation that its weights are open or what its license is. — [Replicate: hunyuan-3d-3.1](https://replicate.com/tencent/hunyuan-3d-3.1)
- Tencent also published "Hunyuan3D Studio", an end-to-end pipeline aimed at game-ready assets (paper, Sept 2025). — [arXiv 2509.12815](https://arxiv.org/pdf/2509.12815)

**TRELLIS / TRELLIS.2 (Microsoft)**
- TRELLIS.2 is a 4B-parameter image-to-3D model with an "O-Voxel" sparse representation. It exports GLB with PBR textures (base color, roughness, metallic, opacity). "This model and code are released under the MIT License" (dependencies such as nvdiffrast have their own licenses). It requires an NVIDIA GPU with at least 24 GB VRAM and is tested on Linux only; speeds are about 3 s at 512³ and 17 s at 1024³ on an H100 (self-reported). — [microsoft/TRELLIS.2 GitHub](https://github.com/microsoft/TRELLIS.2)
- Transparency is exported OPAQUE by default and must be reconnected manually. — [microsoft/TRELLIS.2 GitHub](https://github.com/microsoft/TRELLIS.2)

**Cross-tool quality notes**
- One reviewer: all major tools output dense triangle meshes that need retopology for animation, and "none is 'one click to game-ready'". — [vi3w.in comparison](https://vi3w.in/guides/meshy-vs-tripo-vs-hunyuan)
- Tripo is the most common pick for lightweight low-poly props. Meshy is the most common pick for animation-ready characters. Hunyuan is chosen for multi-view input (up to 8 views) and open weights. — [vi3w.in comparison](https://vi3w.in/guides/meshy-vs-tripo-vs-hunyuan); see also [3daistudio comparison](https://www.3daistudio.com/blog/hitem3d-vs-meshy-vs-tripo-comparison), [inker.si 2026 roundup](https://inker.si/blog/best-ai-3d-model-generators-2026) (these are vendor-adjacent blogs; no independent 2026 benchmark found)

**Platform disclosure (relevant if the game is ever published on Steam)**
- Valve's January 2026 rewrite of the AI disclosure form: pre-generated AI content that players see or hear (textures, models, voice and so on) must still be disclosed on the store page. Dev-efficiency tools (e.g., code assistants) are exempt. — [PC Gamer](https://www.pcgamer.com/software/ai/steam-updates-ai-disclosure-form-to-specify-that-its-focused-on-ai-generated-content-that-is-consumed-by-players-not-efficiency-tools-used-behind-the-scenes/), [VGC](https://www.videogameschronicle.com/news/valve-has-significantly-rewritten-steams-rules-for-how-developers-much-disclose-ai-use)

### Inferences
- **Hunyuan3D is a poor fit for this project** even though the owner is in Japan (inside the Territory). A portfolio WebGL/Windows build will be viewed by people in the EU/UK, and the license forbids displaying outputs there. Choose TRELLIS.2 (MIT) for open weights, or a paid hosted tool.
- **Free tiers are risky for a portfolio.** Meshy Free is CC BY 4.0, which is usable with attribution. Tripo Free is ambiguous by Tripo's own admission. If AI 3D is used at all, a single month of Meshy Pro or Rodin Creator for the "hero" assets gives clean ownership terms.
- TRELLIS.2's 24 GB VRAM and Linux requirement likely rule out local use on a typical Windows gaming PC. Hosted inference (e.g., Hugging Face Spaces or Replicate) would be the practical route. That is an assumption: the PC's GPU was not checked.
- Raw AI meshes are dense and noisy. For this game's clean, chunky, flat-shaded look, AI 3D output would need remeshing, decimation and repainting in Blender, so the agent's Blender skills remain the bottleneck either way.
- **Originality risk:** AI 3D from a text prompt tends toward a generic "AI asset" look. That clashes with CLAUDE.md rule 1 ("not AI-looking") and weakens the portfolio story. AI 3D is best used as a blockout or reference, not as final art.

### Gaps
- Stable Fast 3D (Stability AI), CSM (Common Sense Machines), and Luma Genie: not researched within the tool-call budget. From prior knowledge (not re-verified on 2026-12-13): Stable Fast 3D is under the Stability AI Community License (free below a revenue threshold), CSM is a hosted service with API, and Luma Genie's status as of 2026 is unclear. Verify on official pages before citing.
- Tripo's official terms could not be fetched (403), so free-tier ownership remains unresolved.
- No independent, neutral 2026 benchmark of stylized low-poly quality across tools was found.
- Newer leaders reported in secondary sources (Hitem3D, Meshy 7.x, Tripo H3.1) were not verified on official pages.

## 2. AI image generation for concept art and reference sheets; image → 3D; style consistency

### Takeaway
The proven consistency method is to lock a small set of reference images (a style sheet and a character turnaround) and feed them to every generation, alongside a fixed prompt template. Nano Banana Pro (Gemini) has explicit style-reference slots, which makes it well suited to house-style consistency.

### Cited Findings
- Reference-image consistency works across the Nano Banana family, including Pro. A common workflow is to create a character sheet first, then instruct the model to "use the provided character sheet as the exact character reference" without changing colors, proportions or style. — [Runware: Nano Banana 2 character consistency](https://runware.ai/docs/models/google-nano-banana-2/guides/character-consistency)
- Nano Banana Pro reportedly has dedicated style-reference inputs (a cited breakdown is 5 characters, 6 objects and 3 style references; another source says up to 14 references total). Nano Banana 2 reportedly lacks a dedicated style slot. The sources conflict, so check Google's docs. — [Runware guide](https://runware.ai/docs/models/google-nano-banana-2/guides/character-consistency), [selfielabstudio tutorial](https://selfielabstudio.com/blog/nano-banana-pro-ultimate-character-sheets-tutorial-20260221)
- Practical tip: don't change style, action and composition in the same generation run. Change one variable at a time. — [geeky-gadgets: character consistency workflow](https://www.geeky-gadgets.com/character-consistency-workflow-reference-sheets/)
- Consistent imagery with Gemini via reference-image conditioning. — [Towards Data Science: Generating consistent imagery with Gemini](https://towardsdatascience.com/generating-consistent-imagery-with-gemini/)

### Inferences
- For this project, concept images are most valuable as **owner-facing choice material** (A/B variants of marshmallow and ostrich proportions, palette, and lighting mood), not as direct 3D inputs. The agent then rebuilds the chosen design in Blender, which keeps the final art original and explainable in interviews.
- A fixed prompt template, stored in `docs/ART_DIRECTION.md`, plus 2–3 locked style-reference images, approximates a "style guide" for the image model.

### Gaps
- GPT image, Midjourney, Flux and Imagen: not individually researched (budget). Their commercial terms and style-reference features were not verified on 2026-12-13.
- No source found that measures how well image → 3D (Meshy, Tripo, TRELLIS) preserves a stylized 2D design's proportions.

## 3. Voxel pipeline (MagicaVoxel / scripted .vox → Unity)

### Takeaway
Scripted voxel generation is very agent-friendly. Python libraries can write .vox files, and several Unity importers exist. Voxels give guaranteed consistency (grid, palette), but the art quality depends on the shape design, and a pure voxel look may read as "generic voxel" unless it is styled.

### Cited Findings
- Python writers: MidVoxIO (`midvoxio`, `write_list_to_vox()`, still partly under development); VoxBox (`voxbox.magicavoxel.write(volume, filename, palette)` from NumPy arrays); py-vox-io (read/write, minimal docs). — [MidVoxIO GitHub](https://github.com/midstreeeam/MidVoxIO), [VoxBox GitHub](https://github.com/DavidWilliams81/voxbox), [py-vox-io GitHub](https://github.com/gromgull/py-vox-io)
- Unity importers: Vox2Mesh (Unity 2021.3+, baked AO), UnityVOXFileImport (creates prefabs and OBJ meshes), MagicaVoxelUnity, UnityVoxSupport, and VoxReader (a C# reader). — [Vox2Mesh](https://github.com/mengtest/Vox2Mesh), [unityvoxfileimport](https://github.com/ray-cast/unityvoxfileimport), [MagicaVoxelUnity](https://github.com/barraudf/MagicaVoxelUnity), [VoxReader](https://www.Github.com/sandrofigo/VoxReader)
- A Blender MagicaVoxel add-on exists on the official Blender extensions site, so a Blender-centric route (vox → Blender → FBX/GLB → Unity) is possible. — [Blender extensions: blender-magicavoxel](https://extensions.blender.org/add-ons/blender-magicavoxel/)

### Inferences
- An agent can generate decent voxel props programmatically (a picnic basket, cups, sandwiches) because they are compositions of boxes on a grid. Organic hero characters (a marshmallow squash shape, an ostrich's neck and legs) are much harder to make appealing voxel-by-voxel without a human eye.
- Since the project already builds in Blender via Python, the simplest path is to skip .vox entirely and build "voxel-like" chunky geometry directly in Blender (bevelled cubes), keeping one toolchain.
- The game already moved toward Blender-built props (commit f19dc22), so the voxel route is mainly a fallback or stylistic option.

### Gaps
- MagicaVoxel's and Goxel's current licenses and versions were not verified this session.
- No source evaluated the visual quality of programmatically generated .vox art.

## 4. Blender Python procedural modeling for stylized props: can the agent reach good quality, and what is the bottleneck?

### Takeaway
Research shows naive LLM-written Blender scripts produce low-quality or broken output. Quality improves with a plan → code → render → critique loop, but plateaus after about three iterations. The bottleneck is aesthetic judgment and visual feedback, not API knowledge. A human (the owner) reviewing renders is the missing critic.

### Cited Findings
- "A straightforward use of an LLM to write Blender scripts leads to code that produces low-quality outputs or fails to execute." LL3M addresses this with a multi-agent plan/retrieve-docs/write/debug loop plus render review. — [LL3M, arXiv 2508.08228](https://arxiv.org/html/2508.08228v1)
- A Planner–Actor–Critic framework using Blender-MCP found that the actor does not always follow critic feedback, and that after multiple iterations (often three) quality "degrades or converges". — [arXiv 2601.05016](https://arxiv.org/html/2601.05016v1)
- 3DCodeBench (2026): evaluating VLMs as procedural modelers "remains an open challenge". Aesthetic quality is not captured by automated metrics, so the benchmark uses human pairwise preference. — [3DCodeBench, arXiv 2606.01057](https://arxiv.org/html/2606.01057v1)
- Scripting basic primitives is easy, but primitives "lack the abstraction and interpolation necessary to produce high-fidelity assets". — [Stanford CS231N paper](https://cs231n.stanford.edu/papers/text_file_840589358-CS231N_Final_Paper.pdf)

### Inferences
- Concrete practices that move procedural props away from "programmer art" (from domain knowledge, not sourced in this session): consistent bevel widths relative to object size; exaggerated proportions (big heads and silhouettes); a strict limited palette applied via vertex colors or a small gradient atlas texture; baked AO or vertex-color AO for contact shading; avoiding perfect symmetry and uniform spacing; and one consistent detail density across all assets. These should be written into `docs/ART_DIRECTION.md` as numeric rules (e.g., bevel = 6% of the smallest dimension) so the agent can apply them mechanically and consistently.
- The fastest quality lever is a **render-review loop**: the agent renders turnarounds or in-game screenshots, and the owner picks among variants. Per the research above, agent-only self-critique plateaus.

### Gaps
- No source directly measured Claude/BlenderMCP quality on stylized low-poly props.
- Geometry Nodes vs bmesh scripting trade-offs for agents: no sourced comparison found.

## 5. Asset packs: licenses, and how recruiters view asset-pack-based portfolio games

### Takeaway
Kenney and Quaternius are CC0 (commercial use, no attribution needed). Synty is paid, allows commercial games, and **forbids feeding assets into generative-AI 3D tools**. For a programmer's portfolio, disclosed third-party art is generally acceptable, but hiring advice consistently says "asset flips" don't impress. Since originality is a stated goal, the hero and the chaser should be original, while generic filler could come from packs if disclosed.

### Cited Findings
- Kenney: "all game assets on the asset pages are public domain licensed (CC0)"; "You're free to use them, even in commercial projects"; "Attribution is not required" (crediting is welcomed; do not use the Kenney logo). — [Kenney support](https://kenney.nl/support)
- Quaternius: the official itch.io bundle describes 250+ models under Creative Commons Zero, "allowed even for commercial uses". One guide notes the raw assets can't be resold as assets (unverified against the license text). — [Quaternius LowPoly Bundle (itch.io)](https://quaternius.itch.io/quaternius-lowpoly-bundle), [playgama guide](https://playgama.com/blog/business-faqs/where-to-find-free-cc0-and-commercial-use-assets-for-browser/)
- Synty EULA ("As at 9 July 2026"): royalty-free worldwide use in Products you control. Forbidden: redistribution as stock, sharing source files outside your team, inclusion in generative-AI datasets, "generating 3D models with Generative AI Programs", uploading to third-party 3D-generation services, NFTs, and the metaverse. Portfolio display is not explicitly addressed (promotional use of your Products is allowed). — [Synty EULA](https://syntystore.com/pages/end-user-licence-agreement)
- A Filament Games hiring manager: artwork and sound "are critical for polish but completely unfair to judge against the programmer". Presentation and communication still matter. — [Filament Games blog](https://filamentgames.com/blog/how-get-hired-game-studio-game-engineer-edition)
- Portfolio advice for programmers: focus on systems; basic asset flips do little to impress. — [Outlook Respawn: game dev portfolio](https://respawn.outlookindia.com/gaming/gaming-news/how-to-build-a-game-dev-portfolio-that-gets-you-hired)
- Forum opinion: using others' 3D assets to demo programming skills is "perfectly fine" unless you are a graphics programmer. — anonymous Unreal forum comment, via search summary (low weight)
- Guidance on external assets in developer resumes and portfolios (disclose and credit). — [Wayline: developer resume portfolio external game assets](https://www.wayline.io/blog/developer-resume-portfolio-external-game-assets)

### Inferences
- The owner is applying as a Unity developer, so recruiters will mostly judge code, feel and polish. Still, a fully original, cohesive look is a differentiator, and a "custom art pipeline built with an AI agent" (Blender Python generators, a style-rule system) is itself an explainable technical achievement for interviews (CLAUDE.md rule 3).
- Recommended split: original hero (marshmallow), original chaser (ostrich), and original signature props (picnic items as platforms). CC0 packs at most for background filler, credited in the README even though CC0 doesn't require it.
- Synty is incompatible with any AI-assisted modification workflow under its 2026 EULA, so avoid it if AI 3D tools are in the pipeline.

### Gaps
- KayKit license (believed CC0 from prior knowledge) and Unity Asset Store EULA terms: not verified this session.
- No survey data on recruiter attitudes specifically toward AI-generated art in portfolios was found.

## 6. How a non-artist owner can steer the art direction with an AI agent

### Takeaway
The highest-signal, lowest-effort steering methods for a non-artist are choosing between rendered variants (A/B/C) and annotating screenshots ("this is too X"). Mood boards set the starting direction, and a written style guide with numeric rules makes choices persistent and reproducible by the agent.

### Cited Findings
- Human pairwise preference is the evaluation method of choice for 3D aesthetic quality, because automated metrics miss it. This supports A/B choice as the owner's main steering tool. — [3DCodeBench, arXiv 2606.01057](https://arxiv.org/html/2606.01057v1)
- Agent self-critique loops plateau after about three iterations, so an external critic (a human) is needed for further gains. — [arXiv 2601.05016](https://arxiv.org/html/2601.05016v1)
- Locking reference sheets and changing one variable at a time is the consistency practice in AI image workflows. — [Runware guide](https://runware.ai/docs/models/google-nano-banana-2/guides/character-consistency), [geeky-gadgets](https://www.geeky-gadgets.com/character-consistency-workflow-reference-sheets/)

### Inferences
- A practical loop for this project:
  1. The owner collects 10–20 screenshots of loved games and real picnic photos as a mood board. The agent writes down *why* each works (palette, value contrast, silhouette), not what to copy (CLAUDE.md rule 2).
  2. The agent produces 3–4 variants per decision (e.g., marshmallow proportions, palette), rendered in-engine from the same camera, and the owner picks one.
  3. The owner marks up screenshots (circle plus a one-line note) for fixes.
  4. Each decision becomes a numeric rule in `docs/ART_DIRECTION.md` and a log entry in `docs/DECISIONS.md`.
- Sketches by the owner, even crude ones, are useful for silhouette intent. Paint-overs require skills the owner may not have, so annotated screenshots are the more realistic option.
- The project already uses a "design comparison page" (`docs/design/`), which fits the A/B approach.

### Gaps
- No sourced study comparing the effectiveness of mood boards, paint-overs and A/B selection in human–AI art collaboration was found.

## 7. Hybrid recommendation (synthesis)

### Takeaway
Best fit for quality, originality, licensing safety and automation: **(optional) AI concept images for owner choice → agent models the chosen design procedurally in Blender Python under numeric style rules → in-engine screenshots → owner A/B selection and markup → rules updated.** Use AI 3D (Meshy paid or Rodin Creator; TRELLIS.2 if hosted) only for blockout or reference of hard organic shapes like the ostrich, never as unreviewed final art. Avoid Hunyuan3D for this globally viewable portfolio.

### Cited Findings
- License constraints that drive this recommendation: Hunyuan3D's EU/UK/KR output-display ban ([LICENSE](https://github.com/Tencent-Hunyuan/Hunyuan3D-2.1/blob/main/LICENSE)); Meshy Free's CC BY 4.0 versus paid ownership ([Meshy pricing](https://www.meshy.ai/pricing)); TRELLIS.2 MIT ([GitHub](https://github.com/microsoft/TRELLIS.2)); Synty's ban on generative-AI use ([EULA](https://syntystore.com/pages/end-user-licence-agreement)); Steam's disclosure requirement for player-facing AI assets ([PC Gamer](https://www.pcgamer.com/software/ai/steam-updates-ai-disclosure-form-to-specify-that-its-focused-on-ai-generated-content-that-is-consumed-by-players-not-efficiency-tools-used-behind-the-scenes/)).
- Agent-only Blender modeling plateaus without an external critic ([arXiv 2601.05016](https://arxiv.org/html/2601.05016v1); [LL3M](https://arxiv.org/html/2508.08228v1)).

### Inferences
- Comparison summary (as of 2026-12-13):

| Option | Stylized quality | Consistency | Cost | License / commercial | Portfolio originality | Automation fit |
|---|---|---|---|---|---|---|
| Blender Python (current) | Medium; rises with style rules and owner review | High (rules are code) | Free | Fully owned | Highest | Excellent (already wired) |
| Scripted voxels (.vox) | Medium for props, weak for organic characters | Very high | Free | Fully owned | High | Excellent |
| Meshy (paid) | Good for characters; dense meshes need cleanup | Medium (varies per generation) | ~¥1,850–3,084/mo | Owned on paid; CC BY 4.0 on free | Lower (AI look); disclose | Good (API/MCP on Pro+) |
| Tripo | Good low-poly props (P1/P2) | Medium | ~$20/mo (secondary source) | Free tier ambiguous; paid OK | Lower; disclose | Good (API) |
| Rodin Creator/Business | High; Smart Low-Poly | Medium | $24–120/mo | Paid tiers commercial | Lower; disclose | API only on Business |
| TRELLIS.2 | Good, PBR-oriented (realistic bias likely) | Medium | Free, but needs 24 GB GPU / Linux or hosted | MIT | Lower; disclose | Scriptable if hosted |
| Hunyuan3D 2.1 | Good | Medium | Free (self-host) | Excludes EU/UK/KR, including output display | Lower | Scriptable |
| Kenney / Quaternius | Clean, but widely recognized | High within a pack | Free | CC0 | Low (recognizable) | Easy |
| Synty | High polish, very recognizable | High | Paid | Commercial OK; no generative-AI use | Low (recognizable) | Easy |

- The quality bottleneck is taste and feedback, not tooling. Investing in a written, numeric art-direction spec and a fast screenshot-review loop will likely raise quality more than adding an AI 3D service.

### Gaps
- No verification of the owner's GPU (relevant for local TRELLIS.2 or Hunyuan).
- No hands-on test of any AI 3D tool on this project's marshmallow or ostrich designs. A small paid trial (one month, 3–5 assets) would settle the quality question empirically.
