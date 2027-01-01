# METRO LIFE Authentication Setup

This guide configures the Unity authentication starter code with a Supabase project.

## 1. Supabase project values

1. Create or open the METRO LIFE Supabase project.
2. Copy the Project URL.
3. Copy the project's publishable key (or legacy anon key).
4. Never copy the service-role key into Unity or any public client.

In Unity:
1. Create a folder named `Assets/Resources/MetroLife`.
2. In the Project window, choose Create → METRO LIFE → Authentication Config.
3. Name the asset `MetroLifeAuthConfig`.
4. Enter the Project URL and publishable key.
5. Set the redirect URL to exactly `metrolife://auth/callback`.

## 2. Supabase Auth settings

In Supabase Dashboard → Authentication → URL Configuration:
- Add `metrolife://auth/callback` to the allowed Redirect URLs.
- Keep the Site URL set to a real project landing page; do not use localhost for a released mobile app.

In Authentication → Providers:
- Enable Email.
- Configure Google using OAuth credentials created for the METRO LIFE application.
- Save the provider settings.

Google provider setup also requires the Supabase callback URL shown in the Google provider configuration to be registered with the Google OAuth application. The app's deep-link URL is the final redirect back to Unity; these are two different redirect steps.

## 3. Unity bootstrap

1. Add an empty GameObject named `METRO LIFE Services` to the first scene.
2. Add `MetroLifeAuthBootstrap`.
3. Assign the `MetroLifeAuthConfig` asset.
4. Keep this object in the first scene; it persists between scenes.
5. Configure Android deep linking so the app receives `metrolife://auth/callback`.
6. Build and test on an Android device.

The bootstrap exposes:
- `RegisterAsync(email, password, displayName)`
- `LoginAsync(email, password)`
- `LoginWithGoogle()`
- `RecoverPasswordAsync(email)`
- `LogoutAsync()`

Subscribe to `AuthenticationCompleted` and `AuthenticationFailed` to update the login UI.

## 4. Email confirmation

If email confirmation is enabled, sign-up may return a user without an active session. Show a message telling the player to check their email. Do not treat account creation as a completed login until a valid session is returned.

For production, configure the confirmation email template and allowed redirect URLs. The password recovery request is implemented, but a dedicated password-reset callback screen and new-password flow still need to be added.

## 5. Current implementation boundaries

- The client uses Supabase Auth REST endpoints and the publishable/anon key.
- Google sign-in uses PKCE and a mobile deep link.
- Access and refresh tokens are currently held in memory only. They are not persisted between app launches.
- The PKCE verifier is held in memory while the external Google sign-in page is open. If Android terminates the app during that flow, restart Google sign-in.
- A secure Android Keystore-backed session store, token refresh scheduling, UI screens, and end-to-end device tests are still required before production.
- This code has been committed to GitHub but has not yet been compiled in Unity or tested against a configured Supabase project.

## 6. Security rules

- Never place the service-role key in a Unity asset, script, Remote Config, or APK.
- Never trust wallet amounts, job rewards, moderation status, or permissions sent by the client.
- Keep admin operations behind a trusted backend.
- Apply and verify Row Level Security policies before exposing database tables.
- Use HTTPS only.
