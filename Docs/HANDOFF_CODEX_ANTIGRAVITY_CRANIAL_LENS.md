# Cranial Lens — Panduan kerja Codex dan Antigravity

Tanggal pemeriksaan proyek: 19 Desember 2026 (Asia/Jakarta).
Aturan pertandingan diperbarui: 20 Desember 2026 (Asia/Jakarta), berdasarkan konfirmasi pengguna dalam percakapan.

## 1. Acuan proyek

- Spesifikasi utama: `dokumentasi_alur_logika_game_ar_cranial_nerves.md` yang diberikan pengguna.
- Sumber Unity: `Assets.zip`, `Packages.zip`, dan `ProjectSettings.zip` yang dikirim bersama spesifikasi.
- Unity Editor: **6000.0.42f1**.
- Render pipeline: Universal RP **17.0.4**.
- UI: Unity UI/UGUI **2.0.0** dan TextMesh Pro; Input System **1.13.1**. Player Settings memakai `activeInputHandler: 2`.
- Figma: https://www.figma.com/design/9y0cMKXPSvWrCbwm0KjOgJ/UI-AR-Kedokteran?node-id=0-1
- Gunakan Markdown pengguna beserta konfirmasi terbaru pada bagian 2 sebagai acuan aturan. Konfirmasi percakapan terbaru mengesampingkan bagian Markdown awal yang berbeda. Jangan menganggap tautan prototipe Figma sebagai aturan pertandingan.

Pemeriksaan dilakukan secara statis terhadap isi ZIP, skrip, YAML scene, dan konfigurasi paket. Unity Editor, Play Mode, build, dan pembacaan marker di HP **belum dijalankan**.

## 2. Aturan yang sudah tertulis dan dikonfirmasi

1. Permainan edukasi fungsi 12 saraf kranial untuk dua pemain (PvP), menggunakan **satu HP bersama**. Sisa kartu fisik setiap pemain dimasukkan **manual melalui tombol + / −** pada aplikasi.
2. Home memiliki Play, Learn, dan About.
3. Play → Guidebook → input nama Player 1 dan Player 2 → panel Player (nama dan VS) → pilihan 6/12 kartu → fase permainan kartu sebelum sesi soal → AR Battle → hasil dan leaderboard. Panel Player dikonfirmasi pada percakapan lanjutan. Pilihan 6 atau 12 adalah **total kartu satu pertandingan**, bukan jumlah per pemain. Pembagian kartu fisik belum dirinci.
4. Learn menyediakan materi 12 saraf kranial.
5. Fase bermain kartu berlangsung **60 detik sebelum setiap pertanyaan**. Penjawab utama mendapat **120 detik**. Jika sisa kartu sama, tambah fase bermain kartu **15 detik**, kemudian perbarui jumlah secara manual. Jika masih sama, ulangi perpanjangan 15 detik sampai jumlah berbeda; jangan memilih penjawab secara acak atau bergantian sebagai pengganti aturan ini.
6. Pemain dengan sisa kartu lebih banyak mendapat hak menjawab pertama.
7. Pertanyaan mempunyai bobot poin berbeda. Jawaban benar memberi poin kepada pemain yang menjawab.
8. Jawaban utama gagal/tidak bisa dijawab → pertanyaan yang sama dilempar ke lawan. Lawan mendapat **timer baru 60 detik**, bukan 120 detik dan bukan sisa waktu penjawab utama.
9. Kedua pemain gagal → lanjut pertanyaan berikutnya dan perbarui state/timer.
10. Setelah jumlah kartu pertandingan selesai, tampilkan skor kedua pemain dan hasil pertandingan.
11. Leaderboard menyimpan nama dan skor secara lokal, menggunakan JSON atau PlayerPrefs.

### Ringkasan timer final

| Fase | Durasi | Pemicu |
| --- | --- | --- |
| Bermain kartu | 60 detik | Sebelum setiap pertanyaan |
| Perpanjangan bermain kartu | 15 detik per perpanjangan | Sisa kartu sama; ulangi sampai jumlah berbeda |
| Menjawab utama | 120 detik | Hak jawab diberikan kepada pemain dengan sisa kartu lebih banyak |
| Menjawab lemparan | 60 detik baru | Penjawab utama gagal dan soal dialihkan ke lawan |

Input manual jumlah sisa kartu adalah langkah konfirmasi; jangan menganggap aplikasi dapat membaca jumlah kartu di tangan secara otomatis. Penanganan perpanjangan ketika kedua pemain sama-sama tidak memiliki kartu belum ditentukan.

## 3. Keputusan yang masih diperlukan

Jangan menentukan sendiri hal-hal ini dan menyebutnya sebagai aturan final:

- Pembagian awal kartu fisik, mekanisme kartu berkurang, dan apakah kartu yang sama boleh dipindai kembali.
- Apakah hasil input jumlah sisa kartu perlu dikonfirmasi bersama sebelum memulai timer berikutnya.
- Perilaku jika kedua pemain sama-sama tidak memiliki kartu saat pemeriksaan sisa kartu, sehingga perpanjangan tidak dapat menghasilkan jumlah berbeda.
- Hubungan marker, saraf, pertanyaan, dan bobot poin; isi bank soal serta kunci jawabannya.
- Tampilan hasil jika skor akhir seri.
- Sistem AR yang akan dipakai dan target perangkat/build.
- Orientasi layar final; MainMenu dan Splash saat ini memakai acuan resolusi berbeda.
- Tenggat dan batas fitur yang wajib didemokan.

Jika keputusan belum tersedia, kerjakan hanya bagian yang tidak bergantung kepadanya. Demo tanpa kamera harus diberi label sebagai simulasi, bukan AR yang sudah berfungsi.

## 4. Temuan dari file Unity

| Bagian | Kondisi pada ZIP | Implikasi |
| --- | --- | --- |
| `Assets/Scenes/MainMenu.unity` | UI, guidebook, pengaturan, dan panel keluar sudah memiliki objek | Periksa dan gunakan kembali sebelum membuat UI baru |
| `Assets/Scenes/Splash.unity` | Memiliki UI dan `SplashScreen` | Dapat dilanjutkan setelah navigasi diperbaiki |
| `Assets/Scenes/ARStage.unity` | Hanya kamera dan directional light | Belum ada sistem AR maupun battle di scene ini |
| `Assets/Scenes/Result.unity` | Hanya kamera dan directional light | UI hasil belum tersusun di scene ini |
| `Assets/Scenes/StoryList.unity` | Hanya kamera dan directional light | Belum menjadi halaman belajar yang lengkap |
| `Assets/CN BoardGame.unity` | Scene tambahan dengan Canvas, tombol, dan SafeArea | Tentukan kegunaannya sebelum mengubah atau menghapus |
| Build Settings | Hanya `Assets/Scenes/Splash.unity` yang terdaftar | Scene tujuan navigasi belum terdaftar |
| `GameManager.cs` | Satu nama, satu skor, mode 5/10/15 kartu atau dua menit | Tidak sesuai PvP 6/12 kartu di Markdown |
| `SoloSetupManager.cs` | Mengatur mode solo 5/10/15 kartu | Jangan dipakai sebagai aturan battle terbaru |
| `QuestionTimer.cs` | Durasi default 15 detik | Belum sesuai spesifikasi 120 detik |
| `QuizUI.cs` | Jawaban langsung menutup soal dan maju | Belum ada giliran dua pemain dan lempar soal |
| `QuizUI.cs` | Mengakses `currentCard.bonusPoint` tanpa pemeriksaan null | Berpotensi gagal ketika kartu belum diberikan |
| `ResultScreen.cs` | Submit hanya mencetak log tentang server | Belum ada penyimpanan leaderboard pada metode itu |
| Paket/aset AR | Tidak ditemukan AR Foundation/ARCore atau Vuforia pada daftar paket dan isi Assets yang dikirim | Integrasi AR belum dapat dianggap tersedia |
| Model/marker | Tidak ditemukan model 3D, prefab AR, atau database marker pada ZIP | Kelengkapan di Figma belum berarti file runtime tersedia di Unity |

Scene-scene yang diperiksa belum memasang manager kuis/battle dari skrip lama. Keberadaan file C# tidak membuktikan scene sudah menjalankannya.

### Navigasi yang perlu diperbaiki

String scene berikut ada pada skrip, tetapi scene dengan nama tersebut tidak ditemukan di ZIP:

- `SplashScreen.cs` → `MainMenuScene` (scene tersedia bernama `MainMenu`).
- `MainMenuController.cs` → `GameModeScene`.
- `SoloSetupManager.cs` → `ARQuizScene`.
- `QuizUI.cs` → `ResultScene` (scene tersedia bernama `Result`).
- `TutorialController.cs` → `SoloSetupScene`.

Jangan hanya mengganti nama secara mekanis: tentukan terlebih dahulu halaman mana yang menggunakan panel dalam MainMenu dan mana yang membutuhkan scene terpisah.

### Temuan desain sebelumnya

Pada Figma yang dibaca dalam percakapan ini, tombol Play, Learn, About, musik, dan leaderboard di Home Utama seluruhnya menuju frame guidebook. Tujuan tersebut berbeda dari Markdown terbaru. Implementasikan navigasi sesuai fungsi tombol dalam Markdown.

## 5. Pembagian pengerjaan

Gunakan Codex untuk audit dependensi, logika pertandingan, penyimpanan data, skrip pembentuk scene, serta pemeriksaan kode. Gunakan Antigravity sesudah checkpoint Codex untuk menyusun atau meninjau UI dan menjalankan verifikasi yang didukung lingkungan lokalnya. Pembagian ini adalah alur kerja; kemampuan mengendalikan Unity Editor harus diperiksa di masing-masing lingkungan.

- Buka folder proyek yang sama yang berisi `Assets`, `Packages`, dan `ProjectSettings`; jangan membuat proyek baru dengan versi Unity berbeda tanpa kebutuhan yang jelas.
- Gunakan checkpoint Git atau salinan kerja sebelum perubahan besar.
- Kerjakan bergantian jika memakai satu folder. Hindari dua alat mengubah scene, prefab, atau skrip yang sama pada saat bersamaan.
- Pertahankan file `.meta` dan GUID aset lama.
- Bila bekerja pada branch/worktree terpisah, sepakati kepemilikan file dan gabungkan checkpoint sebelum penataan UI berikutnya.
- Jangan menghapus scene atau skrip lama sebelum referensinya diperiksa.
- Jangan memasukkan license key, token, atau konfigurasi rahasia ke laporan.

## 6. Tahapan dan batas selesai

### Tahap 1 — Proyek dapat dinavigasi

- Baca aturan lokal/AGENTS.md jika ada.
- Periksa scene, komponen, referensi, tombol, dan aset yang sudah tersedia.
- Perbaiki navigasi Splash → MainMenu.
- Sambungkan Home, Guidebook, input dua nama, pemilihan 6/12, Learn, About, dan halaman hasil sesuai struktur yang dipilih.
- Tambahkan scene yang benar-benar digunakan ke Build Settings.
- Gunakan halaman sementara yang jelas bila konten belum tersedia.
- Bentuk scene dan referensi melalui skrip Editor jika diperlukan; menu pembentuk proyek harus aman dijalankan ulang tanpa menggandakan objek atau menghapus pekerjaan pengguna.
- Selesai bila jalur menu dapat dijalankan, referensi penting terisi, dan pemeriksaan compile/Play Mode yang tersedia lulus. Laporkan pemeriksaan yang tidak bisa dijalankan.

### Tahap 2 — Pertandingan dua pemain

Gunakan keputusan final pada bagian 2. Isolasi bagian yang masih bergantung pada keputusan di bagian 3; jangan meminta ulang keputusan yang sudah dikonfirmasi.

- Pisahkan data dua pemain, sesi pertandingan, kartu, pertanyaan, serta state ronde.
- Buat state eksplisit untuk fase kartu 60 detik sebelum setiap pertanyaan, menunggu input manual sisa kartu, perpanjangan 15 detik berulang jika sama, giliran utama 120 detik, giliran lawan 60 detik baru, penyelesaian soal, dan hasil sesuai aturan final.
- Pemberian poin dan penyelesaian pertanyaan hanya boleh terjadi sekali meskipun tombol diklik berulang atau timeout bertepatan dengan klik.
- Lempar soal harus mempertahankan pertanyaan dan bobot yang sama.
- Dua kegagalan harus memajukan satu pertanyaan saja.
- Uji sisa kartu sama dan perpanjangan berulang, timeout pada masing-masing durasi, soal habis, ulang pertandingan, dan kembali ke Home. Bedakan seri jumlah kartu dari seri skor akhir yang aturannya masih perlu ditentukan.
- Jangan memakai data contoh sebagai bank soal tervalidasi.

### Tahap 3 — Aset Figma dan UI

- Inventaris ekspor yang sudah ada, lalu ambil aset yang benar-benar belum tersedia.
- Pisahkan elemen interaktif dari dekorasi. Jangan memakai satu screenshot halaman penuh sebagai pengganti seluruh UI interaktif.
- Tentukan orientasi layar; periksa Canvas Scaler dan Safe Area pada rasio perangkat sasaran.
- Pertahankan posisi, warna, proporsi, dan fungsi desain; jangan mengubah konsep visual tanpa arahan pengguna.

### Tahap 4 — AR kartu

- Pasang dan konfigurasi sistem AR yang telah diputuskan.
- Hubungkan ID marker dengan konten kartu/pertanyaan yang benar.
- Pastikan scan berulang tidak menggandakan skor atau memulai soal baru selama soal aktif.
- Definisikan perilaku saat tracking hilang atau kembali.
- Uji izin kamera, kartu nyata, dan perangkat sasaran. Uji simulasi Editor tidak menggantikan pengujian ini.

### Tahap 5 — Hasil dan leaderboard

- Tampilkan kedua nama, skor, dan hasil menang/kalah/seri sesuai keputusan final.
- Simpan skor lokal dan pastikan urutan konsisten.
- Satu hasil pertandingan tidak boleh tercatat berulang karena masuk kembali ke halaman hasil.
- Uji main ulang, kembali ke Home, dan persistence setelah aplikasi dibuka kembali.

## 7. Prompt awal untuk Codex

```text
Bertindak sebagai pengembang Unity C# untuk proyek Cranial Lens.
Baca AGENTS.md jika ada, dokumentasi_alur_logika_game_ar_cranial_nerves.md,
dan HANDOFF_CODEX_ANTIGRAVITY_CRANIAL_LENS.md sebelum mengubah file.

Proyek ini Unity 6000.0.42f1 dengan URP dan UGUI/TMP. Aturan terbaru:
PvP dua pemain dalam satu HP; sisa kartu diinput manual melalui tombol +/−;
6/12 kartu adalah total satu pertandingan; sebelum setiap soal bermain kartu
60 detik, lalu jika sisa kartu sama tambah 15 detik berulang sampai berbeda.
Pemain dengan sisa kartu lebih banyak menjawab dulu selama 120 detik.
Jika gagal, lawan mendapat soal yang sama dengan timer baru 60 detik.
Skrip lama masih solo. Jangan meminta ulang keputusan yang telah dikonfirmasi.

Mulai dengan Tahap 1 pada handoff. Audit kondisi lokal, lalu kerjakan bagian
navigasi dan penyusunan scene yang sudah jelas. Gunakan kembali aset dan UI
yang ada, pertahankan .meta/GUID, dan jangan menghapus pekerjaan pengguna.
Jika perlu, buat skrip Unity Editor untuk membentuk scene, komponen, dan
referensi secara otomatis melalui satu menu yang aman dijalankan ulang.
Jangan berhenti pada kumpulan skrip yang belum dihubungkan ke scene.

Jangan mengarang keputusan battle yang masih terbuka atau memasang sistem AR
sebelum pilihannya dipastikan. Kerjakan bagian independen sambil mencatat
keputusan yang dibutuhkan. Jangan klaim AR atau build berhasil bila belum diuji.

Periksa akses Unity Editor/CLI. Bila tersedia, jalankan pemeriksaan compile
dan Play Mode yang relevan. Bila tidak, laporkan pemeriksaan statis yang
dilakukan dan langkah Editor yang masih harus dijalankan pengguna.

Akhiri dengan daftar perubahan, hasil verifikasi yang benar-benar dijalankan,
dan checkpoint yang siap dilanjutkan Antigravity. Jangan mencetak token/keys.
```

## 8. Prompt lanjutan untuk Antigravity

```text
Lanjutkan proyek Cranial Lens dari checkpoint terbaru Codex.
Baca AGENTS.md jika ada, Markdown aturan permainan, konfirmasi terbaru pada
bagian 2 handoff ini, dan diff perubahan Codex. Periksa kemampuan lingkungan untuk membaca Figma serta
menjalankan Unity Editor; jangan menganggap akses tersebut tersedia.

Fokus pada penataan dan penyambungan UI sesuai Figma, memakai scene, komponen,
dan API logika yang sudah tersedia. Kerjakan satu checkpoint pada satu waktu.
Gunakan kembali aset yang cocok. Elemen tombol/input harus tetap menjadi
elemen UI interaktif. Jangan mengganti seluruh halaman dengan screenshot.

Jangan mengubah aturan battle, skema data, .meta/GUID, atau paket AR tanpa
alasan dan pencatatan yang jelas. Jangan mengedit proyek bersamaan dengan
Codex pada file yang sama.

Periksa referensi tombol dan komponen, arah navigasi, Canvas Scaler,
Safe Area, orientasi layar final, serta tampilan pada perangkat sasaran.
Jalankan compile/Play Mode bila lingkungannya mendukung. Pisahkan laporan
uji Editor, simulasi marker, build, dan pengujian kamera pada HP nyata.

Akhiri dengan checkpoint perubahan dan daftar hal yang masih memerlukan
aset, keputusan pengguna, atau pengujian perangkat.
```

## 9. Catatan serah terima berikutnya

Isi setelah setiap tahap:

- Checkpoint/commit:
- File yang berubah:
- Aturan baru yang telah dikonfirmasi:
- Scene awal untuk dibuka:
- Menu Editor yang perlu dijalankan (jika ada):
- Pemeriksaan yang dijalankan dan hasilnya:
- Hal yang belum diuji:
- Aset/keputusan yang masih dibutuhkan:

Dokumen ini adalah audit dan panduan kerja. Belum ada perubahan pada kode,
scene, konfigurasi, maupun isi ZIP sumber dalam pemeriksaan ini.
