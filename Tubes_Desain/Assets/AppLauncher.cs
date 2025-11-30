using UnityEngine;
using UnityEngine.SceneManagement;
using System.Diagnostics;
using System.IO;

public class AppLauncher : MonoBehaviour
{
    [Header("Pengaturan Scene")]
    public string namaSceneVR = "Scene_VR"; // Pastikan ejaannya SAMA PERSIS

    [Header("Pengaturan Python")]
    // Ganti path di bawah ini sesuai lokasi file main.py kamu
    public string alamatScriptPython = @"D:\Semester 3\Tubes\hand\main.py"; 
    
    // Ganti path di bawah ini sesuai lokasi python.exe kamu (Python 3.10)
    public string alamatPythonExe = @"C:\Users\ACER\AppData\Local\Programs\Python\Python310\python.exe";

    public void MulaiSimulasi()
    {
        UnityEngine.Debug.Log("Tombol Ditekan! Memulai proses...");
        
        // 1. Nyalakan Python
        NyalakanPython();

        // 2. Pindah Scene
        SceneManager.LoadScene(namaSceneVR);
    }

    void NyalakanPython()
    {
        // Cek apakah file ada dulu biar gak error aneh
        if (!File.Exists(alamatScriptPython))
        {
            UnityEngine.Debug.LogError("FILE PYTHON TIDAK DITEMUKAN DI: " + alamatScriptPython);
            return;
        }

        ProcessStartInfo startInfo = new ProcessStartInfo();
        startInfo.FileName = alamatPythonExe;
        
        // Agar spasi di folder terbaca, kita bungkus path pakai tanda kutip
        startInfo.Arguments = "\"" + alamatScriptPython + "\"";
        
        // --- INI KUNCINYA (WORKING DIRECTORY) ---
        // Kita beri tahu Python untuk bekerja di folder tempat script berada
        startInfo.WorkingDirectory = Path.GetDirectoryName(alamatScriptPython);
        // ----------------------------------------

        startInfo.UseShellExecute = false;
        startInfo.CreateNoWindow = false; // Biar window hitam muncul (untuk debug)

        try
        {
            Process.Start(startInfo);
            UnityEngine.Debug.Log("Berhasil memanggil Python!");
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogError("GAGAL START PYTHON: " + e.Message);
        }
    }
}