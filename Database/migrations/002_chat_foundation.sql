-- METRO LIFE: chat foundation
-- Public chat is readable by authenticated players; only a player may create
-- messages as themselves. Moderation mutations stay on a trusted backend.

create table if not exists public.chat_messages (
  id uuid primary key default gen_random_uuid(),
  channel_id text not null default 'global'
    check (channel_id ~ '^[a-z0-9_-]{1,48}$'),
  sender_id uuid not null references public.profiles(id) on delete cascade,
  body text not null check (char_length(body) between 1 and 500),
  moderation_state text not null default 'visible'
    check (moderation_state in ('visible', 'hidden')),
  created_at timestamptz not null default now(),
  edited_at timestamptz
);

alter table public.player_reports
  add column if not exists chat_message_id uuid
  references public.chat_messages(id) on delete set null;

create index if not exists chat_messages_channel_created_idx
  on public.chat_messages(channel_id, created_at desc)
  where moderation_state = 'visible';

create index if not exists chat_messages_sender_created_idx
  on public.chat_messages(sender_id, created_at desc);

create index if not exists player_reports_message_idx
  on public.player_reports(chat_message_id)
  where chat_message_id is not null;

alter table public.chat_messages enable row level security;

drop policy if exists "chat_select_visible_authenticated" on public.chat_messages;
create policy "chat_select_visible_authenticated"
  on public.chat_messages
  for select
  to authenticated
  using (moderation_state = 'visible' or sender_id = (select auth.uid()));

drop policy if exists "chat_insert_as_self" on public.chat_messages;
create policy "chat_insert_as_self"
  on public.chat_messages
  for insert
  to authenticated
  with check (
    sender_id = (select auth.uid())
    and moderation_state = 'visible'
    and char_length(body) between 1 and 500
  );

-- No client UPDATE or DELETE policy is created. Moderation and removal must
-- be performed through a trusted backend with explicit staff authorization.

-- Enable database-change broadcasts for the chat table when the standard
-- Supabase Realtime publication exists. Safe to run more than once.
do $$
begin
  if exists (select 1 from pg_publication where pubname = 'supabase_realtime')
     and not exists (
       select 1
       from pg_publication_tables
       where pubname = 'supabase_realtime'
         and schemaname = 'public'
         and tablename = 'chat_messages'
     )
  then
    alter publication supabase_realtime add table public.chat_messages;
  end if;
end
$$;
