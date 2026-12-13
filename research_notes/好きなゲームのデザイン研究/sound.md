# Soft, squishy, cute SFX for a marshmallow hero (and funky BGM)

Context: today's SFX are synthesized in C#. The landing sound is a 0.13 s sine sweeping 150->80 Hz, mixed with low-passed white noise, with a sharp attack. The press sound is similar (210->120 Hz). The owner says both sound like "a frying pan being hit". Research date: 2026-12-13. Budget: about 18 tool calls. Some pages could not be fetched (ZapSplat's license page returned 403, the Suno blog did not resolve, and the surgepy README returned 404). Those gaps are marked below.

## 1. Why the current sounds read as "a frying pan hit", and what makes a sound read as soft or squishy

### Takeaway
A sharp-attack, very short, pitched burst is basically the recipe for a struck object. The instant onset adds a broadband click, and a dropping pitch over about 100 ms is the classic percussive "tom/pan" gesture. "Squish" comes from slow pressure plus trapped air and suction (wet, bubbly, irregular noise), not from an impact. I found no single source that explains the "pan" effect directly, so the mechanism below is partly my own acoustic reasoning.

### Cited Findings
- Transients are "short-lived and chaotic bursts of acoustical energy". Transient regions are very short and can contain rapid fluctuations. — [CCRMA, J.O. Smith, Transient Models](https://ccrma.stanford.edu/~jos/sasp/Transient_Models.html)
- In piano modelling, the attack transient is described as the initial, inharmonic, noisy onset, which is why the onset reads as less pitched than the sustain. — [DAFx-12 paper (Maynooth)](https://mural.maynoothuniversity.ie/id/eprint/4122/1/dafx12_submission_53.pdf)
- In timbre research, removing the low-level noisy attack transients at the very onset changes the perceived quality of a tone. The onset is a strong cue for what kind of object we hear. — [McAdams 2019, Timbre: Acoustics, Perception and Cognition, ch.2](https://www.mcgill.ca/mpcl/files/mpcl/mcadams_2019_timbreacoustperceptcogn_ch2.pdf); [Siedenburg 2019, transients](https://www.uni-oldenburg.de/f/6/dept/mediphysik/ag/musik-wahrnehmung/siedenburg2019transients.pdf)
- Inharmonic partials are characteristic of metallic and indefinite-pitch instruments such as cymbals. — [Wikipedia: Timbre](https://en.wikipedia.org/wiki/Timbre)
- A squish is "slow pressure rather than impact". A sponge gives an "airy compression". With slime, most of the sound comes from trapped air and suction, which is why it pops and squelches at the same time. — [Morphic, squish sound effects](https://morphic.com/resources/sounds/squish-sound-effect); [Morphic, slime sound effects](https://morphic.com/resources/sounds/slime-sound-effects)
- Slime is kneaded between the fingers, producing "little pops of air". — [Morphic slime](https://morphic.com/resources/sounds/slime-sound-effects)
- Pitched-up variants can sound unnatural or "chipmunk"-like, which also applies to cute pitched-up sounds that are pushed too far. — summarized from a USPTO patent filing, [System for synthesizing sounds from prototypes (US10453434)](https://image-ppubs.uspto.gov/dirsearch-public/print/downloadPdf/10453434)

### Inferences
These are my own acoustics and DSP reasoning, not taken from a source. The report writer should present them as practical guidance, not citations.
- **The sharp attack causes "splatter".** Turning a sine on in under about 1 ms spreads energy across the whole spectrum, so the ear hears a click or hit first. Struck metal also starts with an instant onset.
- **The sweep plus a short decay gives the "pan" body.** A 150->80 Hz exponential drop with a ~0.1 s decay is close to how a synth tom or kick is built. A pure sine has no formants (no vowel-like resonances), so the brain reads it as a resonant rigid body, not a soft one.
- **Flat noise adds "sizzle".** Uniform white noise, even low-passed, is steady hiss. It lacks the clumpy, irregular, bubbly micro-events of wet material. Steady broadband noise plus a ringing tone can resemble a struck metal sheet.
- **Recipe for "soft / squishy / marshmallow":**
  - Attack of 10-40 ms (no click). A slight swell, or several tiny overlapping onsets, instead of one hard onset.
  - Energy concentrated in the low-mids (about 150-800 Hz), with highs rolled off above about 3-5 kHz. Keep a little air around 6-10 kHz only for "fluff".
  - A band-pass or formant filter sweep that moves like a mouth: "wo-" -> "-u", rising or falling 300->900 Hz. This gives a vowel-ish "pofu" or "mufu".
  - Wetness from short, random, granular bursts of filtered noise (micro-pops, 1-5 ms each, at irregular intervals) instead of continuous noise.
  - Pitch bends:
    - Squish or compress: slightly downward or wobbly.
    - Release or jump: upward ("boing" or "pyon").
    - Landing: a soft thud plus a short upward "fu" from air escaping.
  - Light amplitude wobble (5-12 Hz tremolo) for jelly or springiness. Slight stereo detune or width only, because the game may be played on phones.
  - A soft release tail of 80-200 ms rather than a hard stop.
  - Layering: a body (low-mid thump) + a texture (wet or airy noise) + a sweetener (a tiny pitched "pop" or mouth sound).

### Gaps
- I found no authoritative article that analyzes "why a short sine plus noise sounds like a frying pan". The mechanism above is reasoning, consistent with the transient and timbre literature but not quoted from it.

## 2. Foley methods for squishy sounds, and how pro casual games approach cute SFX

### Takeaway
The standard squish foley sources are wet sponges, slime or putty, and rubber gloves, plus mouth sounds, recorded very close and in a dead (non-reflective) space. Published sound-design detail on Fall Guys, Animal Crossing, Crossy Road and Zooba is thin. The useful quotes are "what's inside a Fall Guy?", Fall Guys' balloon sample and "soft-sounding synths", and Animal Crossing's material-dependent footsteps and invented creature voices.

### Cited Findings
**Foley materials and technique**
- Foley artists use wet sponges in a bowl for "the squishy stuff". The same guide advises against monitoring takes on open-back headphones and recommends deadening the room with blankets. — [Pixflow, Foley sound effects at home](https://pixflow.net/blog/foley-sound-effects-at-home/)
- Record thick transparent slime very close with an ASMR-style mic. — [Media.io, squish SFX](https://www.media.io/audio-effects/squish-sound-effects.html)
- PremiumBeat's foley tips include flapping cleaning gloves (used there for bird wings). Rubber gloves are a common foley prop. — [PremiumBeat, recording foley fundamentals](https://www.premiumbeat.com/blog/recording-foley-and-sound-effects-the-fundamentals/)
- General home foley recording practice (mic distance, room, noise) is covered in [iZotope, How to record foley at home](https://www.izotope.com/en/learn/how-to-record-foley-at-home) and [RØDE, quick guide to recording foley](https://rode.com/en-bg/about/news-info/a-quick-guide-to-recording-foley-effects).

**Fall Guys (Mediatonic)**
- Sound designers asked "What's inside a Fall Guy?" so they would know what sound the character should make. In other words, they defined the character's material first. — [Tonight (IOL), Fall Guys developers talk crunch, level design and lore](https://m.tonight.co.za/technology/gaming/fall-guys-developers-talk-crunch-level-design-and-lore-c2c129f6-ddaa-43cf-81c3-bed3974e2ed6)
- The composers Jukio Kallio and Daniel Hagström used a recording of a balloon being inflated as an essential sound in the main theme. They also leaned on "soft-sounding" synths, which they credit with giving the game its character. — [Bandcamp Daily interview (Oct 2020)](https://daily.bandcamp.com/features/jukio-kallio-daniel-hagstrom-fall-guys-soundtrack-interview)
- ESPN describes the beans as making "jubilant noises". — [ESPN](https://africa.espn.com/esports/story/_/id/29734365/meet-minds-fall-guys-costumes)

**Animal Crossing (Nintendo, sound director Kazumi Totaka)**
- Totaka has been sound director across the series. — [Wikipedia: Kazumi Totaka](https://en.wikipedia.org/wiki/Kazumi_Totaka)
- In New Horizons, footsteps change with the surface and with the ground's wetness after rain, and items dropped on soggy ground sound different. — [Audiokinetic blog, Rain and Terrain](https://www.audiokinetic.com/en/blog/animal-crossing-is-playable-by-the-totally-blind)
- Footsteps also vary by footwear, according to a secondary listicle. — [WhatCulture](https://whatculture.com/gaming/animal-crossing-10-wonderful-tiny-details-youve-probably-missed)
- On the rain music, Totaka said the team thought about what music would enhance the sound of rain rather than represent it. — [Arkansas Democrat-Gazette via PressReader](https://www.pressreader.com/usa/arkansas-democrat-gazette/20200531/283820035807683)

**Crossy Road and Zooba**
- No audio-focused interviews were found. — [search results: Red Bull](https://redbull.com/gb-en/crossy-road-hipster-whale-interview) and [PocketGamer.biz, Making of Crossy Road](https://www.pocketgamer.biz/making-of-crossy-road/) cover design, not sound.

### Inferences
- **Copy Fall Guys' method, not its sounds.** Decide what the marshmallow is made of first: airy foam, sugar crust, a slightly sticky surface. Then pick foley props that share those properties.
  - Body: slowly squeezing a real marshmallow or a dry kitchen sponge right next to the mic.
  - Wet texture: a damp sponge.
  - Air release: the tail of a rubber glove or a balloon.
  - Cuteness: mouth sounds such as lip pops, "puh" and "fu" breaths, and cheek pops.
- **For an AI agent this has to be human-recorded.** The owner could record 10-20 takes on a phone in a quiet room with blankets. The agent can then trim, normalize, EQ and layer them with scripted tools (for example ffmpeg or SoX). This assumes those tools are installed; I did not verify that.
- **Animal Crossing's lesson is context variation**: the surface affects the footstep. This maps directly onto different landing sounds per platform type (a picnic cloth, a sandwich, a cup, and so on).

### Gaps
- I found no interview on Crossy Road or Zooba sound design, and no sound-designer-specific (non-composer) interview for Fall Guys.
- I found no direct Totaka quote about cute SFX design. Japanese-language sources (Iwata Asks, CEDEC talks) were not searched.

## 3. Sound libraries and their licenses (portfolio game on unityroom and itch.io)

### Takeaway
The safest sources are CC0 ones (Kenney, Freesound items marked CC0) and the Sonniss GDC bundles. Sonniss requires no attribution, but it forbids redistributing the raw files and using them for AI training. Pixabay requires no attribution but forbids standalone redistribution. Freesound CC-BY items and ZapSplat's free tier are fine if you keep a credits list. Avoid CC-BY-NC and Sampling+ if the game might ever be monetized.

### Cited Findings
**Freesound**
- On CC0: "you can do pretty much what you want with the sound", but you "can't claim you are the author". — [Freesound FAQ](https://freesound.org/help/faq/)
- On CC-BY: "you should always mention the original creators of the sounds when you use them". A credit names the sound, the author, a link and the license. For long lists, link to a full credits page. Your account has an attribution list of everything you downloaded. — [Freesound FAQ](https://freesound.org/help/faq/)
- On CC-BY-NC: "you can't earn any money with the piece of work you create". Sampling+ is a legacy license that Creative Commons retired, and it forbids commercial advertising. — [Freesound FAQ](https://freesound.org/help/faq/)
- Remixes of CC-BY sounds must still credit the original author. — [Freesound FAQ](https://freesound.org/help/faq/)

**Sonniss #GameAudioGDC bundle (license v2.0, effective 27 Aug 2026)**
- Allowed: use on unlimited personal and commercial projects for life, including synchronization in games, with no attribution required.
- Not allowed: distributing, publishing or sub-licensing the files "as sound effects", even modified ones, and selling the raw effects.
- Expressly prohibited: using the files to train AI.
- Files downloaded before 27 Aug 2026 fall under the license version in force on their download date. — [Sonniss GDC bundle license](https://sonniss.com/gdc-bundle-license/)
- A GDC 2026 bundle was released in March 2026. — [Bedroom Producers Blog](https://bedroomproducersblog.com/2026/03/16/sonniss-gdc-2026-bundle/); [rekkerd.org](https://rekkerd.org/sonniss-releases-gdc-2026-game-audio-bundle/)

**Kenney**
- The audio packs (UI Audio, Interface Sounds, RPG Audio, Digital Audio, Music Jingles, Sci-fi Sounds) are listed as CC0. Credit is appreciated but not required. — [kenney.nl UI Audio](https://kenney.nl/assets/ui-audio); [kenney.nl Interface Sounds](https://kenney.nl/assets/interface-sounds); [OpenGameArt Kenney Interface Sounds](https://opengameart.org/content/interface-sounds)

**ZapSplat**
- "The majority of our sounds are released under our Standard License which does require attribution." — [ZapSplat FAQ, license & usage](https://www.zapsplat.com/faq-category/license-and-usage/)
- According to third-party summaries:
  - Games and apps are permitted uses.
  - Standalone redistribution is not allowed.
  - AI training is prohibited.
  - Free accounts get MP3 downloads.
  - The paid Gold/Premium tier removes attribution and adds WAV files.
  — [licenseorg.com ZapSplat guide](https://licenseorg.com/guide/music-audio/zapsplat); [Cinevva guide (2026)](https://app.cinevva.com/guides/free-sound-effects-music)
- I could not fetch the official license page (HTTP 403), so these points are not verified against the official text.

**Pixabay Content License**
- Free to use, attribution not required, and modification allowed.
- You cannot "sell or distribute Content ... on a Standalone basis", meaning nearly unmodified files.
- Restrictions apply to trademarks and to recognizable people.
- You must check third-party rights yourself. — [Pixabay license summary](https://pixabay.com/service/license-summary/)
- The summary page does not specifically address games or Content ID. — same source

**OpenGameArt**
- Hosts Kenney's packs under CC0 [OpenGameArt](https://opengameart.org/content/interface-sounds). Licenses vary by upload; I did not fetch OpenGameArt's license FAQ.

### Inferences
- **For unityroom and itch.io, embedding sounds inside a built game is "use in a project", not standalone redistribution.** That makes Sonniss, Pixabay and ZapSplat compatible.
- **But the public GitHub repo matters.** The owner plans to push to GitHub as a portfolio. Committing raw Sonniss, Pixabay or ZapSplat WAV files to a public repo could count as redistributing them as sound effects. Options:
  - Keep only CC0 or self-made audio in the public repo.
  - Keep licensed raw files out of Git, for example in a `.gitignore`d folder.
  - Check each license before committing.
- **Keep a `CREDITS` file** listing every asset with its source URL and license. This satisfies CC-BY and ZapSplat, and it also looks professional in a portfolio.
- **Pure CC0 squish packs are rare.** The most practical mix is probably:
  - Freesound CC0 squish/slime/sponge recordings (search terms: squish, squelch, sponge, marshmallow, slime, mouth pop), filtered by the CC0 license.
  - Sonniss bundles for wet and foley layers.
  - The agent's own processing on top.

### Gaps
- I did not verify unityroom's own terms on third-party audio or on credit display.
- I did not read the OpenGameArt license FAQ or the Pixabay full Terms of Service (on Content ID or music).
- I did not get the official ZapSplat license text (403).

## 4. Synthesis tools: sfxr family vs. more capable options for an agent

### Takeaway
sfxr, jsfxr, Bfxr and ChipTone are built for retro and chiptune sounds. They can make a usable "boing", but not a convincing wet squish. For an agent, the best paths are:
- improving the existing C# procedural synth (formant filter, granular wet noise, slow attack), or
- rendering offline with a scriptable tool, then layering with a few real recordings.

### Cited Findings
- jsfxr is a JavaScript port of DrPetter's sfxr. — [jsfxr on itch.io](https://chr15m.itch.io/jsfxr)
- Bfxr keeps sfxr's interface and adds new waveforms, filters and a mixer. It is free and open source. — [AlternativeTo, bfxr](https://alternativeto.net/software/bfxr/)
- ChipTone was inspired by bfxr. It adds 9 effects and a "Mutate" button that produces series of similar sounds. It is free but proprietary. — [Boombox Post review by Tess Fournier (2018)](https://boombox-post.squarespace.com/blog/2018/5/25/lunch-and-learn-chip-tone); [ChipTone on itch.io](https://sfbgames.itch.io/chiptone/comments?after=60)
- ChipTone "primarily focuses on retro-style sound effects". The sfxr family specializes in chiptune game SFX. — [AlternativeTo, ChipTone](https://alternativeto.net/software/chiptone) (aggregator, so treat as directional)

### Inferences
These are from my own knowledge and were not verified in this session.
- **Surge XT** has Python bindings ("surgepy") in its repo for offline rendering. I could not fetch the README (404), so this is unverified.
- **Vital** is a GUI-first wavetable synth with no official headless renderer.
- **LMMS** has a command-line render mode (`lmms --render project.mmpz`), but I did not verify it in this session.
- **The most agent-friendly path is the existing C# synth, upgraded.** Concrete changes:
  - Attack envelope of 15-30 ms with a smoothstep shape. Release of 100-200 ms.
  - Replace the bare sine with a sine plus 2nd harmonic, or a soft triangle, run through a resonant band-pass "formant" whose center frequency sweeps (for example 400 -> 900 -> 500 Hz for "pofu").
  - Replace steady white noise with granular noise: 20-60 random micro-grains, each 2-6 ms long with a Hann window, band-passed around 1-3 kHz at low level.
  - Add a tiny FM or vibrato wobble (6-10 Hz, ±3-5% pitch) for a jelly feel.
  - Low-pass the final mix at about 4-6 kHz.
  - Render to WAV once, either at edit time or as a cached AudioClip, so you can inspect and A/B compare.
- **Use the sfxr family only for a "boing" sweetener.** For example, a sine with an upward slide and vibrato for the jump, then low-passed.

### Gaps
- I did not verify surgepy's or LMMS's headless rendering against primary docs (the fetch failed and was not searched further).
- I found no article that evaluates these tools for "soft/cute" (non-retro) SFX.

## 5. Processing in Unity: variation, layering, mixer, per-character sets

### Takeaway
Use 3-5 variants per event, small random pitch (about ±1-2 semitones at most) and volume variation, optional layers, and an AudioMixer with SFX, Music and UI groups. Rising pitch steps across a combo add reward. Keep UI and feedback cues consistent so players recognize them.

### Cited Findings
- Repetition causes listening fatigue. One sound designer proposes a "nuisance score" for tracking which sounds wear players down. Layering 3 layers × 5 variations gives 125 combinations, or 625 with an optional sweetener layer. Some sounds should stay repetitive "to provide that safety of recognition". — [A Sound Effect, game audio immersion](https://www.asoundeffect.com/game-audio-immersion/)
- Small random pitch changes on each play add natural variation and improve game feel. Raising pitch across chained actions (combos) in semitone steps sounds natural. — [Game Developer, The power of pitch shifting](https://gamedeveloper.com/audio/the-power-of-pitch-shifting)
- Pure pitch or volume randomization can sound unnatural ("chipmunk"). Recording several real takes is better. — [USPTO patent US10453434](https://image-ppubs.uspto.gov/dirsearch-public/print/downloadPdf/10453434)
- Multiple clip variants are the common approach, at some memory and asset-management cost. — [Packt, randomizing audio](https://subscription.packtpub.com/book/game-development/9781787286450/2/02lvl1sec17/randomizing-audio)

### Inferences
- **Implement a `SoundSet` ScriptableObject** holding the clips, pitch range, volume range and an optional layer list. Give each character a `CharacterSoundProfile` with charge, jump, land, perfect-land and fall SoundSets. This matches the owner's per-character idea and the Fall Guys "what's inside?" principle.
  - Marshmallow: airy, "pofu".
  - Jelly: wobbly.
  - Mochi: stretchy, sticky.
- **Charge squish:** a looped or granular "mumu..." whose pitch and filter cutoff rise with charge amount. Map it with `AudioSource.pitch` and a low-pass cutoff exposed on the AudioMixer.
- **Landing:** scale volume and low-pass cutoff by impact velocity. Use a quieter, darker "pofu" for soft landings. On a center or "perfect" landing, add a sweetener and raise its pitch by +1 semitone per consecutive streak.
- **AudioMixer:**
  - Duck the Music group a few dB during big stingers (the Duck Volume effect or a snapshot).
  - Put a gentle global low-pass and a small room reverb on SFX for cohesion, matching the "soft" art direction.
- **Platform material variation (from Animal Crossing):** the landing sound depends on the platform type.

### Gaps
- I did not fetch Unity's official AudioMixer documentation. The Unity API features above (Duck Volume, exposed parameters, snapshots) come from my knowledge and should be checked against the Unity 6 docs.

## 6. Funky BGM: royalty-free sources and AI music generators (2026)

### Takeaway
Suno paid plans give commercial-use rights only for songs created and downloaded while subscribed. Its 2025-2026 term changes make "ownership" murky. Udio's status after its label settlements is unclear. For a portfolio game, a human-made royalty-free funk track (Pixabay Music, no attribution required) or a commissioned or self-made track is lower-risk.

### Cited Findings
**Suno**
- Free-plan songs are for non-commercial use only, and subscribing later does not retroactively grant commercial rights. Paid Pro and Premier plans grant commercial use. — [terms.law, Suno ownership guide](https://terms.law/ai-output-rights/suno/); [Soundverse blog](https://www.soundverse.ai/blog/article/can-i-use-suno-songs-commercially) (secondary)
- Suno adjusted its ownership terms after its Warner Music partnership. Reports say paid users get commercial-use rights but are generally not considered the "owner". Commercial rights are tied to downloaded songs, and remixes are restricted to personal, non-commercial use. — [Music in Africa](https://www.musicinafrica.net/magazine/suno-adjusts-ai-music-ownership-terms-after-warner-music-partnership); [licenseorg.com 2026](https://licenseorg.com/blog/ai-music-licensing-suno-elevenlabs)
- One secondary source cites revised terms (revised Aug 10, effective Sep 3, 2026) with download caps per plan (Pro 20/month, Premier 60/month). I could not verify this: Suno's official blog URL ([about.suno.com/blog/suno-updates-tos](https://about.suno.com/blog/suno-updates-tos)) failed to resolve. — search result summary, unverified
- US copyright requires human authorship, so purely AI-generated tracks may not be protectable. — [Dynamoi](https://dynamoi.com/learn/ai-music-distribution/do-i-own-my-ai-generated-music.html.md) (secondary)

**Udio**
- After settling with Universal Music Group, Udio reportedly moved toward a walled-garden listening and sharing model. That would end user ownership and downloads. Another source claims paid plans still allow commercial use. The sources conflict, so check Udio's own terms. — [Dubspot blog 2026](https://blog.dubspot.com/ai-music-licensing-explained-2026); [Mubert blog](https://mubert.com/blog/ai-music-for-commercial-use-licences)

**Pixabay Music**
- Falls under the same Pixabay Content License as the SFX: no attribution, no standalone redistribution. — [Pixabay license summary](https://pixabay.com/service/license-summary/)

### Inferences
- **For a job-hunting portfolio, AI-generated BGM carries a small reputational risk.** Interviewers may ask "who made the music?", and the legal status is still moving. A credited human track (Pixabay, CC-BY artists on Freesound or OpenGameArt) is easy to explain.
- **A cheap middle ground the owner might enjoy:** make a simple funk loop themselves in a free DAW (LMMS, or a phone app), or commission a short loop.
- **Fall Guys precedent:** its music deliberately used soft synths plus a playful real-world sample (a balloon) [Bandcamp Daily](https://daily.bandcamp.com/features/jukio-kallio-daniel-hagstrom-fall-guys-soundtrack-interview). A funk loop with a marshmallow squish sample as a percussion hit would tie the BGM to the hero.

### Gaps
- I did not search specific royalty-free funk sources (for example Incompetech/Kevin MacLeod CC-BY or the YouTube Audio Library) or check their license pages.
- I could not verify Suno's official current Terms of Service or Udio's current terms against primary pages. Re-check both before using them.
