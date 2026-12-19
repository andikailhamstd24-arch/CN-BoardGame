# Game Design & Logic Documentation
## Proyek: Augmented Reality Boardgame – 12 Cranial Nerves

**Status Saat Ini:** 
- Prototipe UI/UX (Figma): ✅ Selesai
- Aset Visual & 3D: ✅ Lengkap
- Implementasi Engine (Unity): ⏳ Tahap Pengembangan

---

## 1. Deskripsi Singkat
Game edukasi berbasis **Augmented Reality (AR)** dengan skema **Boardgame** untuk 2 pemain (*PvP Battle*). Tema utama yang diangkat adalah fungsi dari **12 Saraf Kranial (*12 Cranial Nerves*)**. Dokumentasi ini disusun sebagai acuan arsitektur scene dan logika pemrograman di Unity.

---

## 2. Alur Navigasi Scene (Scene Flow)

```text
[Home Menu]
 ├── [About]   --> Informasi tentang game & pengembang
 ├── [Learn]   --> Kartu Materi AR/UI (12 Cranial Nerves)
 └── [Play]    --> [UI Guidebook]
                     └── (Next) --> [Scene Battle Setup]
                                      ├── Input Nama (Player 1 & Player 2)
                                      ├── (Back) --> [Home Menu]
                                      └── (Next) --> [Pemilihan Jumlah Kartu]
                                                       ├── 6 Kartu
                                                       └── 12 Kartu
                                                           └── [Scene Permainan (AR Battle)]
                                                                 └── [Scene Hasil & Leaderboard]
```

---

## 3. Detail Fitur & Logika per Scene

### A. Home Menu (`HomeScene`)
Memiliki 3 tombol navigasi utama:
1. **Play:** Mengarahkan pemain ke tampilan *UI Guidebook* permainan.
2. **Learn:** Membuka halaman/panel kartu materi untuk belajar fungsi 12 *Cranial Nerves* sebelum mulai bermain.
3. **About:** Menampilkan informasi mengenai proyek, tujuan edukasi, dan profil pembuat.

### B. Learn Mode (`LearnScene` / Panel UI)
- Menampilkan daftar/kartu materi tentang 12 *Cranial Nerves*.
- Berfungsi sebagai referensi belajar mandiri bagi pemain yang belum memahami materi.

### C. Guidebook & Battle Setup (`SetupScene`)
1. **UI Guidebook:** Menampilkan panduan dan aturan bermain sebelum masuk ke pertandingan.
   - Tombol **Next** $\rightarrow$ Lanjut ke input nama pemain.
2. **Input Nama Pemain:**
   - Field input untuk **Player 1** (`player1Name`).
   - Field input untuk **Player 2** (`player2Name`).
   - Tombol **Back** $\rightarrow$ Kembali ke `HomeScene`.
   - Tombol **Next** $\rightarrow$ Lanjut ke pemilihan mode kartu.
3. **Pemilihan Jumlah Kartu:**
   - Pilihan **6 Kartu**: Sistem hanya akan mengaktifkan/menampilkan 6 kartu pertanyaan selama pertandingan (`totalCards = 6`).
   - Pilihan **12 Kartu**: Sistem akan mengaktifkan/menampilkan 12 kartu pertanyaan (`totalCards = 12`).

---

## 4. Logika Utama Permainan (`GameplayScene`)

### A. Sistem Timer (Durasi)
| Fase Permainan | Durasi | Keterangan |
| :--- | :--- | :--- |
| **Fase Bermain Kartu** | $1 \text{ menit}$ ($60 \text{ detik}$) | Waktu pemain beradu/memainkan kartu sebelum giliran menjawab. |
| **Fase Menjawab Pertanyaan** | $2 \text{ menit}$ ($120 \text{ detik}$) | Waktu yang diberikan untuk menjawab pertanyaan dari kartu. |

### B. Mekanisme Hak Jawab & Lempar Pertanyaan
1. **Penentuan Penjawab Utama:**
   - Sistem membandingkan jumlah sisa kartu antara Player 1 dan Player 2.
   - Pemain yang memiliki **sisa kartu lebih banyak** berhak menjawab pertanyaan terlebih dahulu.
2. **Penilaian (Scoring):**
   - Setiap kartu/pertanyaan memiliki bobot poin yang berbeda.
   - Jika penjawab utama **benar**, maka poin ditambahkan ke skor pemain tersebut.
3. **Sistem Lempar Pertanyaan (*Steal Turn*):**
   - Jika penjawab utama **gagal / tidak bisa menjawab**, maka pertanyaan secara otomatis **dilempar ke pemain lawan**.
   - Jika lawan berhasil menjawab, lawan yang mendapatkan poin tersebut.
4. **Reset Pertanyaan:**
   - Jika **kedua pemain** sama-sama gagal menjawab, maka:
     - Pertanyaan otomatis berganti ke pertanyaan berikutnya.
     - State pertanyaan & timer di-*refresh*.

---

## 5. Akhir Permainan & Leaderboard (`ResultScene`)

Setelah seluruh kartu (6 atau 12 kartu) selesai dimainkan:
1. **Perbandingan Skor Akhir:**
   - Menampilkan total skor akhir Player 1 dan Player 2.
2. **Pesan Hasil Pertandingan (Dinamis):**
   - **Untuk Pemenang:** *"Selamat kamu [Nama Pemenang] menang dengan total poin [Skor]!"*
   - **Untuk yang Kalah:** *"Yah kamu kalah, jangan sedih ya! Ini untuk total poin kamu: [Skor]."*
3. **Sistem Leaderboard:**
   - Jika skor pemain cukup tinggi (masuk dalam daftar *High Score*), maka `username` dan `totalScore` pemain akan disimpan secara otomatis ke dalam **Leaderboard** (di Unity dapat diimplementasikan menggunakan `PlayerPrefs` atau file JSON lokal).

---

## 6. Rekomendasi Struktur Script di Unity
Untuk memudahkan implementasi di Unity (C#), logika di atas dapat dipecah menjadi beberapa script utama:
- `GameDataManager.cs` (*Singleton* / `DontDestroyOnLoad`): Menyimpan nama Player 1, Player 2, pilihan jumlah kartu (6/12), dan skor sementara antar-scene.
- `SceneNavigation.cs`: Mengatur perpindahan tombol *Play, Learn, About, Back,* dan *Next*.
- `BattleManager.cs`: Mengatur jalannya giliran, perbandingan sisa kartu, logika lempar pertanyaan, dan *refresh* kartu.
- `TimerManager.cs`: Mengelola *countdown* $60 \text{ detik}$ (kartu) dan $120 \text{ detik}$ (pertanyaan).
- `LeaderboardManager.cs`: Menyimpan dan mengurutkan skor tertinggi pemain.