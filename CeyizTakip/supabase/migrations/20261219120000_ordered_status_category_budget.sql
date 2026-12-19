-- =====================================================================
-- Yeni tasarım (Contemporary Heirloom) için üç küçük şema eki:
--
-- 1) items.status: 'ordered' ("Siparişte") eklenir.
--    Alınacak → Siparişte → Alındı. Siparişteki ürünün parası ayrılmış sayılır:
--    uygulama bütçede onu harcanana katar, tamamlanma yüzdesine katmaz.
--
-- 2) categories.budget: kategori başına ayrılan bütçe (TL, boş olabilir).
--    Bütçe ekranında "42.800 ₺ / 60.000 ₺" satırları için.
--
-- 3) items.bought_at: ürünün alındı olarak işaretlendiği an (UTC).
--    "Alındı • 8 Ekim" ve "Son harcamalar" için. Uygulama durumu değiştirirken yazar;
--    Alındı'dan çıkınca boşaltır. Var olan alınmış ürünler için updated_at ile doldurulur.
--
-- Yetkiler: categories ve items için insert/update tablo düzeyinde verildiğinden
-- (20261211000000_initial_schema.sql) yeni sütunlar için ek grant gerekmez.
-- RLS politikaları satır düzeyindedir, değişmez.
-- =====================================================================

-- 1) Siparişte durumu
alter table public.items drop constraint items_status_check;
alter table public.items
    add constraint items_status_check check (status in ('to_buy', 'ordered', 'bought'));

-- 2) Kategori bütçesi
alter table public.categories
    add column budget numeric(12,2) check (budget >= 0);

-- 3) Alınma tarihi
alter table public.items
    add column bought_at timestamptz;

update public.items
   set bought_at = updated_at
 where status = 'bought' and bought_at is null;
