using UnityEngine;
using System.IO;
using Unity.Netcode;
using System.Linq;

public class SaveManager : NetworkBehaviour
{
    public static SaveManager Instance { get; private set; }

    private string saveDirectory;
    private int saveSlot;
    private string[] saveFiles;
    private bool isSaving = false;
    private object saveLock = new object();

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(this.gameObject);
            return;
        }

    }

    private void Start()
    {
        saveDirectory = Path.Combine(Application.persistentDataPath, "save");
        saveFiles = new string[Directory.Exists(saveDirectory) ? Directory.GetFiles(saveDirectory, "savefile_*.json").Length : 0];
        SetSaveFilesArray();
    }

    [ServerRpc(RequireOwnership = false)]
    public void SaveOnAllClientsServerRpc()
    {
        SaveOnAllClientsClientRpc();
    }

    [ClientRpc]
    private void SaveOnAllClientsClientRpc()
    {
        Debug.Log("Save triggered on client: " + NetworkManager.Singleton.LocalClientId);
        Save(saveSlot); 
    }

    public void Save()
    {
        Save(saveSlot);
    }

    public void Save(int slot)
    {
        if (isSaving)
        {
            Debug.LogWarning("Ein Speichervorgang läuft bereits");
            return;
        }

        try
        {
            lock (saveLock)
            {
                isSaving = true;
                
                if (!(slot >= 1)) 
                {
                    slot = GetNextAvailableSlot();
                }

                SaveObject saveObject = CreateSaveObject();
                string json = JsonUtility.ToJson(saveObject, true);

                if (!Directory.Exists(saveDirectory))
                {
                    Directory.CreateDirectory(saveDirectory);
                }

                string savePath = Path.Combine(saveDirectory, $"savefile_{slot}.json");
                string tempPath = savePath + ".tmp";
                
                // Erst in temporäre Datei schreiben
                File.WriteAllText(tempPath, json);

                // Wenn erfolgreich, dann die alte Datei ersetzen
                if (File.Exists(savePath))
                {
                    File.Delete(savePath);
                }
                File.Move(tempPath, savePath);

                RefreshSaveFilesArray();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Fehler beim Speichern: {e.Message}");
        }
        finally
        {
            isSaving = false;
        }
    }

    public void LoadData()
    {
        LoadData(saveSlot);
    }

    public void LoadData(int slot)
    {
        string savePath = Path.Combine(saveDirectory, $"savefile_{slot}.json");

        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            SaveObject saveObject = JsonUtility.FromJson<SaveObject>(json);

            ApplyData(saveObject);
        }
        else
        {
            Debug.LogWarning($"Save file not found at {savePath}");
        }
    }

    private void ApplyData(SaveObject saveObject)
    {
        //Player-Position
        PlayerController.LocalInstance.SetPlayerPosition(saveObject.playerPosition);
        PlayerController.LocalInstance.SetPlayerRotation(saveObject.playerRotation);
    }

    private SaveObject CreateSaveObject()
    {
        Transform playerTransform = PlayerController.LocalInstance.GetPlayerPositionTransform();
        return new SaveObject(NocturaGameMultiplayer.Instance.GetGameId(), playerTransform);
    }

    public void SetSaveSlot(int slot)
    {
        saveSlot = slot;
    }

    private void SetSaveFilesArray()
    {
        for (int i = 0; i < saveFiles.Length; i++)
        {
            string savePath = Path.Combine(saveDirectory, $"savefile_{i + 1}.json");
            saveFiles[i] = File.Exists(savePath) ? savePath : null;
        }
    }

    public string[] GetSaveFilesArray()
    {
        return saveFiles;
    }

    public SaveObject GetSaveObjectBySlot(int slot)
    {
        string savePath = Path.Combine(saveDirectory, $"savefile_{slot}.json");

        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            SaveObject saveObject = JsonUtility.FromJson<SaveObject>(json);
            return saveObject;
        }
        else
        {
            Debug.LogWarning($"Save file not found at {savePath}");
            return null;
        }
    }

    public void DeleteSaveFile(int slot)
    {
        try
        {
            if (!Directory.Exists(saveDirectory)) return;

            string[] allSaveFiles = Directory.GetFiles(saveDirectory, "savefile_*.json");
            
            // Lösche die angegebene Datei
            string fileToDelete = Path.Combine(saveDirectory, $"savefile_{slot}.json");
            if (File.Exists(fileToDelete))
            {
                File.Delete(fileToDelete);
                Debug.Log($"Savefile {slot} gelöscht");
            }

            // Reorganisiere die übrigen Dateien
            ReorganizeSaveFiles();
            
            // Aktualisiere das Array
            RefreshSaveFilesArray();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Fehler beim Löschen des Savefiles: {e.Message}");
        }
    }

    private void ReorganizeSaveFiles()
    {
        if (!Directory.Exists(saveDirectory)) return;

        string[] allFiles = Directory.GetFiles(saveDirectory, "savefile_*.json")
                                   .OrderBy(f => int.Parse(Path.GetFileNameWithoutExtension(f)
                                   .Replace("savefile_", "")))
                                   .ToArray();

        // Temporäres Verzeichnis für die Reorganisation
        string tempDir = Path.Combine(saveDirectory, "temp");
        if (Directory.Exists(tempDir))
            Directory.Delete(tempDir, true);
        Directory.CreateDirectory(tempDir);

        // Dateien mit neuen Nummern ins temp Verzeichnis verschieben
        for (int i = 0; i < allFiles.Length; i++)
        {
            string newPath = Path.Combine(tempDir, $"savefile_{i + 1}.json");
            File.Copy(allFiles[i], newPath);
        }

        // Alte Dateien löschen
        foreach (string file in allFiles)
        {
            File.Delete(file);
        }

        // Neue Dateien zurück verschieben
        string[] tempFiles = Directory.GetFiles(tempDir);
        foreach (string file in tempFiles)
        {
            string fileName = Path.GetFileName(file);
            string newPath = Path.Combine(saveDirectory, fileName);
            File.Move(file, newPath);
        }

        // Temp Verzeichnis aufräumen
        Directory.Delete(tempDir, true);
    }

    private void RefreshSaveFilesArray()
    {
        if (Directory.Exists(saveDirectory))
        {
            saveFiles = Directory.GetFiles(saveDirectory, "savefile_*.json");
            SetSaveFilesArray();
        }
    }

    private int GetNextAvailableSlot()
    {
        if (!Directory.Exists(saveDirectory) || saveFiles == null || saveFiles.Length == 0)
            return 1;

        int maxSlot = 0;
        foreach (string file in saveFiles)
        {
            if (string.IsNullOrEmpty(file)) continue;
            
            string fileName = Path.GetFileNameWithoutExtension(file);
            if (int.TryParse(fileName.Replace("savefile_", ""), out int slotNum))
            {
                maxSlot = Mathf.Max(maxSlot, slotNum);
            }
        }
        return maxSlot + 1;
    }
}
