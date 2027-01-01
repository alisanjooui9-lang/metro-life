-- METRO LIFE: connected city gameplay foundation.
-- Apply after 001_initial_schema.sql and 002_chat_foundation.sql.
-- All authoritative mutations belong to a trusted game backend; Unity receives read-only access.

create table if not exists public.job_definitions (
  id text primary key check (id ~ '^[a-z0-9_-]{2,40}$'),
  display_name text not null check (char_length(display_name) between 2 and 60),
  description text not null default '',
  is_active boolean not null default true,
  created_at timestamptz not null default now()
);

create table if not exists public.player_jobs (
  player_id uuid primary key references public.profiles(id) on delete cascade,
  job_id text references public.job_definitions(id),
  job_level integer not null default 1 check (job_level between 1 and 100),
  experience bigint not null default 0 check (experience >= 0),
  hired_at timestamptz,
  updated_at timestamptz not null default now()
);

create table if not exists public.vehicle_catalog (
  id text primary key check (id ~ '^[a-z0-9_-]{2,48}$'),
  display_name text not null check (char_length(display_name) between 2 and 80),
  vehicle_type text not null check (vehicle_type in ('car','motorcycle','van','bus')),
  price_coin bigint not null check (price_coin >= 0),
  asset_key text not null,
  is_active boolean not null default true,
  created_at timestamptz not null default now()
);

create table if not exists public.player_vehicles (
  id uuid primary key default gen_random_uuid(),
  owner_id uuid not null references public.profiles(id) on delete cascade,
  catalog_id text not null references public.vehicle_catalog(id),
  nickname text,
  paint_code text not null default '#FFFFFF' check (paint_code ~ '^#[0-9A-Fa-f]{6}$'),
  condition smallint not null default 100 check (condition between 0 and 100),
  fuel smallint not null default 100 check (fuel between 0 and 100),
  is_parked boolean not null default true,
  purchased_at timestamptz not null default now()
);

create index if not exists player_vehicles_owner_idx on public.player_vehicles(owner_id, purchased_at desc);

create table if not exists public.player_phone_contacts (
  owner_id uuid not null references public.profiles(id) on delete cascade,
  contact_id uuid not null references public.profiles(id) on delete cascade,
  alias text check (alias is null or char_length(alias) between 1 and 32),
  created_at timestamptz not null default now(),
  primary key (owner_id, contact_id),
  check (owner_id <> contact_id)
);

create table if not exists public.phone_messages (
  id uuid primary key default gen_random_uuid(),
  sender_id uuid not null references public.profiles(id) on delete cascade,
  recipient_id uuid not null references public.profiles(id) on delete cascade,
  body text not null check (char_length(body) between 1 and 1000),
  created_at timestamptz not null default now(),
  read_at timestamptz,
  check (sender_id <> recipient_id)
);

create index if not exists phone_messages_inbox_idx on public.phone_messages(recipient_id, created_at desc);
create index if not exists phone_messages_outbox_idx on public.phone_messages(sender_id, created_at desc);

create table if not exists public.player_properties (
  id uuid primary key default gen_random_uuid(),
  owner_id uuid not null references public.profiles(id) on delete cascade,
  property_key text not null,
  display_name text not null,
  purchased_at timestamptz not null default now(),
  unique(owner_id, property_key)
);

create table if not exists public.player_presence (
  player_id uuid primary key references public.profiles(id) on delete cascade,
  status text not null default 'offline' check (status in ('online','away','offline')),
  last_seen_at timestamptz not null default now()
);

alter table public.job_definitions enable row level security;
alter table public.player_jobs enable row level security;
alter table public.vehicle_catalog enable row level security;
alter table public.player_vehicles enable row level security;
alter table public.player_phone_contacts enable row level security;
alter table public.phone_messages enable row level security;
alter table public.player_properties enable row level security;
alter table public.player_presence enable row level security;

drop policy if exists "job_definitions_read_active" on public.job_definitions;
create policy "job_definitions_read_active" on public.job_definitions
 for select to authenticated using (is_active);

drop policy if exists "player_jobs_read_own" on public.player_jobs;
create policy "player_jobs_read_own" on public.player_jobs
 for select to authenticated using (player_id = (select auth.uid()));

drop policy if exists "vehicle_catalog_read_active" on public.vehicle_catalog;
create policy "vehicle_catalog_read_active" on public.vehicle_catalog
 for select to authenticated using (is_active);

drop policy if exists "player_vehicles_read_own" on public.player_vehicles;
create policy "player_vehicles_read_own" on public.player_vehicles
 for select to authenticated using (owner_id = (select auth.uid()));

drop policy if exists "contacts_read_own" on public.player_phone_contacts;
create policy "contacts_read_own" on public.player_phone_contacts
 for select to authenticated using (owner_id = (select auth.uid()));

drop policy if exists "phone_messages_read_participant" on public.phone_messages;
create policy "phone_messages_read_participant" on public.phone_messages
 for select to authenticated using (
   sender_id = (select auth.uid()) or recipient_id = (select auth.uid())
 );

drop policy if exists "properties_read_own" on public.player_properties;
create policy "properties_read_own" on public.player_properties
 for select to authenticated using (owner_id = (select auth.uid()));

drop policy if exists "presence_read_authenticated" on public.player_presence;
create policy "presence_read_authenticated" on public.player_presence
 for select to authenticated using (true);

-- Intentionally no client insert/update/delete policies on jobs, vehicles,
-- phone messages, properties, wallets, or presence. A trusted backend must
-- validate ownership, bans, proximity, mission completion, prices and rewards.

insert into public.job_definitions(id, display_name, description) values
 ('taxi','راننده تاکسی','جابجایی مسافران در شهر'),
 ('delivery','پیک شهری','تحویل سفارش‌ها'),
 ('mechanic','مکانیک','سرویس و تعمیر خودرو'),
 ('bus_driver','راننده اتوبوس','حمل‌ونقل عمومی'),
 ('shopkeeper','فروشنده','مدیریت فروشگاه')
on conflict (id) do update set display_name = excluded.display_name, description = excluded.description;


-- Explicit Data API privileges; RLS still limits which rows are visible.
grant select on public.job_definitions, public.player_jobs,
  public.vehicle_catalog, public.player_vehicles,
  public.player_phone_contacts, public.phone_messages,
  public.player_properties, public.player_presence to authenticated;
revoke insert, update, delete, truncate, references, trigger
  on public.job_definitions, public.player_jobs,
  public.vehicle_catalog, public.player_vehicles,
  public.player_phone_contacts, public.phone_messages,
  public.player_properties, public.player_presence
  from anon, authenticated;
