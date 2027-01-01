-- METRO LIFE: initial PostgreSQL schema for Supabase
-- Apply using Supabase SQL Editor or the project's migration workflow.
-- Sensitive writes must be performed by trusted server code.

create extension if not exists pgcrypto;

create table if not exists public.profiles (
  id uuid primary key references auth.users(id) on delete cascade,
  display_name text not null check (char_length(display_name) between 3 and 20),
  avatar_key text,
  created_at timestamptz not null default now(),
  updated_at timestamptz not null default now()
);

create table if not exists public.player_wallets (
  player_id uuid primary key references public.profiles(id) on delete cascade,
  coin bigint not null default 0 check (coin >= 0),
  gem bigint not null default 0 check (gem >= 0),
  updated_at timestamptz not null default now()
);

create table if not exists public.wallet_transactions (
  id uuid primary key default gen_random_uuid(),
  player_id uuid not null references public.profiles(id) on delete cascade,
  currency text not null check (currency in ('COIN', 'GEM')),
  amount bigint not null check (amount <> 0),
  reason text not null,
  reference_id text,
  created_at timestamptz not null default now()
);

create table if not exists public.player_reports (
  id uuid primary key default gen_random_uuid(),
  reporter_id uuid not null references public.profiles(id) on delete cascade,
  reported_player_id uuid references public.profiles(id) on delete set null,
  category text not null check (char_length(category) between 2 and 40),
  description text not null check (char_length(description) between 5 and 1000),
  status text not null default 'open' check (status in ('open', 'reviewing', 'resolved', 'rejected')),
  created_at timestamptz not null default now(),
  reviewed_at timestamptz
);

create table if not exists public.player_bans (
  id uuid primary key default gen_random_uuid(),
  player_id uuid not null references public.profiles(id) on delete cascade,
  moderator_id uuid references public.profiles(id) on delete set null,
  reason text not null check (char_length(reason) between 3 and 500),
  starts_at timestamptz not null default now(),
  ends_at timestamptz,
  revoked_at timestamptz,
  created_at timestamptz not null default now(),
  check (ends_at is null or ends_at > starts_at)
);

create table if not exists public.player_roles (
  player_id uuid not null references public.profiles(id) on delete cascade,
  role text not null check (role in ('player', 'moderator', 'admin')),
  created_at timestamptz not null default now(),
  primary key (player_id, role)
);

create index if not exists wallet_transactions_player_created_idx
  on public.wallet_transactions(player_id, created_at desc);
create index if not exists player_reports_status_created_idx
  on public.player_reports(status, created_at desc);
create index if not exists player_bans_player_active_idx
  on public.player_bans(player_id, starts_at desc)
  where revoked_at is null;

create schema if not exists private;
revoke all on schema private from public, anon, authenticated;

create or replace function private.handle_new_auth_user()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
declare
  chosen_name text;
begin
  chosen_name := left(
    regexp_replace(
      coalesce(
        nullif(trim(new.raw_user_meta_data ->> 'display_name'), ''),
        nullif(split_part(coalesce(new.email, 'player'), '@', 1), ''),
        'player'
      ),
      '[^[:alnum:]_-]',
      '',
      'g'
    ),
    20
  );

  if char_length(chosen_name) < 3 then
    chosen_name := 'player_' || substr(new.id::text, 1, 6);
  end if;

  insert into public.profiles (id, display_name)
  values (new.id, chosen_name)
  on conflict (id) do nothing;

  insert into public.player_wallets (player_id)
  values (new.id)
  on conflict (player_id) do nothing;

  return new;
end;
$$;

revoke all on function private.handle_new_auth_user() from public, anon, authenticated;

drop trigger if exists on_auth_user_created_metro_life on auth.users;
create trigger on_auth_user_created_metro_life
  after insert on auth.users
  for each row execute procedure private.handle_new_auth_user();

alter table public.profiles enable row level security;
alter table public.player_wallets enable row level security;
alter table public.wallet_transactions enable row level security;
alter table public.player_reports enable row level security;
alter table public.player_bans enable row level security;
alter table public.player_roles enable row level security;

create policy "profiles_select_own"
  on public.profiles for select to authenticated
  using (auth.uid() = id);

create policy "wallets_select_own"
  on public.player_wallets for select to authenticated
  using (auth.uid() = player_id);

create policy "transactions_select_own"
  on public.wallet_transactions for select to authenticated
  using (auth.uid() = player_id);

create policy "reports_insert_own"
  on public.player_reports for insert to authenticated
  with check (auth.uid() = reporter_id);

create policy "reports_select_own"
  on public.player_reports for select to authenticated
  using (auth.uid() = reporter_id);

create policy "bans_select_own"
  on public.player_bans for select to authenticated
  using (auth.uid() = player_id);

-- No client write policies are created for profiles, wallets, transactions,
-- bans, or roles. These actions require a trusted backend with staff checks.
