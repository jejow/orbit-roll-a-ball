# Orbit — Roll-a-Ball

Gulingkan bola untuk mengumpulkan 12 kristal, hindari penjaga merah, dan selesaikan putaran sebelum 75 detik habis. Timer dan penjaga mulai saat bola pertama kali bergerak.

## Menjalankan proyek

1. Kloning repositori ini atau unduh lalu ekstrak ZIP.
2. Di Unity Hub, tambahkan folder yang berisi `Assets`, `Packages`, dan `ProjectSettings`. Buka dengan **Unity 6000.3.28f1**.
3. Buka `Assets/Scenes/Orbit.unity` dan tekan **Play**.
4. Untuk membuat aplikasi Windows, buka **File > Build Profiles**, pilih Windows, lalu **Build and Run**. Scene Orbit sudah ada di Scene List.

Gerakkan bola dengan **WASD**, **tombol panah**, atau **stik kiri gamepad**. Gunakan **R** atau **Start** untuk mengulang putaran.

## Langkah pengerjaan

1. Siapkan scene URP, lantai, material, pencahayaan, dan bola pemain.
2. Hubungkan Input System ke `RollPlayer` untuk memberi gaya pada Rigidbody.
3. Hubungkan `ArenaCamera` ke pemain agar kamera ikut bergerak dan arena tetap terlihat.
4. Tambahkan dinding pembatas dan penghalang dengan collider.
5. Buat prefab kristal yang berputar dan tempatkan 12 instansnya di arena.
6. Gunakan trigger untuk menonaktifkan kristal yang tersentuh dan menaikkan skor.
7. Tampilkan skor dan hasil putaran dengan Canvas dan TextMesh Pro.
8. Panggang NavMesh dari lantai dan collider penghalang. Penjaga memakai NavMeshAgent untuk mengejar pemain dan memicu kondisi kalah saat bertabrakan.
9. Buat build Windows x64 dan jalankan game.

Modifikasi proyek ini adalah **timer 75 detik**. Angka dan bilah berubah warna pada 10 detik terakhir. Jika waktu mencapai 00:00, hasil putaran menampilkan pesan **Waktu habis**.

Dasar proyek mengikuti [3D Beginner Game: Roll-a-Ball dari Unity Learn](https://learn.unity.com/course/roll-a-ball).

## Tangkapan layar

![Empat kristal terkumpul dengan timer berjalan](Screenshots/01-gameplay.png)

![Arena bersih setelah dua belas kristal terkumpul](Screenshots/02-menang.png)
