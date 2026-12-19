# Perapian UI — MainMenu dipakai kembali

## Alur Player dan pembaruan satu klik (revisi UI 6)

Alur terbaru yang dikonfirmasi pengguna:

**Home → Guidebook → Nama Player 1 → Nama Player 2 → Player (dua nama + VS) → pilihan 6/12 kartu → Permainan kartu sebelum sesi soal.**

- Next setelah nama kedua kini membuka panel Player, bukan langsung pilihan kartu. Player menampilkan nama yang benar-benar dimasukkan; Next menuju pilihan kartu. Back pada pilihan kartu kembali ke Player.
- Pilihan 6 Card / 12 Card disusun **vertikal** dengan aset lokal yang tersedia, mengikuti frame Figma. Pilihan tetap total satu pertandingan, bukan jumlah per pemain.
- Halaman Permainan mengikuti struktur HUD dua pemain, VS, area AR, ilustrasi tumpukan kartu, dan panel status bawah. Area AR masih placeholder; tidak mengaktifkan kamera atau mengklaim scanning sudah berfungsi. Ikon AR belum berhasil diperoleh sebagai ekspor aset transparan yang dapat digunakan.
- Next dari pilihan kartu memulai **fase kartu 60 detik**. Tombol +/- baru aktif setelah waktu habis. Input sisa kartu dimulai dari “belum diisi”, bukan pembagian kartu otomatis.
- Setelah kedua jumlah dikonfirmasi: sama dan positif → perpanjangan **15 detik**, lalu wajib memasukkan ulang jumlah; ini dapat berulang. Berbeda → penjawab utama ditandai berdasarkan sisa kartu lebih banyak. Dua jumlah nol → status aturan belum ditentukan, tanpa mengarang penjawab/hasil.
- Tidak ada soal contoh, penilaian, atau timer jawab yang dipaksakan. Setelah fase kartu, status menunggu integrasi bank soal. Timer jawab utama 120 detik belum berjalan sebelum soal tersedia. Hasil masih tombol pratinjau, tidak menyimpan skor fiktif.

### Cara menerapkan pembaruan di Unity

1. Kembali ke Unity dan tunggu proses import/compile skrip selesai.
2. Pada **bar menu utama**, sejajar File/Edit/Assets/Window, klik **Cranial Lens → Terapkan Semua Pembaruan**.
3. Simpan scene bila Unity meminta. Menu akan membuka MainMenu, menjalankan migrasi yang belum terpasang, mengisi komponen/referensi/tombol, memperbarui Build Settings, memvalidasi, dan menyimpan scene.
4. Tekan Play untuk mencoba. Tidak perlu memasang komponen atau referensi satu per satu.

Menu aman dijalankan ulang dan tidak membangun ulang panel yang sudah disetujui. Menu dinonaktifkan saat Play Mode/compile. Sebelum migrasi revisi, installer membuat cadangan scene dalam `Docs/Backups` tanpa mengganti `.meta` atau GUID. Cadangan checkpoint ini: [MainMenu sebelum alur Player](./Backups/MainMenu-before-player-flow.unity.txt).

Untuk pengembang berikutnya: tambahkan migrasi layout yang idempotent dan naikkan `LatestUiRevision` pada [CranialProjectUpdater](../Assets/Editor/CranialProjectUpdater.cs). Tombol menu yang sama akan menjalankan migrasi baru; jangan menghapus/rebuild seluruh scene atau memaksa migrasi yang sama menimpa edit pengguna setiap kali menu ditekan.

### Acuan dan verifikasi

- Figma MCP tetap terkena rate limit; akun berhasil diverifikasi. **Browser Figma kini dapat diakses**. Frame Player (`286:439`), pilihan kartu (`286:733`) dan Permainan (`286:866`) sudah diperiksa langsung melalui browser. Snapshot editor hanya referensi, tidak dipakai sebagai UI runtime. Pengaturan ekspor ikon yang sempat ditambahkan dikembalikan setelah percobaan ekspor.
- Unity 6000.0.42f1 pada salinan validasi: compile, render, dan Play Mode smoke check lulus. Menu satu klik dijalankan dua kali tanpa duplikasi. Uji mencakup urutan halaman, Back, 6/12 total, fase 60 detik, dua perpanjangan 15 detik berulang, input nol-nol, serta penentuan penjawab utama tanpa membuka kuis palsu.
- Preview terbaru: [Player](./UIReview/03c-Player.png), [pilihan kartu](./UIReview/04-Cards.png), [Permainan sebelum soal](./UIReview/05-Gameplay.png). Home, Guidebook, isi nama, dan Learn tidak ditata ulang pada revisi ini.
- Belum diuji: kamera/marker, build perangkat, input sentuh/keyboard HP, bank soal, serta pertandingan/penilaian lengkap. Font Nunito/Piedra dan kelengkapan materi Learn masih menjadi pekerjaan terpisah.

## Pembaruan Learn dan Isi Nama

Home dan Guidebook yang sudah disetujui tidak ditata ulang. Perubahan terbaru hanya pada Learn dan Names:

- **Learn → galeri empat kartu per halaman**, tiga halaman untuk 12 saraf. Halaman pertama mengikuti urutan contoh: Optikus, Okulomotorius, Vagus, Fasialis. Klik kartu untuk membuka detail yang lebih besar; Back kembali ke Home. Tombol halaman berhenti di halaman pertama/terakhir, tidak memutar ulang empat kartu yang sama.
- Katalog dipisahkan ke [CranialLearningCatalog.json](../Assets/Data/CranialLearningCatalog.json). `nerveNumber` adalah nomor saraf anatomis; badge 01–12 pada kartu adalah urutan galeri desain, bukan nomor saraf anatomis. Urutan delapan slot lanjutan masih sementara, menunggu sumber Figma.
- **Isi Nama** kini memakai bingkai biru–krem, judul besar, satu field putih di tengah, tombol tutup merah, serta Next seperti referensi pengguna. Untuk tetap memenuhi aturan dua pemain, field Player 1 dan Player 2 ditampilkan **bergantian**. Next pertama memvalidasi Player 1, Next kedua memvalidasi Player 2 lalu menuju panel Player. Back dari Player 2 mengembalikan Player 1 tanpa kehilangan teks; tombol tutup kembali ke Home.
- Semua elemen berupa UGUI/TMP, bukan screenshot halaman. Bentuk rounded panel digambar melalui mesh UGUI. Field/input, tombol kartu, pagination, dan detail memiliki komponen dan referensi Unity nyata.
- Objek dekorasi panel versi lama dipertahankan dalam grup Archive yang nonaktif. Field nama dan tombol lama digunakan kembali. Cadangan tambahan: [sebelum perubahan Learn/Names](./Backups/MainMenu-before-learn-names.unity.txt).
- Installer meng-upgrade scene satu kali (revisi UI 4); menjalankannya kembali tidak menambah galeri/panel duplikat. Menu: `Cranial Lens > Tahap 1 > Update Learn and Name Panels` atau `Build or Open Navigation`.

**Kelengkapan materi: 4 dari 12**, bukan 12 materi lengkap. Figma MCP masih menolak pembacaan karena limit; pemeriksaan akun berhasil. Browser alternatif meminta login. Screenshot grid 12 kartu yang diberikan tidak cukup tajam untuk menyalin seluruh teks dengan akurat. Delapan entri sisanya memiliki nama saraf dan status **belum tersinkron**, tanpa ilustrasi/fungsi rekaan. Empat deskripsi yang tersedia ditranskripsi dari sumber desain yang sebelumnya terbaca; belum merupakan review medis. Penanda sudut/QR visual pada kartu juga belum tersedia sebagai aset yang bisa digunakan, sehingga tidak ditiru sebagai marker AR.

Preview terbaru: [Learn](./UIReview/09-Learn.png), [detail kartu](./UIReview/10-Learn-Detail.png), [slot belum tersinkron](./UIReview/11-Learn-Pending.png), [nama Player 1](./UIReview/03-Names.png), [nama Player 2](./UIReview/03b-Names-Player2.png).

Verifikasi Unity 6000.0.42f1 pada salinan proyek: compile dan smoke check Play Mode lulus. Uji mencakup nama pertama/kedua kosong, Back antar-input, kedua mode kartu, tiga halaman galeri/12 ID saraf unik, buka/tutup detail, dan navigasi Splash → MainMenu. Render terbaru telah diperiksa; renderer bingkai dan wrapping teks kartu diperbaiki. Uji touch/keyboard perangkat dan seluruh konten 12 kartu masih belum selesai.

## Scene utama

Alur aplikasi sekarang **Splash → MainMenu**. Buka [MainMenu](../Assets/Scenes/MainMenu.unity), bukan scene pratinjau terpisah. `CranialLensNavigation` tetap disimpan sebagai referensi awal, tetapi dinonaktifkan dari Build Settings. Tidak ada scene atau GUID lama yang dihapus.

Seluruh 44 GameObject dari MainMenu sebelum integrasi dipertahankan beserta local file ID-nya. Beberapa nama dan parent berubah untuk merapikan hierarki:

```text
Canvas
├── Background                 ← sprite langit/dekorasi milik menu lama
└── Safe Area
    └── Design 1920x1080
        ├── Home               ← MainPanel lama, bukan pengganti baru
        │   ├── Title          ← JudulCranial
        │   ├── Brain          ← ImageOtak
        │   ├── Play           ← Mulai
        │   ├── Learn          ← Setting
        │   ├── About          ← Exit
        │   ├── Music / Leaderboard  ← ikon lama
        │   └── Settings / Exit     ← akses terpisah
        ├── Guidebook          ← PanelGuideBook beserta frame/title/arrows lama
        ├── Names / Cards / Learn / About
        ├── Gameplay / Result / Leaderboard
        └── Overlays
            ├── Settings       ← SettingPanel dan dua slider lama
            └── Exit Confirmation ← ExitPanel dan tombol lama
```

MainPanel lama sebelumnya sekaligus menyimpan background dan tiga tombol. Spritenya dipakai pada layer Background terpisah agar dekorasi tetap terlihat di seluruh halaman. Komponen Image asli tetap disimpan tetapi dinonaktifkan; objek lama tidak dihapus. Tidak ada screenshot halaman penuh yang dijadikan UI interaktif.

## Interaksi

- PLAY → Guidebook → dua nama → Player → 6/12 kartu → Permainan kartu sebelum soal; Result masih pratinjau.
- LEARN, ABOUT, leaderboard, serta navigasi kembali/main ulang tetap berfungsi.
- Settings dan konfirmasi Exit kembali dipakai. Dua slider terhubung ke volume AudioSource yang disiapkan; preferensi disimpan lokal. Klip musik/SFX belum diberikan, sehingga tidak ada klaim audio sudah terdengar.
- Input nama menggunakan dekorasi field putih yang sudah tersedia, dengan TMP_InputField nyata di atasnya.
- Tombol dan slider memakai persistent UnityEvent, bukan area klik pada gambar halaman.
- Gameplay/Result masih berlabel simulasi navigasi. Aturan battle/AR tidak ditambahkan atau diubah pada pekerjaan UI ini.

## Menjalankan dan mengedit

1. Bila Unity menampilkan konfirmasi perubahan scene dari disk, muat ulang versi disk setelah memastikan tidak ada edit baru yang belum disimpan.
2. Buka MainMenu lalu Play; atau mulai dari Splash.
3. Menu `Cranial Lens > Tahap 1 > Build or Open Navigation` sekarang membuka/mengintegrasikan MainMenu. Alias yang eksplisit: `Use Existing MainMenu`.
4. Installer hanya mengintegrasikan sekali. Pemanggilan berikutnya membuka dan memvalidasi scene, tanpa menggandakan panel atau menata ulang edit UI lanjutan.
5. Menu `Run Play Mode Smoke Check` menguji navigasi serta Settings/Exit. Saat dijalankan batch, pengujian dimulai dari Splash.
6. `Capture UI Preview` merender komponen UI untuk peninjauan ke `Docs/UIReview`. Hasilnya hanya dokumentasi, bukan aset runtime.

Cadangan sebelum integrasi: [MainMenu-before-integration.unity.txt](./Backups/MainMenu-before-integration.unity.txt). Untuk pemulihan, salin isinya ke MainMenu saat scene tidak sedang diedit; pertahankan `.meta` scene saat ini.

## Batas Figma dan kelengkapan

Percobaan membaca revisi node `314:332` dan interaksi prototype terbaru ditolak karena batas pemakaian Figma MCP. Pemeriksaan akun berhasil; ini bukan kegagalan login. Revisi prototype terbaru **belum terverifikasi**. Penataan memakai screenshot pengguna, aset proyek, design context yang sebelumnya berhasil dibaca, serta aturan Markdown.

Belum lengkap: font Figma Nunito/Piedra, delapan materi saraf tervalidasi, klip musik/SFX, konten resmi About, dan detail visual tambahan yang belum bisa diperiksa di Figma. Hal ini tidak digantikan dengan konten tebakan. Orientasi prototipe tetap landscape mengikuti menu pengguna dan frame 1920×1080; orientasi perangkat final belum dikonfirmasi.

## Verifikasi

- Unity 6000.0.42f1: compile runtime/Editor dan smoke check Play Mode lulus pada salinan validasi. Pengujian terakhir dimulai dari Splash, menunggu transisi ke MainMenu, lalu menjalankan kedua pilihan kartu, validasi nama, navigasi, slider Settings, dan pembatalan Exit.
- Installer dijalankan kembali tanpa menggandakan objek. Log: `CRANIAL_MAINMENU_ALREADY_INTEGRATED`, `CRANIAL_STAGE1_REFERENCES_OK`, `CRANIAL_UI_CAPTURE_OK`, `CRANIAL_STAGE1_PLAY_SMOKE_OK`.
- Delapan render UI aktual diperiksa: [Home](./UIReview/01-Home.png), [Guidebook](./UIReview/02-Guidebook.png), [Names](./UIReview/03-Names.png), [Cards](./UIReview/04-Cards.png), [Gameplay](./UIReview/05-Gameplay.png), [Result](./UIReview/06-Result.png), [Settings](./UIReview/07-Settings.png), dan [Exit](./UIReview/08-Exit.png). Perbaikan hasil review: kontras Settings dan backdrop pemblokir klik ke menu belakang popup. Ini review visual terhadap data desain yang tersedia, bukan sertifikasi pixel-perfect terhadap revisi Figma yang belum terbaca.
- Seluruh 44 GameObject asli masih ada dengan local file ID yang sama. GUID MainMenu tidak berubah. Scene akhir identik dengan salinan yang diuji; cadangan sebelum perubahan disimpan di folder Backups.
- Diagnostics VS Code untuk skrip yang diperbarui tidak melaporkan error. Ada warning API deprecated pada CardObject/paket lama; tidak diubah sebagai bagian penataan UI.
- Validasi memakai **salinan paket lokal terpisah**, tidak menulis paket cache proyek utama. Manifest/paket proyek utama tidak diubah.
- Belum diuji: input touch/keyboard HP, rasio/orientasi perangkat final, build perangkat, dan kamera AR. Tahap battle belum diimplementasikan. Perubahan ini merupakan checkpoint lokal, belum di-commit.
