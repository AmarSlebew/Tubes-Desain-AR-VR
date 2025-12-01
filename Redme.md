# 🛠️ VirtuFix: Simulator Perakitan Bor (AR/VR)

![Unity](https://img.shields.io/badge/Unity-6000.0%2B-black?style=for-the-badge&logo=unity)
![Python](https://img.shields.io/badge/Python-3.10-3776AB?style=for-the-badge&logo=python)
![MediaPipe](https://img.shields.io/badge/MediaPipe-Hand_Tracking-orange?style=for-the-badge)
![Vuforia](https://img.shields.io/badge/Vuforia-AR_Engine-00C7B7?style=for-the-badge)

**Aplikasi Hybrid Reality**

[Fitur](#-fitur-unggulan) • [Arsitektur](#️-arsitektur-sistem) • [Instalasi](#-panduan-instalasi--setup) • [Penggunaan](#-cara-penggunaan) • [Teknologi](#️-teknologi-yang-digunakan)


---

## 📖 Deskripsi Proyek

**VirtuFix** adalah aplikasi *Hybrid Reality* inovatif yang menggabungkan **Augmented Reality (Object Recognition)** untuk identifikasi alat kerja dan **Markerless Hand Tracking** untuk simulasi pelatihan perakitan teknis tanpa memerlukan headset VR mahal.

Proyek ini dirancang untuk merevolusi metode pelatihan vokasi dengan menjembatani kesenjangan antara panduan manual teoritis dan keterampilan fisik praktis. Pengguna dipandu melalui proses perakitan bor listrik nirkabel (memasang baterai ke unit utama) dalam lingkungan virtual yang aman, menggunakan tangan asli mereka sebagai kontroler secara *real-time*.

### 🎯 Tujuan Proyek

- Memberikan pengalaman pelatihan yang aman dan interaktif tanpa risiko kerusakan alat
- Mengurangi biaya pelatihan vokasi dengan menghilangkan kebutuhan hardware VR mahal
- Meningkatkan retensi pembelajaran melalui interaksi hands-on yang natural
- Menyediakan platform simulasi yang dapat diulang tanpa batas

---

## ✨ Fitur Unggulan

- **⚡ Transisi Mulus AR ke VR**  
  Dimulai dengan Vuforia AR untuk memindai target gambar bor nyata, yang secara otomatis memicu peluncuran lingkungan simulasi VR dan backend Python.

- **🖐️ Hand Tracking Tanpa Alat**  
  Menggunakan webcam standar laptop untuk melacak jari tangan kiri dan kanan secara presisi, memungkinkan interaksi natural tanpa sarung tangan sensor.

- **🔗 Jembatan Komunikasi UDP**  
  Implementasi kustom socket networking untuk mentransfer data posisi (X,Y,Z) dari Python ke Unity dengan latensi mendekati nol.

- **🧲 Mekanisme Smart Snap**  
  Logika perakitan berbasis fisika di mana baterai akan otomatis terkunci (*snap*) dan menyatu dengan bor ketika posisinya presisi.

- **🤏 Gestur "Invisible Grab"**  
  Menggunakan algoritma jarak antara Jempol dan Telunjuk untuk menggenggam objek secara natural dengan fitur anti-jitter (stabilisasi).

---

## 🏗️ Arsitektur Sistem

```mermaid
graph LR
    A[Webcam Feed] -->|CV2 Library| B(Script Python)
    B -->|MediaPipe AI| C{Deteksi Landmark}
    C -->|42 Koordinat L&R| D[Pengirim UDP Socket]
    D -->|String JSON| E[Penerima Unity]
    E -->|Transform Data| F[Tangan Virtual]
    F -->|Fisika & Collider| G[Perakitan Bor]
```

### Komponen Arsitektur

**1. Python (Computer Vision Backend)**
- Menangkap feed webcam menggunakan OpenCV
- Memproses 21 titik koordinat tulang tangan per tangan (42 total) menggunakan MediaPipe AI
- Mengirim data koordinat via UDP Socket lokal

**2. Unity (Simulation Engine)**
- Menerima data koordinat secara real-time
- Merender interaksi fisika tangan virtual dengan objek 3D
- Mengelola logika perakitan dan feedback visual

---

## 🛠️ Teknologi yang Digunakan

### 🧩 Perangkat Lunak

| Komponen | Teknologi | Keterangan |
|----------|-----------|------------|
| Game Engine | Unity 6000.0+ / 2022 LTS | Platform simulasi utama |
| AR Engine | Vuforia Engine | Image Target Database |
| Bahasa Pemrograman | C# & Python 3.10 | Unity scripting & CV backend |
| Computer Vision | MediaPipe | Hand Landmarks (42 Joint Coordinates) |
| Library Python | opencv-python, cvzone, mediapipe | Image processing & hand tracking |
| Networking | UDP Socket | JSON String Data Transfer |

### 💻 Perangkat Keras

| Perangkat | Spesifikasi Minimum | Rekomendasi |
|-----------|---------------------|-------------|
| Sistem Operasi | Windows 10 64-bit | Windows 11 |
| RAM | 8 GB | 16 GB |
| Webcam | 720p @ 30fps | 1080p @ 60fps |
| Processor | Intel i5 Gen 8 / AMD Ryzen 5 | Intel i7 / AMD Ryzen 7 |
| GPU | Integrated Graphics | NVIDIA GTX 1050 / AMD RX 560 |
| Printer / Display | Untuk menampilkan Image Target Vuforia | - |

---

## 🚀 Panduan Instalasi & Setup

### 1️⃣ Prasyarat

Pastikan sistem Anda memenuhi spesifikasi minimum dan memiliki:
- Python 3.10 (terinstal dan ditambahkan ke PATH)
- Unity Hub dengan Unity 6000.0+ atau 2022 LTS
- Webcam yang terhubung dan berfungsi

> ⚠️ **Catatan Penting:** MediaPipe **tidak kompatibel** dengan Python 3.11 – 3.13. Gunakan **Python 3.10** untuk kompatibilitas maksimal.

### 2️⃣ Instalasi Python & Dependencies

**Langkah 1:** Verifikasi instalasi Python

```bash
python --version
# Output yang diharapkan: Python 3.10.x
```

**Langkah 2:** Instal dependensi Python

```bash
pip install opencv-python cvzone mediapipe
```

**Langkah 3:** Verifikasi instalasi library

```bash
python -c "import cv2, cvzone, mediapipe; print('Semua library terinstal!')"
```

### 3️⃣ Setup Unity Project

**Langkah 1:** Clone repository ini

```bash
git clone https://github.com/username/virtufix.git
cd virtufix
```

**Langkah 2:** Buka project di Unity Hub
- Pilih Unity version 6000.0+ atau 2022 LTS
- Open project dari folder yang telah di-clone

**Langkah 3:** Import Vuforia Package
- Download Vuforia Engine dari [developer.vuforia.com](https://developer.vuforia.com)
- Import package ke Unity project
- Masukkan Vuforia License Key di Vuforia Configuration

### 4️⃣ Persiapan Image Target

**Langkah 1:** Print atau tampilkan Image Target
- Lokasi file: `Assets/ImageTargets/drill_target.png`
- Print dengan ukuran minimal A5 atau tampilkan di layar HP/monitor

**Langkah 2:** Upload ke Vuforia Target Manager
- Login ke [developer.vuforia.com](https://developer.vuforia.com)
- Buat database baru dan upload image target
- Download database dan import ke Unity

---

## 🎮 Cara Penggunaan

### Mode 1: Testing Python Backend (Standalone)

```bash
cd python-backend
python hand_tracking_sender.py
```

Jendela webcam akan terbuka dengan overlay skeleton tangan. Tekan `q` untuk keluar.

### Mode 2: Full AR/VR Simulation

**Langkah 1:** Jalankan Python backend

```bash
cd python-backend
python hand_tracking_sender.py
```

**Langkah 2:** Jalankan Unity project
- Tekan tombol Play di Unity Editor
- Atau build dan jalankan executable

**Langkah 3:** Pindai Image Target
- Arahkan webcam ke Image Target yang telah dicetak/ditampilkan
- Simulasi VR akan otomatis terpicu

**Langkah 4:** Ikuti instruksi on-screen
- Gunakan gestur jempol-telunjuk untuk menggenggam baterai
- Posisikan baterai ke slot bor hingga terjadi "snap"

---

## 📁 Struktur Project

```
virtufix/
├── python-backend/
│   ├── hand_tracking_sender.py      # Script utama CV + UDP sender
│   ├── requirements.txt             # Dependencies Python
│   └── utils/
│       └── hand_detector.py         # Wrapper MediaPipe
├── Assets/
│   ├── Scripts/
│   │   ├── UDPReceiver.cs          # Unity UDP socket receiver
│   │   ├── HandController.cs       # Kontrol tangan virtual
│   │   └── AssemblyManager.cs      # Logika perakitan
│   ├── Models/
│   │   ├── Drill.fbx               # 3D model bor
│   │   └── Battery.fbx             # 3D model baterai
│   ├── ImageTargets/
│   │   └── drill_target.png        # Image target Vuforia
│   └── Scenes/
│       ├── ARScene.unity            # Scene AR awal
│       └── VRSimulation.unity       # Scene simulasi VR
└── README.md
```

---

## 🐛 Troubleshooting

### Python Backend Tidak Terkoneksi

**Gejala:** Unity tidak menerima data tangan

**Solusi:**
1. Pastikan Python script berjalan terlebih dahulu sebelum Unity
2. Periksa firewall Windows untuk port UDP 5065
3. Cek IP address di `UDPReceiver.cs` sesuai dengan localhost (127.0.0.1)

### MediaPipe Error "Module Not Found"

**Solusi:**
```bash
pip uninstall mediapipe
pip install mediapipe==0.10.8
```

### Webcam Tidak Terdeteksi

**Solusi:**
1. Cek Device Manager untuk driver webcam
2. Ubah index kamera di `hand_tracking_sender.py`:
   ```python
   cap = cv2.VideoCapture(1)  # Coba 0, 1, atau 2
   ```

### Image Target Tidak Dikenali

**Solusi:**
1. Pastikan pencahayaan ruangan cukup
2. Gunakan print berkualitas tinggi atau tampilkan di layar dengan brightness maksimal
3. Re-upload image dengan rating 5 stars di Vuforia Target Manager

---

---


---

## 👥 Kelompok 5

| Nama | NIM 
|------|-----
| Muhammad Naufal Amar | F551 24 090 
| Muhammad Farhan Dg. Masese | F551 24 091
| Moh Afadil Agis Pratama | F551 24 101 
| SAHIRUDDIN |  F551 24 084
| Fauzan Abdi Mudzacky | F551 24 118

## 🙏 Acknowledgments

- [MediaPipe](https://mediapipe.dev/) untuk hand tracking AI
- [Vuforia](https://developer.vuforia.com/) untuk AR engine
- [Unity Technologies](https://unity.com/) untuk game engine
- [CVZone](https://github.com/cvzone/cvzone) untuk computer vision utilities
- [Unity Asset Store](https://assetstore.unity.com/) untuk asset 3d gratis

---



[⬆ Kembali ke Atas](#️-virtufix-simulator-perakitan-bor-arvr)

