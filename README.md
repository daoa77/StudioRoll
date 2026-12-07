# Studio Roll

Permainan ular tangga edukatif tentang pencahayaan fotografi untuk dua pemain lokal pada satu perangkat. Dikembangkan oleh **Dava Rizqika Indra Putrawan** dengan bantuan OpenAI Codex.

**Mainkan:** https://davarzqk.itch.io/studio-roll

## Membuka proyek

1. Clone atau unduh repositori ini.
2. Tambahkan folder yang berisi `Assets`, `Packages`, dan `ProjectSettings` melalui Unity Hub.
3. Buka menggunakan **Unity 2022.3.62f3 LTS**. Pasang WebGL Build Support untuk membangun versi browser.
4. Buka `Assets/Scenes/StudioRollWebGL.unity`, kemudian tekan Play.

Repositori ini menggunakan salinan sumber khusus WebGL yang dipakai untuk build 4 Desember 2026. Nama `LightQuest` masih dipertahankan dalam skrip dan scene untuk menjaga referensi. Paket uGUI disertakan lokal di `Packages/com.unity.ugui`; lisensi paket mengikuti berkas aslinya. Cache Unity, video materi lama, dan hasil build tidak disertakan.

## Cara bermain

- P1 dan P2 mulai di kotak 1. P1 mendapat giliran pertama; klik **Lempar Dadu** untuk bergerak 1–6 kotak.
- Papan memiliki 50 kotak, 5 ular, 5 tangga, dan 5 kamera. Start berada di kanan bawah dan finish di kiri atas.
- Ular menurunkan pion, tangga menaikkan pion. Kamera membuka kuis ketika pion berhenti di kotaknya.
- Pilih A–D lalu **Kirim**. Jawaban benar memberi satu pilihan: **Pemain +5 Kotak** atau **Lawan −5 Kotak**. Jawaban salah menampilkan penjelasan lalu mengganti giliran. Tidak ada poin kuis.
- Bonus dibatasi kotak 1–50. Ular/tangga pada titik akhir bonus berlaku; kamera tidak memicu kuis berantai pada giliran yang sama.
- Gerak dadu harus tepat mencapai 50. Jika melewati 50, pion tetap dan giliran berpindah. Angka 6 tidak memberi giliran tambahan.
- Pemain pertama mencapai 50 menang. **Ulangi Permainan** hanya tersedia pada popup hasil.
- Panel **Pengaturan** mengatur BGM dan SFX secara terpisah; ikon suara mengaktifkan mute.

## Posisi objek

| Objek | Posisi / tujuan |
|---|---|
| Ular | 36→25, 47→34, 12→9, 23→18, 16→5 |
| Tangga | 3→18, 8→13, 27→34, 32→49, 39→42 |
| Kamera | 14, 19, 26, 31, 45 |

## Struktur

- `Assets/LightQuest/Scripts/LightQuestDuelSession.cs`: model fase, dua pemain, kuis, bonus dan kemenangan.
- `Assets/LightQuest/Scripts/LightQuestBoardRules.cs`: koordinat papan dan perpindahan objek.
- `Assets/LightQuest/Scripts/LightQuestSnakeGame.cs`: UI dan animasi gameplay.
- `Assets/LightQuest/Data/QuizQuestions.json`: lima soal, kunci, penjelasan dan feedback.
- `Assets/LightQuest/Art/`: aset visual menu, papan, kuis dan pengaturan.
- `Tests/DuelTests.cs`: pengujian model mandiri, bukan tes Unity Test Runner.
- `docs/`: verifikasi build, audit paket, dan panduan unggah itch.io.

## Build WebGL

Gunakan menu **LightQuest > Build WebGL untuk itch.io**. Build menggunakan gzip dengan decompression fallback dan threads nonaktif. Unggah ZIP hasil build sebagai HTML Game ke itch.io dengan `index.html` di root. Viewport yang disarankan: **960 × 540**, dengan tombol fullscreen.

## Verifikasi

Pengujian model terdokumentasi menghasilkan **103.343 assertion dalam 400 pertandingan**. Build WebGL dan audit paket berhasil. Uji browser mencakup pemuatan menu, Start, papan, dadu/giliran dan slider audio. Belum ada bukti uji satu pertandingan penuh di browser, uji lintas perangkat, atau efektivitas belajar pada siswa. Rincian ada di [catatan verifikasi](docs/WEBGL-VERIFICATION.md).

## Riwayat dan lisensi

Ini unggahan sumber kondisi terkini, **bukan bukti penguncian baseline sebelum pemakaian AI**. Tanggal commit tidak dimundurkan. Arsip prompt lengkap dan video demo belum disertakan.

Asal aset dan batas penggunaan dijelaskan di [ASSET-SOURCES.md](ASSET-SOURCES.md). Publikasi repositori tidak berarti semua aset memiliki lisensi bebas pakai.
