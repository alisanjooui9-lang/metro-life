-- METRO LIFE migration 004: starter vehicle catalog and player bootstrap.
-- Apply after migrations 001, 002 and 003.

insert into public.vehicle_catalog
  (id, display_name, vehicle_type, price_coin, asset_key, is_active)
values
  ('metro_sedan_01', 'Metro Sedan', 'car', 0, 'vehicles/metro_sedan_01', true),
  ('city_hatch_01', 'City Hatch', 'car', 4200, 'vehicles/city_hatch_01', true),
  ('urban_suv_01', 'Urban SUV', 'car', 12500, 'vehicles/urban_suv_01', true),
  ('street_motorcycle_01', 'Street 250', 'motorcycle', 3100, 'vehicles/street_motorcycle_01', true),
  ('delivery_van_01', 'Delivery Van', 'van', 8900, 'vehicles/delivery_van_01', true),
  ('city_bus_01', 'City Bus', 'bus', 45000, 'vehicles/city_bus_01', true)
on conflict (id) do update set
  display_name = excluded.display_name,
  vehicle_type = excluded.vehicle_type,
  price_coin = excluded.price_coin,
  asset_key = excluded.asset_key,
  is_active = excluded.is_active;

-- Every newly created profile gets an empty job record and an offline presence row.
create or replace function public.metro_life_initialize_player()
returns trigger
language plpgsql
security definer
set search_path = ''
as $$
begin
  insert into public.player_jobs(player_id)
  values (new.id)
  on conflict (player_id) do nothing;

  insert into public.player_presence(player_id, status)
  values (new.id, 'offline')
  on conflict (player_id) do nothing;

  return new;
end;
$$;

revoke all on function public.metro_life_initialize_player() from public, anon, authenticated;

drop trigger if exists metro_life_profile_initialize on public.profiles;
create trigger metro_life_profile_initialize
  after insert on public.profiles
  for each row execute function public.metro_life_initialize_player();

-- Backfill existing profiles safely.
insert into public.player_jobs(player_id)
select p.id from public.profiles p
on conflict (player_id) do nothing;

insert into public.player_presence(player_id, status)
select p.id, 'offline' from public.profiles p
on conflict (player_id) do nothing;

-- Keep the catalog read-only to clients; RLS from migration 003 remains active.
grant select on public.vehicle_catalog to authenticated;
revoke insert, update, delete, truncate, references, trigger
  on public.vehicle_catalog from anon, authenticated;
