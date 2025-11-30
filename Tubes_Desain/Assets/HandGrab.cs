using UnityEngine;

public class HandGrab : MonoBehaviour
{
    public UDPReceive udpScript;
    public GameObject bendaYangMauDiambil;

    [Header("Setting Jarak & Kekuatan")]
    public float jarakGrab = 1.0f; // Jarak jangkauan tangan ke benda

    // LOGIKA BARU: Dua Batas Berbeda
    [Tooltip("Jarak jari harus segini untuk MULAI memegang (Harus rapat)")]
    public float pinchStart = 0.05f; 

    [Tooltip("Jarak jari harus segini untuk MELEPAS (Harus buka lebar)")]
    public float pinchRelease = 0.15f; 

    private bool isGrabbing = false;
    private int indexThumb = 4; 
    private int indexIndex = 8; 
    
    private Transform originalParent;
    
    void Start()
    {
        if(bendaYangMauDiambil) originalParent = bendaYangMauDiambil.transform.parent;
    }

    void Update()
    {
        if (udpScript.handPoints == null || udpScript.handPoints.Length <= indexIndex) return;

        GameObject thumbObj = udpScript.handPoints[indexThumb]; 
        GameObject indexObj = udpScript.handPoints[indexIndex];

        if (!thumbObj.activeInHierarchy || !indexObj.activeInHierarchy) 
        {
            // Jika tangan hilang dari kamera, lepaskan benda (opsional, biar gak nyangkut di udara)
            if(isGrabbing) ReleaseObject();
            return;
        }

        // Hitung Jarak Cubitan
        float pinchDist = Vector3.Distance(thumbObj.transform.position, indexObj.transform.position);
        float itemDist = Vector3.Distance(thumbObj.transform.position, bendaYangMauDiambil.transform.position);

        // === LOGIKA ANTI-JATUH (HYSTERESIS) ===
        
        if (!isGrabbing) 
        {
            // KONDISI 1: Belum pegang -> Mau Pegang
            // Syarat: Jari harus RAPAT SEKALI ( < pinchStart )
            if (pinchDist < pinchStart && itemDist < jarakGrab)
            {
                GrabObject(thumbObj.transform);
            }
        }
        else 
        {
            // KONDISI 2: Sedang pegang -> Mau Lepas
            // Syarat: Jari harus BUKA LEBAR ( > pinchRelease )
            // Jadi kalau cuma renggang sedikit (getar), dia TIDAK AKAN LEPAS.
            if (pinchDist > pinchRelease)
            {
                ReleaseObject();
            }
        }
    }

    void GrabObject(Transform parentHand)
    {
        isGrabbing = true;
        Rigidbody rb = bendaYangMauDiambil.GetComponent<Rigidbody>();

        if (rb) 
        {
            rb.isKinematic = true; 
            rb.useGravity = false;
            rb.detectCollisions = false; 
        }

        bendaYangMauDiambil.transform.SetParent(parentHand);
        bendaYangMauDiambil.transform.localPosition = Vector3.zero; 
        bendaYangMauDiambil.transform.localRotation = Quaternion.identity;
        
        Debug.Log("Genggam!");
    }

    void ReleaseObject()
    {
        isGrabbing = false;
        Rigidbody rb = bendaYangMauDiambil.GetComponent<Rigidbody>();
        
        bendaYangMauDiambil.transform.SetParent(null); 

        if (rb)
        {
            rb.isKinematic = false; 
            rb.useGravity = true;   
            rb.detectCollisions = true; 
        }

        Debug.Log("Lepas!");
    }
}