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
    [SerializeField] private TelephoneEvent telephoneEvent;
    void Start()
    {       
        if (File.Exists(Application.persistentDataPath + "/cutscene.json"))
        {
            LoadCutscene();
            if (!_config.newGameCutscene)
            {
                telephoneEvent.PararTelefone();
                for (int i = 0; i < _gameObjects.Length; i++)
                {
                    _gameObjects[i].SetActive(false);
                    print("Load " + i);
                }
            }
        }
        else if (_config.newGameCutscene)
        {
            for (int i = 0; i < _gameObjects.Length; i++)
            {
                _gameObjects[i].SetActive(true);
            }
            _config.newGameCutscene = false;
            print("NEWCUTSCENE");
            SaveCutscene();
        }
    }
    void SaveCutscene()
    {
        CutsceneActivedSave cutsceneActivedSave = new CutsceneActivedSave(_config.newGameCutscene);
        string json = JsonUtility.ToJson(cutsceneActivedSave);
        string path = Application.persistentDataPath + "/cutscene.json";
        File.WriteAllText(path, json);
    }
    void LoadCutscene()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/cutscene.json");
        CutsceneActivedSave cutsceneActivedSave = JsonUtility.FromJson<CutsceneActivedSave>(json);
        _config.newGameCutscene = cutsceneActivedSave.newGameCutscene;
    }
}

