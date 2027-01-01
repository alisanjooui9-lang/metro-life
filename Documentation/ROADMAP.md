# METRO LIFE Development Roadmap

## Phase 0 — Repository foundation
- [x] Initialize repository documentation
- [x] Define technology direction and security principles
- [ ] Create Unity project (URP, Android target)
- [ ] Add Unity project settings and packages

## Phase 1 — Accounts and player data
- [ ] Configure Supabase project
- [ ] Apply database migrations
- [ ] Implement email sign-up/sign-in
- [ ] Configure Google OAuth and redirect URLs
- [ ] Create player profile flow
- [ ] Add account recovery and session handling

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
- [ ] Public chat
- [ ] Private messages
- [ ] Player block and report
- [ ] Moderation queue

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
