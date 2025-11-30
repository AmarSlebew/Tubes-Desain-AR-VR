import cv2
from cvzone.HandTrackingModule import HandDetector
import socket

# Setup Webcam
cap = cv2.VideoCapture(0)
cap.set(3, 1280)
cap.set(4, 720)

# ---------------------------------------------------------
# PERUBAHAN DI SINI:
# Ubah maxHands menjadi 2 agar bisa mendeteksi dua tangan
# ---------------------------------------------------------
detector = HandDetector(maxHands=2, detectionCon=0.8)

# Setup UDP (Radio ke Unity)
sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
serverAddressPort = ("127.0.0.1", 5052)

print("Mendeteksi 2 Tangan... Tekan 'q' untuk Stop.")

while True:
    success, img = cap.read()
    
    # Deteksi Tangan
    hands, img = detector.findHands(img)
    
    data = []
    
    # Jika ada tangan terdeteksi (bisa 1 atau 2)
    if hands:
        # Kita looping: Ambil data dari SETIAP tangan yang terdeteksi
        for hand in hands:
            lmList = hand['lmList']
            
            # Masukkan 21 titik koordinat tangan tersebut ke paket data
            for lm in lmList:
                data.extend([lm[0], 720 - lm[1], lm[2]])
        
        # Kirim Paket Data (bisa berisi data 1 tangan atau 2 tangan gabung)
        sock.sendto(str.encode(str(data)), serverAddressPort)
    
    # Tampilkan layar
    img = cv2.resize(img, (0, 0), None, 0.5, 0.5)
    cv2.imshow("Hand Tracker (2 Hands)", img)
    
    if cv2.waitKey(1) & 0xFF == ord('q'):
        break