# METRO LIFE — Expanded Gameplay and Visual Specification

**Product direction:** An original online city role-play game inspired by the broad genre and social-life systems of RP City Online. METRO LIFE must have its own city, interface, characters, vehicle designs, names, assets, and visual identity; do not copy another game's proprietary maps, models, UI, or branding.

## 1. Core experience

Players enter a persistent-feeling online city, create a character, choose a lawful starting occupation, earn in-game currency, obtain transport and housing, meet other players, and take part in city activities. The first release should prioritize a compact, polished city district over a huge unfinished map.

## 2. Character and identity

- Customizable player profile and display name.
- Initial placeholder characters may use a deliberately stylized clay-like material while gameplay systems are built.
- Placeholder characters must use a consistent rig, scale, pivot, collider, and animation contract so final character models can replace them without rewriting gameplay.
- Character customization: outfit slots, hair, face presets, accessories, and color variants.
- Third-person movement, camera follow, idle, walk, run, sit, interact, enter/exit vehicle, and job-specific animations.
- Show player name and current job where appropriate; allow privacy and visibility settings.
- Save character appearance server-side; validate all owned cosmetic items.

## 3. Jobs and role-play

Every character has a current occupation or role. A new player receives a beginner role or chooses from unlocked entry-level jobs. Jobs should be designed as playable loops, not just labels.

Initial job candidates:
- Taxi driver: accept a ride request, collect passenger, follow destination, receive server-calculated fare.
- Delivery courier: accept package tasks, navigate to drop-off, complete delivery.
- Bus driver: operate a fixed route and stop sequence.
- Mechanic: inspect a vehicle, accept a repair task, complete a timed interaction.
- Shop worker: serve customers and restock approved inventory.
- City services: structured public-service role with clear permissions and supervised actions.

Job rules:
- Job requirements, cooldowns, rewards, and progression are configured on the server.
- Only the server can approve completion and award COIN or GEM.
- A player can switch jobs under defined cooldown and eligibility rules.
- No job should grant moderation/admin powers by default.
- Job reputation and levels may unlock new tasks, uniforms, and vehicles.
- Avoid repetitive grind: include short, varied, understandable tasks.

## 4. Vehicles and motorcycles

Vehicle presentation target: high-quality, believable, original 3D designs, with mobile performance budgets.

- Cars: compact, sedan, SUV, sports, utility, taxi, and bus classes.
- Motorcycles: commuter and sport classes.
- Exterior details: body panels, glass, lights, mirrors, wheels, tires, paint, and trim.
- Interior details where the camera supports them: dashboard, steering wheel, seats, mirrors, and instrument display.
- Vehicle entry/exit, door and light states, horn, brake/reverse lights, steering, suspension response, and wheel rotation.
- Driving model with acceleration, braking, steering, traction, collision response, and optional assisted controls.
- Ownership, garage, spawn/despawn, vehicle condition, repair, and customization.
- Vehicle designs must be original or properly licensed. Do not reproduce real-world manufacturer logos or exact protected trade dress without permission.
- Use LODs, occlusion, texture compression, GPU instancing where appropriate, and quality tiers for Android devices.
- Networked vehicle movement and ownership must be server validated; clients may predict locally for responsiveness.

## 5. In-game smartphone

The phone is a diegetic in-game UI that opens from a dedicated HUD button and pauses or limits selected controls while open.

Apps planned:
- Contacts and player directory (with privacy controls).
- Private messages and notifications.
- City map and navigation.
- Bank account and transaction history.
- Marketplace for approved player listings.
- Taxi request and delivery/job app.
- Job profile, shifts, and earnings.
- Settings, accessibility, and support/reporting.

Phone safety and integrity:
- Do not expose real phone numbers, email addresses, or external personal data of players.
- Private messages require block, report, and rate-limit controls.
- Bank transfers and marketplace transactions must be server-authoritative and auditable.
- The phone UI must be readable on small Android screens and support safe-area layouts.

## 6. City, maps, and interaction

- Begin with one compact city district containing a central road network, residential blocks, shops, a garage, job locations, and a public meeting area.
- Add additional districts only after the first district is performant and populated with meaningful activities.
- Provide clear navigation landmarks, map labels, traffic signs, sidewalks, street lighting, and day/night lighting.
- Interactable doors and service counters should use consistent interaction prompts.
- Interior access should be selective in the first release; prioritize a small number of polished interiors.
- Weather and time-of-day can be added after stable lighting and performance.

## 7. Economy: COIN and GEM

- COIN: primary gameplay currency earned through validated jobs and activities.
- GEM: premium-style progression currency; no real-money purchase flow is part of this initial implementation.
- Wallet balance is read-only from the client perspective.
- All credits, debits, transfers, rewards, and purchases must be processed by trusted backend transactions with an immutable ledger and idempotency protection.
- Never accept a client-supplied balance or reward amount.
- Provide transaction history and clear error states.

## 8. Multiplayer, social, and moderation

- Dedicated authoritative server for movement, vehicles, jobs, and gameplay state.
- Player presence and chat are separate from the gameplay simulation.
- Global chat and private messages with rate limits, block/report, and moderation workflows.
- Admin dashboard: search player, inspect reports, review evidence/context, warn, temporary ban, permanent ban, unban, and record reason.
- Role-based access control; admin privileges are never granted by a client flag.
- Audit log for every moderation action, staff actor, target, reason, and timestamp.
- Ban checks must be enforced by trusted backend and game server at login and during sessions.
- Provide appeal/support path and avoid public exposure of private moderation details.

## 9. Cinematic entry and interface

- Short skippable cinematic intro with original city establishing shots and restrained camera movement.
- Main menu: Play, Character, Garage, Jobs, Phone, Settings, and Support as features become available.
- Consistent METRO LIFE visual language: premium urban styling, legible typography, restrained motion, and clear touch targets.
- Login and account screens should be visually separate from gameplay HUD.
- Add reduced-motion and lower-quality settings.

## 10. Audio and feedback

- Original ambient city soundscape, UI feedback, vehicle sounds, and job interaction sounds.
- Use licensed or original audio only.
- Mix and compress audio for mobile speakers and headphones.
- Include independent volume controls for music, ambience, vehicles, and UI.

## 11. Android quality targets

- Stable frame pacing is more important than expensive effects.
- Scalable graphics presets: Low, Medium, High.
- Dynamic resolution or resolution scaling where supported.
- LODs, baked lighting for static environments, efficient colliders, texture atlases, and pooled effects.
- Avoid loading the entire city at once; use additive scene streaming or district chunks.
- Test on low, mid, and high tier Android devices before release.
- Add profiling and memory budgets before adding large quantities of assets.

## 12. Delivery order

1. Finish auth configuration and verify real account flows.
2. Create a Unity URP Android project and a playable third-person clay-character prototype.
3. Build one small city block with touch movement and interaction.
4. Connect two clients to a test authoritative server and synchronize players.
5. Add the first vehicle and basic driving.
6. Add one complete job loop with server-validated rewards.
7. Add smartphone shell, then map, contacts, messages, and bank screens.
8. Add garage, more vehicle classes, and customization.
9. Add moderation backend and staff dashboard.
10. Expand the city, jobs, interiors, audio, and visual polish after performance tests.

## 13. Acceptance criteria

A feature is not considered complete merely because a source file exists. Each milestone must include:
- Unity compile result and supported Unity version.
- Reproducible setup steps.
- Unit or integration checks where practical.
- Android device test for touch and performance features.
- Server-side validation for economy, jobs, moderation, and multiplayer state.
- Documented known limitations.
