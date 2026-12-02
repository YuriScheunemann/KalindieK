using System.IO;
using UnityEngine;

public class AtualizateOldUis
{
    public bool atualizateOldUis;
    public AtualizateOldUis(bool atualizateOldUis)
    {
        this.atualizateOldUis = atualizateOldUis;
    }
    public bool AtualizatedOldUis { get => atualizateOldUis; }
}
public class AvaliationOldUisAtualizator : MonoBehaviour
{
    bool atualizateOldUis = false;
    private void OnEnable()
    {
        if (GameController.Instance.UpgradeManager.AvaliationsOn && !atualizateOldUis)
        {
            print("Atualizando UIs antigas");
            LikeAndDislike likeAndDislike = GameController.Instance.GetComponent<LikeAndDislike>();
            StartCoroutine(likeAndDislike.OldLikesUis());
            StartCoroutine(likeAndDislike.OldDislikesUis());
            atualizateOldUis = true;
            SaveAtualizationOldUis();
        }
    }
    private void Start()
    {
        if (GameController.Instance.UpgradeManager.AvaliationsOn && !atualizateOldUis)
        {
            LoadAtualizationOldUis();          
        }
            
    }
   
    void SaveAtualizationOldUis()
    {
        AtualizateOldUis atualizatedOldUis = new AtualizateOldUis(atualizateOldUis);
        string json = JsonUtility.ToJson(atualizatedOldUis);
        string path = Application.persistentDataPath + "/avaliation.json";
        File.WriteAllText(path, json);
    }
    void LoadAtualizationOldUis()
    {
        string json = File.ReadAllText(Application.persistentDataPath + "/avaliation.json");
        AtualizateOldUis atualizatedOldUis = JsonUtility.FromJson<AtualizateOldUis>(json);
        atualizateOldUis = atualizatedOldUis.AtualizatedOldUis;
    }
}