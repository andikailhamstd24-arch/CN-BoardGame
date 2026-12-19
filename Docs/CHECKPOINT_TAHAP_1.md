# Checkpoint Cranial Lens — Tahap 1

> **Pembaruan:** Menu buatan pengguna kini dipakai kembali sebagai scene utama. Lihat [perapian MainMenu](./UI_MAINMENU_INTEGRATION.md). Catatan di bawah merupakan checkpoint awal sebelum integrasi tersebut.

## Lingkup dan aturan

Mengikuti [handoff](./HANDOFF_CODEX_ANTIGRAVITY_CRANIAL_LENS.md), terutama bagian 2 dan 7. Dua pemain, satu HP; 6/12 berarti total pertandingan. Tahap ini tidak menjalankan aturan battle lama yang masih solo. Timer battle 60/15/120/60 detik tidak diubah atau disimulasikan sebagai pertandingan selesai.

## Struktur

- Scene baru: `Assets/Scenes/CranialLensNavigation.unity`. Satu scene berisi panel Home, Guidebook, Names, Cards, Learn, About, Gameplay, Result, Leaderboard. Data nama dan pilihan kartu tetap pada controller selama perpindahan panel.
- Splash menuju scene baru. Scene MainMenu, ARStage, StoryList, Result dan CN BoardGame lama tidak dihapus atau ditimpa. Perubahan MainMenu serta font TMP yang sudah ada sebelum pengerjaan dipertahankan.
- Scene terpisah dipilih untuk menghindari penimpaan pekerjaan UI pengguna yang belum di-commit. Skrip solo lama tidak dipasang pada jalur baru. API `GameManager` lama dipertahankan agar referensi lama tidak rusak; Tahap 2 perlu menggantinya dengan model sesi PvP.
- Seluruh tombol berupa `Button` dengan persistent UnityEvent; input berupa TMP_InputField, maksimum 24 karakter, wajib dua nama non-kosong. Nama sama tidak dilarang karena belum ada aturan keunikan nama.
- Pilihan kartu wajib sebelum Next. Main ulang mempertahankan nama dan mengosongkan pilihan kartu. Home tidak menyimpan hasil palsu.
- Gameplay dan Result diberi label pratinjau/simulasi. Tombol +/- hanya mencoba input manual, tidak menentukan giliran/skor/timer. Nilai awal belum diisi, bukan pembagian kartu fisik. Batas UI sementara 0..total kartu; bukan aturan distribusi.

## Figma dan aset

Akses Figma berhasil pada file UI-AR-Kedokteran, Page 1 (`0:1`). Design context diperoleh untuk Home (`33:2`), Guidebook (`105:87`), Player (`286:439`), pilihan kartu (`286:733`), input nama (`291:279`), MATERI (`105:199`), Permainan (`286:866`). Screenshot Home, Guidebook, MATERI dan Permainan berhasil diperiksa. Pembacaan selanjutnya terkena batas pemakaian MCP; interaksi prototype tidak seluruhnya tersedia. Navigasi mengikuti Markdown, bukan tautan prototype.

Digunakan kembali: otak kiri, Group 31 sebagai bingkai dekoratif, tombol kuning kosong, tombol 6/12, tombol leaderboard, font LiberationSans TMP. Screenshot Home Utama/Home sebelum bermain tidak dipakai sebagai UI. Bingkai dan tombol dipisahkan dari teks dan input interaktif.

Unduhan baru di `Assets/Art/UI/Figma`: brain-under.png, brain-top.png, brain-right.png. Sumber ketiganya adalah aset PNG dari design context MATERI; tidak ada URL aset sementara yang dipakai runtime. `CranialSky.asset` dibuat oleh builder sebagai gradien UGUI, bukan screenshot desain.

Layout memakai acuan landscape 1920x1080 dari frame desktop, Canvas Scaler Expand dan safe-area container; ini keputusan prototipe, bukan konfirmasi orientasi perangkat final. Font Figma Nunito/Piedra belum tersedia lokal: LiberationSans dipakai sementara. Learn diadaptasi menjadi carousel UGUI agar 12 slot bisa dinavigasi; empat deskripsi yang benar-benar tersedia di frame dibaca, delapan slot lain jelas bertanda belum tersedia. Materi belum dianggap tervalidasi secara medis.

## Menu Editor

1. `Cranial Lens > Tahap 1 > Build or Open Navigation`: membuat scene serta referensi bila belum ada; jika scene sudah ada hanya membukanya dan memvalidasi, tidak menggandakan atau membangun ulang objek. Build Settings ditambah tanpa menghapus entri pengguna.
2. `Cranial Lens > Tahap 1 > Validate Open Navigation`: memeriksa panel, input, aset dan callback tombol.
3. `Cranial Lens > Tahap 1 > Run Play Mode Smoke Check`: menjalankan jalur Guidebook, validasi nama kosong, kedua pilihan kartu, Gameplay/Result, replay, Learn, About dan Leaderboard di Play Mode. Ini uji programatik callback; tetap perlu uji klik/touch dan keyboard perangkat.

## Konten/keputusan yang masih dibutuhkan

- Orientasi dan target perangkat final; verifikasi safe area/keyboard pada HP.
- Font Nunito/Piedra berlisensi, soundtrack, kredit/pengembang About, serta aset dekoratif tambahan yang belum dapat diperiksa karena limit MCP.
- Materi tervalidasi seluruh 12 saraf; bank soal, kunci, bobot dan mapping marker.
- Pembagian fisik, scan ulang, konfirmasi jumlah sisa kartu, dua pemain sama-sama nol, dan kebijakan skor seri sesuai keputusan terbuka handoff.
- Pilihan sistem AR dan model/marker runtime. Tidak ada paket AR yang dipasang.
- Tahap 2 state machine battle, Tahap 5 leaderboard lokal. Pratinjau hasil tidak menulis data leaderboard.

## Verifikasi

- Unity 6000.0.42f1 CLI dijalankan pada salinan sementara karena proyek utama sedang terbuka. Paket pada salinan memakai cache lokal proyek; manifest/lock proyek utama tidak diubah.
- Compile runtime dan Editor berhasil. Warning deprecated `FindObjectOfType` pada skrip CardObject lama serta warning paket lama ditemukan; tidak ada compile error.
- Generator benar-benar dijalankan. Scene hasilnya beserta `.meta`, gradien dan metadata aset baru disalin kembali ke proyek utama; hanya metadata yang sebelumnya belum ada yang ditambahkan. `.meta` dan GUID aset lama tidak diganti.
- `CRANIAL_STAGE1_REFERENCES_OK`, `CRANIAL_STAGE1_BUILD_OK`, `CRANIAL_STAGE1_PLAY_SMOKE_OK` tercatat dalam log Unity. Pemeriksaan terakhir juga mencakup pivot layout tengah dan komponen fit safe area. Sembilan panel dan callback tombol terisi.
- Diagnostics VS Code untuk controller dan skrip Editor tidak melaporkan error.
- Build Settings proyek utama berisi Splash dan CranialLensNavigation. Buka scene baru langsung untuk mencoba; atau buka Splash untuk alur masuk aplikasi. Transisi Splash masih perlu dicoba manual pada proyek utama (smoke test memulai scene navigasi langsung).
- Belum diuji: render visual/pixel match (CLI memakai `-nographics`), klik/touch fisik, keyboard perangkat, orientasi/rasio HP, build Android/iOS dan kamera/marker. Uji callback Play Mode tidak menggantikan uji input perangkat.
- Checkpoint berupa perubahan lokal, belum dibuat commit. Tidak ada klaim AR atau pertandingan lengkap sudah berfungsi.
