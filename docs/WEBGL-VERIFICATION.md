# Verifikasi Studio Roll WebGL

Build: Unity 2022.3.62f3, 4 Desember 2026.

- BuildPipeline berhasil (exit 0), scene web khusus berhasil divalidasi. Menu, ular tangga P1/P2, kuis, bonus, audio, dan hasil akhir termasuk dalam build.
- Halaman/video materi lama dikeluarkan dari salinan proyek web. Multiplayer tetap lokal bergantian pada satu perangkat.
- ZIP StudioRoll-WebGL-itchio.zip berisi 6 file, 30.903.683 byte (sekitar 29,5 MiB), dengan index.html di root.
- Struktur ZIP, CRC, seluruh URL runtime, header WebAssembly, serta batas jumlah/ukuran file itch.io lulus pemeriksaan. Rincian/hash: StudioRoll-WebGL-package-check.json.
- Game benar-benar dimuat melalui HTTP di browser: menu Studio Roll tampil; Start membuka papan; dadu dan giliran kedua pemain berjalan; panel Pengaturan terbuka; slider BGM mengubah angka 43% menjadi 18% lalu dikembalikan. Log browser yang diperiksa berisi 0 error. Ada satu warning Unity tentang sinkronisasi persistentDataPath yang deprecated; ini tidak menghalangi pemuatan atau interaksi yang diuji.
- Pengujian ini tidak mencakup satu pertandingan penuh dalam browser atau pengunggahan ke itch.io. Aturan dua pemain sebelumnya diuji terpisah dengan 103.343 assertion dalam 400 pertandingan penuh.

Unggah ZIP build ini sebagai HTML Game, bukan ZIP folder proyek Unity. Petunjuk: CARA-UPLOAD-ITCHIO.txt.
Source build khusus: StudioRoll-WebGL-Source. Untuk build ulang, buka source khusus itu dan pilih LightQuest > Build WebGL untuk itch.io. WebGL Build Support wajib sesuai versi Editor.