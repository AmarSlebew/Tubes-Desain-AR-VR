using UnityEngine;
using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;

public class UDPReceive : MonoBehaviour
{
    Thread receiveThread;
    UdpClient client; 
    public int port = 5052; 
    public bool startReceiving = true;
    public string receivedString;

    [Header("Pengaturan Tangan")]
    public GameObject[] handPoints; 
    
    // INI SOLUSINYA: Variabel yang bisa diedit di Inspector
    [Tooltip("Ubah angka ini untuk mengatur kedalaman. Coba 3, -3, 5, atau -5")]
    public float depthFactor = -3.0f; 
    
    [Tooltip("Ubah ini untuk mengatur lebar/tinggi tangan")]
    public float xyFactor = 1.0f; 

    void Start()
    {
        receiveThread = new Thread(new ThreadStart(ReceiveData));
        receiveThread.IsBackground = true;
        receiveThread.Start();
    }

    void Update()
    {
        if (!string.IsNullOrEmpty(receivedString))
        {
            try 
            {
                string cleanData = receivedString.Substring(1, receivedString.Length - 2);
                string[] points = cleanData.Split(',');

                int detectedPoints = points.Length / 3;

                for (int i = 0; i < detectedPoints; i++)
                {
                    if(i < handPoints.Length) 
                    {
                        // Parsing data
                        float x = float.Parse(points[i * 3]) / 100; 
                        float y = float.Parse(points[i * 3 + 1]) / 100;
                        float z = float.Parse(points[i * 3 + 2]) / 100;

                        if(handPoints[i] != null)
                        {
                            // RUMUS BARU: Menggunakan depthFactor yang bisa diubah-ubah
                            // Kita kalikan X dan Y dengan xyFactor (default 1) biar proporsional
                            // Kita kalikan Z dengan depthFactor
                            
                            Vector3 targetPos = new Vector3(
                                (x - 8) * xyFactor, 
                                (y - 5) * xyFactor, 
                                z * depthFactor // Di sini kuncinya
                            );

                            handPoints[i].transform.localPosition = targetPos;
                            handPoints[i].SetActive(true);
                        }
                    }
                }
                
                for (int i = detectedPoints; i < handPoints.Length; i++)
                {
                     if(handPoints[i] != null) handPoints[i].SetActive(false);
                }
            }
            catch {} 
        }
    }

    private void ReceiveData()
    {
        client = new UdpClient(port);
        while (startReceiving)
        {
            try
            {
                IPEndPoint anyIP = new IPEndPoint(IPAddress.Any, 0);
                byte[] data = client.Receive(ref anyIP);
                receivedString = Encoding.UTF8.GetString(data);
            }
            catch (Exception err)
            {
                Debug.Log(err.ToString());
            }
        }
    }
    
    void OnApplicationQuit()
    {
        if (client != null) client.Close();
    }
}