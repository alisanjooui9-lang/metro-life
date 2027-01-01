# METRO LIFE Development Roadmap

## Phase 0 — Repository foundation
- [x] Initialize repository documentation
- [x] Define technology direction and security principles
- [ ] Create Unity project (URP, Android target)
- [ ] Add Unity project settings and packages

## Phase 1 — Accounts and player data
- [ ] Configure Supabase project
- [ ] Apply database migrations
- [x] Commit email sign-up/sign-in client code (live integration test pending)
- [x] Commit Google OAuth PKCE client code (provider configuration and device test pending)
- [x] Add player profile and wallet read services
- [x] Add password recovery email request (reset callback flow pending)
- [x] Add in-process session refresh checks (secure persistent storage pending)

## Phase 2 — Playable offline prototype
- [ ] Third-person character controller
- [ ] Touch controls for Android
- [ ] Camera follow
- [ ] Basic clay-style placeholder character
- [ ] Small test environment

## Phase 3 — Online foundation
- [ ] Select and implement dedicated authoritative game server
- [ ] Authenticate game connections
- [ ] Synchronize player movement and presence
- [ ] Reconnect and disconnect handling
- [ ] Server capacity and abuse limits

## Phase 4 — Social systems
- [x] Public chat REST schema and Unity polling panel (push Realtime pending)
- [ ] Private messages
- [ ] Player block and report
- [x] Player and chat-message report submission
- [ ] Moderation queue and server-side rate limits

## Phase 5 — City gameplay
- [ ] First city map
- [ ] Vehicle ownership and driving
- [ ] Garage
- [ ] Jobs and missions
- [ ] Server-authoritative COIN and GEM economy

## Phase 6 — Administration and release
- [ ] Admin roles and protected dashboard
- [ ] Ban/unban with reason and audit history
- [ ] Monitoring and backups
- [ ] Android performance testing
- [ ] Closed testing and release preparation

## Implementation order

Do not build all features at once. First prove the account flow, then a playable offline prototype, then a small online test with two clients. Add economy and moderation only after server authority and permissions are in place.
