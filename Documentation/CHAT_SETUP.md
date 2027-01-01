# METRO LIFE Chat Setup

## Included in this milestone

- Global chat table with message length constraints
- Row Level Security for authenticated reads and own-user inserts
- Message reporting through the player reports table
- Unity REST service for recent messages and sending messages
- Unity chat panel with polling and duplicate-message filtering

## Database setup

1. Open the METRO LIFE Supabase project.
2. Open SQL Editor.
3. Run `Database/migrations/001_initial_schema.sql` first if it has not been applied.
4. Run `Database/migrations/002_chat_foundation.sql`.
5. Confirm the `chat_messages` table is available through the Data API.
6. Confirm Row Level Security is enabled and the policies are present.
7. Confirm `chat_messages` is included in the `supabase_realtime` publication if you plan to add push subscriptions later.

## Unity setup

1. Add `MetroLifeChatPanel` to the chat screen GameObject.
2. Assign the chat log TMP_Text, message TMP_InputField, send Button, and status TMP_Text.
3. Keep `channelId` as `global` for the first release.
4. Ensure `MetroLifeAuthBootstrap` exists in the first scene and has a valid Auth Config asset.
5. Test with two separate authenticated accounts.

## Current limitations

- The current Unity panel polls the REST API every few seconds. It is not yet a push-based Realtime subscription.
- Message sender labels use a shortened player ID. Display-name lookup and caching are not implemented yet.
- The client applies a small send delay for user experience, but this is not a security control. A trusted backend rate limit and abuse detection are still required.
- Private messages, channel membership, mute/block controls, moderator message removal, and chat retention rules are future work.
- Do not expose moderator actions directly to the Unity client.
