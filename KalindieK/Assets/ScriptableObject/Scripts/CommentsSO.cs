using UnityEngine;

[CreateAssetMenu(fileName = "NewComment", menuName = "Comment/CommentsSO")]
public class CommentsSO: ScriptableObject
{
    public string[] comments;

    void OnEnable()
    {
        comments = new string[10]
        {
            "Amante dos Deuses777\r\nMas como esse céu está lindo!\r\n\r\nJãoDXbeck89741\r\nDe fato está é provavelmente a pintura mais bonita que eu já vi na vida.",
            "I love this!",
            "Amazing work!",
            "So inspiring!",
            "Keep it up!",
            "This is awesome!",
            "Fantastic job!",
            "Really cool!",
            "Impressive!",
            "Well done!"
        };
    }       
};