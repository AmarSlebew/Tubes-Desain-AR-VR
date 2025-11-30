using UnityEngine;

public class InvisibleSmartGrab : MonoBehaviour
{
    public UDPReceive udpScript;
    public GameObject bendaTarget; 

    [Header("Pilih Tangan")]
    public int offsetTangan = 0; // 0 = Kanan, 21 = Kiri

    [Header("Pengaturan Jarak")]
    public float jarakMagnet = 3.0f; 
    public float pinchKuat = 0.05f; 
    public float pinchLepas = 0.2f;  
    public float waktuTungguLepas = 0.5f; 

    [Header("Setting Posisi Pas Dipegang")]
    public Vector3 posisiGenggam = new Vector3(0, -0.5f, 0); 
    
    [Tooltip("Putar angka ini biar bor-nya lurus saat dipegang (X, Y, Z)")]
    public Vector3 rotasiTambahan = new Vector3(0, 0, 0); // FITUR BARU

    private bool isHolding = false;
    private float timeStarted; 
    private float releaseTimer = 0f;

    void Start()
    {
        timeStarted = Time.time;
    }

    void Update()
    {
        if (Time.time < timeStarted + 8.0f) return; 

        int iThumb = 4 + offsetTangan;
        int iIndex = 8 + offsetTangan;
        int iPalm = 9 + offsetTangan;

        if (udpScript.handPoints == null || udpScript.handPoints.Length <= iPalm) return;

        GameObject thumb = udpScript.handPoints[iThumb];
        GameObject index = udpScript.handPoints[iIndex];
        GameObject palm = udpScript.handPoints[iPalm];

        if (!thumb.activeInHierarchy) return;

        float distanceHandToObj = Vector3.Distance(palm.transform.position, bendaTarget.transform.position);
        float pinchDistance = Vector3.Distance(thumb.transform.position, index.transform.position);

        // Cek parent (apakah sudah diambil socket/tangan lain)
        if (bendaTarget.transform.parent != null && bendaTarget.transform.parent != palm.transform && !isHolding)
        {
            return; 
        }

        if (!isHolding)
        {
            if (distanceHandToObj < jarakMagnet && pinchDistance < pinchKuat)
            {
                GrabObject(palm.transform);
            }
        }
        else
        {
            if (pinchDistance > pinchLepas)
            {
                releaseTimer += Time.deltaTime;
                if (releaseTimer > waktuTungguLepas)
                {
                    ReleaseObject();
                    releaseTimer = 0f;
                }
            }
            else
            {
                releaseTimer = 0f; 
            }
        }
    }

    void GrabObject(Transform parentHand)
    {
        isHolding = true;
        releaseTimer = 0f; 

        Rigidbody rb = bendaTarget.GetComponent<Rigidbody>();
        if (rb)
        {
            rb.isKinematic = true;      
            rb.useGravity = false;      
            rb.detectCollisions = false; 
        }

        bendaTarget.transform.SetParent(parentHand);
        bendaTarget.transform.localPosition = posisiGenggam; 
        
        // GUNAKAN ROTASI TAMBAHAN DI SINI
        bendaTarget.transform.localEulerAngles = rotasiTambahan; 
    }

    public void ForceRelease() 
    {
        isHolding = false;
    }

    void ReleaseObject()
    {
        isHolding = false;
        Rigidbody rb = bendaTarget.GetComponent<Rigidbody>();
        
        bendaTarget.transform.SetParent(null); 

        if (rb)
        {
            rb.isKinematic = false;    
            rb.useGravity = true;      
            rb.detectCollisions = true; 
        }
    }
}