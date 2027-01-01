# METRO LIFE — Offline Prototype Build

This repository now includes a first generated 3D city-block vertical slice. It is deliberately offline and uses placeholder geometry; it is not the online release.

## Open the Unity project
1. Install Unity Hub and Unity Editor **2022.3.62f1 LTS** with Android Build Support (SDK, NDK and OpenJDK).
2. In Unity Hub choose Add > Add project from disk and select the repository's `Unity` folder.
3. Let Unity import the project and compile scripts.
4. In the Unity menu choose **METRO LIFE > Build Offline City Prototype Scene**.
5. Open `Assets/Scenes/MetroLifePrototype.unity` and press Play.

## Prototype controls
- Desktop: WASD / arrow keys to move, E or F to enter/exit the car, Escape to toggle phone.
- Android: on-screen directional controls, phone and enter/exit buttons.
- Phone: Jobs, Garage, Bank and Map tabs. The demo job reward is local-only.

## Android build
1. Switch Platform to Android in File > Build Settings.
2. Set orientation to Landscape Left or Auto Rotation.
3. Set package identifier to `com.metrolife.cityrp`.
4. Build an APK for a development smoke test.

## Important limitations
- The city, character and car are generated placeholder meshes. They are not final production art.
- Vehicle physics and mission rewards are local prototype behavior, not authoritative gameplay.
- No online multiplayer, live Supabase configuration, realtime chat, secure wallet backend, or moderation service is connected by this scene.
- A successful Unity compile and Android build must be recorded from a real Unity environment before calling this milestone tested.
