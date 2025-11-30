using UnityEngine;
using System.Collections.Generic;

public class HandLines : MonoBehaviour
{
    public UDPReceive udpReceiveScript;
    public Material lineMaterial;

    [Header("Pengaturan Fisika Tulang")]
    [Range(0.01f, 0.1f)]
    public float boneThickness = 0.02f; // Ketebalan fisik tulang

    private List<GameObject> boneObjects = new List<GameObject>();

    // Definisi koneksi tulang (Sama seperti sebelumnya)
    private int[,] connections = new int[,] {
        {0, 1}, {1, 2}, {2, 3}, {3, 4}, // Jempol
        {0, 5}, {5, 6}, {6, 7}, {7, 8}, // Telunjuk
        {0, 9}, {9, 10}, {10, 11}, {11, 12}, // Tengah
        {0, 13}, {13, 14}, {14, 15}, {15, 16}, // Manis
        {0, 17}, {17, 18}, {18, 19}, {19, 20}, // Kelingking
        {5, 9}, {9, 13}, {13, 17} // Telapak
    };

    void Start()
    {
        CreateBonesForHand(0);  // Tangan 1
        CreateBonesForHand(21); // Tangan 2
    }

    void CreateBonesForHand(int offset)
    {
        for (int i = 0; i < connections.GetLength(0); i++)
        {
            // 1. Buat Game Object baru untuk Tulang
            GameObject boneObj = new GameObject("Bone_" + i + "_Hand_" + (offset == 0 ? "1" : "2"));
            boneObj.transform.parent = this.transform;

            // 2. Tambahkan Line Renderer (Visual)
            LineRenderer lr = boneObj.AddComponent<LineRenderer>();
            lr.material = lineMaterial != null ? lineMaterial : new Material(Shader.Find("Sprites/Default"));
            lr.startWidth = boneThickness;
            lr.endWidth = boneThickness;
            lr.positionCount = 2;
            lr.useWorldSpace = true;

            // 3. TAMBAHKAN CAPSULE COLLIDER (Fisika)
            CapsuleCollider capsule = boneObj.AddComponent<CapsuleCollider>();
            capsule.radius = boneThickness / 2; // Radius setengah dari tebal garis
            capsule.direction = 1; // 0=X, 1=Y, 2=Z (Unity Default Y-Axis for Capsule)

            // 4. Tambahkan Rigidbody (Supaya dianggap benda bergerak keras)
            Rigidbody rb = boneObj.AddComponent<Rigidbody>();
            rb.isKinematic = true; // WAJIB TRUE agar tidak jatuh, tapi bisa mendorong
            rb.useGravity = false;

            boneObjects.Add(boneObj);
        }
    }

    void Update()
    {
        if (udpReceiveScript == null || udpReceiveScript.handPoints == null) return;
        GameObject[] points = udpReceiveScript.handPoints;

        int connectionCount = connections.GetLength(0);
        int boneIndex = 0;

        UpdateHandBones(points, 0, connectionCount, ref boneIndex);
        UpdateHandBones(points, 21, connectionCount, ref boneIndex);
    }

    void UpdateHandBones(GameObject[] points, int offset, int connCount, ref int currentBoneIdx)
    {
        for (int i = 0; i < connCount; i++)
        {
            GameObject bone = boneObjects[currentBoneIdx];
            LineRenderer lr = bone.GetComponent<LineRenderer>();
            CapsuleCollider capsule = bone.GetComponent<CapsuleCollider>();

            int idxA = connections[i, 0] + offset;
            int idxB = connections[i, 1] + offset;

            if (idxA < points.Length && idxB < points.Length &&
                points[idxA] != null && points[idxB] != null &&
                points[idxA].activeInHierarchy && points[idxB].activeInHierarchy)
            {
                bone.SetActive(true);

                // Posisi A dan B
                Vector3 posA = points[idxA].transform.position;
                Vector3 posB = points[idxB].transform.position;

                // A. Update Visual Garis
                lr.SetPosition(0, posA);
                lr.SetPosition(1, posB);

                // B. Update Fisika Kapsul
                // 1. Taruh kapsul di tengah-tengah antara A dan B
                bone.transform.position = (posA + posB) / 2;

                // 2. Arahkan kapsul agar melihat ke titik B
                bone.transform.up = posB - posA;

                // 3. Atur tinggi kapsul sesuai jarak A ke B
                float distance = Vector3.Distance(posA, posB);
                capsule.height = distance;
                capsule.center = Vector3.zero;
                
                // Update ketebalan realtime (kalau diubah di inspector)
                lr.startWidth = boneThickness;
                lr.endWidth = boneThickness;
                capsule.radius = boneThickness; 
            }
            else
            {
                bone.SetActive(false);
            }
            currentBoneIdx++;
        }
    }
}