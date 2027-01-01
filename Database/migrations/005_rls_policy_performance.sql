-- METRO LIFE migration 005: cache auth.uid() once per statement in RLS policies.
drop policy if exists "profiles_select_own" on public.profiles;
create policy "profiles_select_own" on public.profiles
  for select to authenticated using ((select auth.uid()) = id);

drop policy if exists "wallets_select_own" on public.player_wallets;
create policy "wallets_select_own" on public.player_wallets
  for select to authenticated using ((select auth.uid()) = player_id);

drop policy if exists "transactions_select_own" on public.wallet_transactions;
create policy "transactions_select_own" on public.wallet_transactions
  for select to authenticated using ((select auth.uid()) = player_id);

drop policy if exists "reports_insert_own" on public.player_reports;
create policy "reports_insert_own" on public.player_reports
  for insert to authenticated with check ((select auth.uid()) = reporter_id);

drop policy if exists "reports_select_own" on public.player_reports;
create policy "reports_select_own" on public.player_reports
  for select to authenticated using ((select auth.uid()) = reporter_id);

drop policy if exists "bans_select_own" on public.player_bans;
create policy "bans_select_own" on public.player_bans
  for select to authenticated using ((select auth.uid()) = player_id);
