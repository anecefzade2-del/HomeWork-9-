ANBAR İDARƏETMƏ SİSTEMİ
C# Windows Forms · .NET Framework 4.8 · Visual Studio

BAŞLATMA
1. Bütün ZIP fayllarını çıxarın.
2. Anbar qovluğundakı Anbar.sln faylını açın.
3. Visual Studio Installer-də ".NET desktop development" və .NET Framework 4.8
   Developer Pack / Targeting Pack quraşdırılmış olmalıdır.
   Visual Studio 2017 istifadə edilirsə, son 15.9 yeniləməsi tövsiyə olunur.
4. F5 və ya Ctrl+F5. Proqram maksimum ölçüdə açılır.
5. F11 ilə tam ekrana keçin; F11 və ya ESC ilə əvvəlki rejimə qayıdın.

DİZAYN
Solution Explorer → Form1.cs → sağ klik → View Designer (Shift+F7).
Form1.Designer.cs içində bütün elementlərin dizaynı InitializeComponent() metodundadır.
Elementin üzərinə iki dəfə klik edəndə müvafiq event bloku Form1.cs-də açılır.
Bütün interaktiv event metodları Azərbaycan dilində qısa kommentlərlə izah edilib.
Passiv başlıqlar və panellər üçün süni, boş event metodları yaradılmayıb.

MƏHSULLAR
- Məhsul əlavə et, kodu/adı/kateqoriyanı/rəfi/qiyməti və minimum stoku yenilə.
- 6 kateqoriya, kod/ad/rəf üzrə axtarış, kateqoriya və stok vəziyyətinə görə filtr.
- Yeni məhsulun ilkin stoku varsa, avtomatik mədaxil jurnalına düşür.
- Məhsulu silmək üçün stok sıfır olmalıdır. Silinən məhsulun tarixçəsi qorunur.
- Dörd canlı göstərici: məhsul çeşidi, ümumi stok, az/bitmiş stok, anbar dəyəri.
- Stok hesabatını CSV faylına çıxar.

STOK GİRİŞ / ÇIXIŞI
- Məhsul, mədaxil/məxaric, miqdar, sənəd tarixi, sənəd nömrəsi və qeyd.
- Cari qalıq və əməliyyatdan sonrakı qalıq avtomatik hesablanır.
- Stokdan artıq çıxış və 1 milyon ədəddən artıq stok bloklanır.
- Jurnalda sənəd tarixi və daxil edilmə ardıcıllığı saxlanılır. Son daxil edilənlər üstdədir.
- Jurnal filtri, axtarış, CSV ixracı, açılıb-bağlanan bildiriş paneli.
- Bildirişləri təmizləmək əməliyyat jurnalını silmir.

SAXLAMA
İlk açılışda 7 nümunə məhsul əlavə edilir. Sonrakı dəyişikliklər avtomatik
%LOCALAPPDATA%\AnbarStudio\anbar.xml faylına yazılır; əvvəlki XML-in .bak nüsxəsi qalır.
Məlumatlar proqramı bağladıqdan sonra da qalır. İnternet, SQL və NuGet tələb olunmur.
Bu tədris məqsədli, bir kompüterdə/bir nüsxədə işlədilən tətbiqdir.
XML oxunmasa, zədələnmiş faylın üzərinə yazılmır. CSV ixracla məlumatı saxlamaq olar.
CSV ixracı bütün məhsulları və bütün jurnal qeydlərini əhatə edir, aktiv filtrdən asılı deyil.

Önizləmə şəkilləri sxematikdir, Visual Studio-nun real ekran görüntüsü deyil.
