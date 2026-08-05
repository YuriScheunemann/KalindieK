using System;
using UnityEngine;
using System.IO;
using System.Collections;
using static Money;

[System.Serializable]
public class Save
{
    private int _saveID;

    public Save(int saveID)
    {
        _saveID = saveID;
    }
    public int SaveID { get => _saveID; }
}

public class SaveSystem : MonoBehaviour
{
    [SerializeField] private bool _canSaving = true;
    void Update()
    {
        if (_canSaving)
        {
            StartCoroutine(SaveGameRoutine());
        }
    }

    public void LoadGame()
    {
        if (!File.Exists(Application.persistentDataPath + "/save.json"))
            return;

        string json = File.ReadAllText(Application.persistentDataPath + "/save.json");
        Save save = JsonUtility.FromJson<Save>(json);
        GameController.Instance.OnLoadGame.Invoke();
    }

    private void SaveGame()
    {
        Save save = new Save(1);
        string json = JsonUtility.ToJson(save);
        JsonUtility.ToJson(json);
        string path = Application.persistentDataPath + "/save.json";
        File.WriteAllText(path, json);
        GameController.Instance.OnSaveGame.Invoke();
    }

    IEnumerator SaveGameRoutine()
    {
        _canSaving = false;
        SaveGame();
        yield return new WaitForSeconds (10f);
        _canSaving = true;
    }
}
