---
name: yeni-migration
description: >-
  Çeyiz Takip'te Supabase veritabanına değişiklik yazma ve uygulama adımları:
  yeni tablo, sütun, indeks, RLS politikası, grant, RPC / SQL fonksiyonu, trigger.
  Use when: "migration", "şema değişikliği", "yeni tablo", "sütun ekle", "RLS",
  "policy", "rpc", "sql fonksiyonu", "join_couple", "create_couple", "complete_setup",
  "apply_migration", "veritabanı". Önce supabase ve supabase-postgres-best-practices
  skill'leriyle birlikte kullan. Do not use for: yalnızca C# tarafında Supabase
  istemcisi kullanımı (sorgu, Realtime abonesi) — SQL değişmiyorsa gerekmez.
---

# Yeni migration (Çeyiz Takip)

Bu skill, projenin Supabase kurallarını (CLAUDE.md §5, §6, §11.1) tek bir iş akışına çevirir.
Genel Supabase/Postgres bilgisi için `supabase` ve `supabase-postgres-best-practices`
skill'lerini de yükle; burada yalnızca bu projeye özgü kurallar var.

## 1. Önce bak

- Mevcut şemayı oku: `CeyizTakip/supabase/migrations/*.sql` (sırayla). Özellikle
  `20261211000000_initial_schema.sql` içindeki `private.user_couple_ids()`, politikalar ve
  `grant` blokları örnek kalıptır.
- Canlı durum depodan farklı olabilir: Supabase MCP `list_tables` ve `list_migrations` ile
  karşılaştır. Proje ref'i hafızadaki `supabase-projesi` notunda.
- **Ücret:** Proje Free pakettedir. Branch açma, compute yükseltme, ücretli eklenti yok.
  Ücret doğurabilecek bir araç (`create_branch`, `create_project` …) çağırma.

## 2. Dosya

- Yol: `CeyizTakip/supabase/migrations/YYYYMMDDHHMMSS_kisa_ad.sql` (UTC zaman damgası,
  snake_case, İngilizce ad; ör. `20261213090000_leave_couple.sql`).
- Zaman damgası mevcut son dosyadan büyük olmalı.
- Dosyanın başına `-- ===` çerçeveli Türkçe açıklama yaz: ne yapar, neden, uygulama nereden çağırır.
  SQL içi yorumlar da Türkçe olabilir; tablo/sütun/fonksiyon adları İngilizce.

## 3. Kontrol listesi (her madde zorunlu)

**Tablolar**
- [ ] `alter table ... enable row level security;`
- [ ] Çifte ait tablolarda `couple_id uuid not null references public.couples(id)`.
- [ ] Para: `numeric(12,2)`; asla `real` / `double precision`.
- [ ] Tarih/saat: `timestamptz` (UTC); yalnızca gün ise `date`.
- [ ] Eşitlenen tablolarda `updated_at` + `before update` trigger'ı ile `public.set_updated_at()` ve `deleted_at` (yumuşak silme).
- [ ] **Her yabancı anahtar sütununa indeks** (`create index <tablo>_<sütun>_idx ...`).
- [ ] Sıralı okunan alanlar için bileşik indeks (ör. `(couple_id, updated_at)`).

**Politikalar**
- [ ] Her işlem için ayrı politika, `to authenticated`.
- [ ] Çift filtresi tam olarak bu kalıpla:
      `couple_id in (select private.user_couple_ids())`
- [ ] `auth.uid()` her zaman `(select auth.uid())` içinde.
- [ ] `update` politikalarında hem `using` hem `with check`.
- [ ] `delete` politikası **yok** (yumuşak silme).

**Yetkiler**
- [ ] Yetkiler açıkça: `grant select, insert, update ... to authenticated;`
      Güncellenebilir sütunları sınırlamak gerekiyorsa `grant update (sütun1, sütun2)`.
- [ ] `anon`'a hiçbir tablo/fonksiyon yetkisi yok; `DELETE` yetkisi yok.

**Fonksiyonlar**
- [ ] Uygulamanın çağırmadığı yardımcılar ve `security definer` fonksiyonlar → `private` şeması.
- [ ] Uygulamanın RPC ile çağırdığı fonksiyonlar → `public`, başında
      `if (select auth.uid()) is null then raise exception ... using errcode = '28000'; end if;`
- [ ] RLS yetiyorsa `security invoker` tercih et; `security definer` yalnızca gerçekten gerekirse
      (ör. davet koduyla başka çifte katılma) ve o zaman fonksiyon içinde yetki/üye sayısı kontrolü yap.
- [ ] Her fonksiyonda `set search_path = ''` ve tam nitelikli adlar (`public.items`).
- [ ] `revoke execute on function ... from public, anon;` + `grant execute ... to authenticated;`
- [ ] Hata mesajları Türkçe ve kullanıcıya gösterilebilir olmalı: `ErrorMessages.cs`,
      `errcode` `P0001` (iş kuralı), `P0002` (bulunamadı) veya `28000` (giriş yok) olan
      hataların mesajını **olduğu gibi ekranda gösterir**. Başka bir kod kullanırsan kullanıcı
      genel hata mesajını görür.

**Kurallar**
- [ ] Bir çiftin en fazla 2 üyesi olur; üye ekleyen her yolda kontrol et.
- [ ] Var olan migration dosyalarını **değiştirme**; düzeltme yeni migration ile yapılır.

## 4. Uygula ve doğrula

1. SQL'i kullanıcıya kısaca (Türkçe, 2-3 cümle) özetle; canlı veritabanına uygulamadan önce onay al.
2. Supabase MCP `apply_migration` ile uygula. `name` = dosya adının zaman damgasız kısmı
   (ör. `leave_couple`), `query` = dosyanın içeriği. Depodaki dosya ile uygulanan SQL aynı olmalı.
3. `get_advisors` (type: `security`, sonra `performance`) çalıştır; yeni uyarı varsa düzelt
   (yeni migration ile).
4. RPC eklendiyse ilgili C# servisini (`Services/*Service.cs`) ve gerekiyorsa
   `Data/Remote/*Record.cs` modelini güncelle; Supabase C# kütüphanesi `System.Text.Json` kullanır.
5. `dotnet build` ve `dotnet test CeyizTakip/tests/CeyizTakip.Core.Tests` geçmeli.
