using UnityEngine;

public class BatterySnap : MonoBehaviour
{
    [Header("Target Benda")]
    public GameObject baterai; 

    [Header("Setting Jarak")]
    [Tooltip("Seberapa dekat baterai harus berada supaya tersedot (Meter)")]
    public float jarakSnap = 0.4f; // Saya kecilkan sedikit biar lebih presisi

    private bool sudahTerpasang = false;

    void Update()
    {
        if (sudahTerpasang) return; 

        // 1. Hitung Jarak Socket ke Baterai
        float distance = Vector3.Distance(transform.position, baterai.transform.position);

        // 2. LOGIKA SNAP (Tanpa Laser)
        // Jika masuk jangkauan...
        if (distance < jarakSnap)
        {
            Rigidbody rb = baterai.GetComponent<Rigidbody>();
            
            // SYARAT PASANG:
            // Jika Baterai sedang jatuh (dilepas tangan) ATAU jaraknya sangat-sangat dekat
            if ((rb != null && rb.isKinematic == false) || distance < 0.1f)
            {
                PasangBaterai();
            }
        }
    }

    void PasangBaterai()
    {
        sudahTerpasang = true;

        // === LANGKAH 1: PAKSA LEPAS DARI TANGAN ===
        // Cari script tangan yang sedang memegang baterai ini, matikan scriptnya
        var grabScripts = FindObjectsOfType<InvisibleSmartGrab>();
        foreach(var script in grabScripts)
        {
            if(script.bendaTarget == baterai)
            {
                script.ForceRelease(); 
                script.enabled = false; // Matikan script grab biar gak bisa diambil lagi
            }
        }

        // === LANGKAH 2: MATIKAN FISIKA BATERAI ===
        // Hapus Rigidbody agar baterai menjadi ringan dan menempel permanen
        Rigidbody rb = baterai.GetComponent<Rigidbody>();
        if(rb != null) Destroy(rb);

        
        // === LANGKAH 3: SATUKAN DENGAN BOR ===
        baterai.transform.SetParent(this.transform);

        // === LANGKAH 4: POSISIKAN ===
        baterai.transform.localPosition = Vector3.zero;
        baterai.transform.localRotation = Quaternion.identity;

        Debug.Log("CTAK! Baterai Terpasang (Mode Bersih).");
    }
}