using System.IO;
using UnityEngine;

[System.Serializable]
public class CutsceneActivedSave
{
    public bool newGameCutscene;

    public CutsceneActivedSave(bool newGameCutscene)
    {
        this.newGameCutscene = newGameCutscene;
    }
    public bool NewGameCutscene { get => newGameCutscene; }
}
public class CutsceneActivationAndNoActivation : MonoBehaviour
{
    [SerializeField] private PostsMoneyScriptableObjects _config;
    [SerializeField] private GameObject[] _gameObjects;

    void Start()
    {
        if (File.ReadAllText(Application.persistentDataPath + "/cutscene.json") != null)
            LoadCutscene();

        if (_config.newGameCutscene)
        {
            for (int i = 0; i < _gameObjects.Length; i++)
            {
                _gameObjects[i].SetActive(true);
            }
            _config.newGameCutscene = false;
            SaveCutscene();
        }
        else
        {
            for (int i = 0; i < _gameObjects.Length; i++)
            {
                _gameObjects[i].SetActive(false);
            }
        }

    }
    void SaveCutscene()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/cutscene.json");
        CutsceneActivedSave cutsceneActivedSave = JsonUtility.FromJson<CutsceneActivedSave>(json);
        _config.newGameQuest = cutsceneActivedSave.NewGameCutscene;
    }
    void LoadCutscene()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/cutscene.json");
        CutsceneActivedSave cutsceneActivedSave = JsonUtility.FromJson<CutsceneActivedSave>(json);
        _config.newGameCutscene = cutsceneActivedSave.newGameCutscene;
    }
}

