-- =====================================================================
-- Ürün fotoğrafları (kullanıcı isteğiyle MVP'ye eklendi).
--
-- 1) items.photo_path: Storage'daki dosyanın yolu, ör.
--    "<couple_id>/<item_id>/<rastgele>.jpg". Boşsa ürünün fotoğrafı yoktur.
--    Fotoğraf değişince yeni bir dosya adı yazılır; böylece eşin telefonundaki
--    yerel önbellek eski dosyayı göstermeye devam etmez.
--    Yol her zaman çiftin kendi klasörüyle başlamalı (check kısıtı).
--
-- 2) "item-photos" kovası: özel (public değil), dosya başına en fazla 1 MB,
--    yalnızca JPEG. Uygulama yüklemeden önce fotoğrafı küçültür (~150-300 KB).
--
-- 3) storage.objects politikaları: kullanıcı yalnızca üyesi olduğu çiftin
--    klasöründeki (yolun ilk parçası = couple_id) dosyaları okur, yükler, siler.
--    Silme, değiştirilen / kaldırılan fotoğrafların 1 GB'lık ücretsiz kotayı
--    doldurmaması içindir; tablolardaki "silme yok" kuralı satırlar içindir.
--
-- Yetkiler: items için insert/update tablo düzeyinde verildiğinden
-- (20261211000000_initial_schema.sql) yeni sütun için ek grant gerekmez.
-- Uygulama: Services/PhotoService.cs yükler/indirir, ItemService sütunu eşitler.
-- =====================================================================

-- 1) Fotoğraf yolu
alter table public.items
    add column photo_path text;

alter table public.items
    add constraint items_photo_path_check
    check (photo_path is null or photo_path like couple_id::text || '/%');

-- 2) Kova
insert into storage.buckets (id, name, public, file_size_limit, allowed_mime_types)
values ('item-photos', 'item-photos', false, 1048576, array['image/jpeg']);

-- 3) Politikalar (yolun ilk klasörü çiftin id'si olmalı)
create policy item_photos_select on storage.objects for select to authenticated
    using (
        bucket_id = 'item-photos'
        and (storage.foldername(name))[1] in (select private.user_couple_ids()::text)
    );

create policy item_photos_insert on storage.objects for insert to authenticated
    with check (
        bucket_id = 'item-photos'
        and (storage.foldername(name))[1] in (select private.user_couple_ids()::text)
    );

create policy item_photos_delete on storage.objects for delete to authenticated
    using (
        bucket_id = 'item-photos'
        and (storage.foldername(name))[1] in (select private.user_couple_ids()::text)
    );
