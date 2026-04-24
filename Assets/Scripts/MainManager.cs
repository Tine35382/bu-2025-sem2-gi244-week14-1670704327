using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    private static MainManager instance;
    public static MainManager GetInstance()
    {
        return instance;
    }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        LoadColor();
    }

    public Color TeamColor = Color.white;

    [System.Serializable]
    class SaveData
    {
        public Color TeamColor;
        public string MyName;
    }

    public void SaveColor()
    {
        string folder = "C:\\Users\\Administrator\\Desktop";
        string fileName = "saveData.json";
        string FullPath = Path.Combine(folder, fileName);

        SaveData data = new SaveData();
        data.TeamColor = TeamColor;
        data.MyName = "BIG";
        string j = JsonUtility.ToJson(data);
        Debug.Log(j);
        Debug.Log(FullPath);
        

        File.WriteAllText(FullPath, j); 

        /*PlayerPrefs.SetFloat("TeamColo.r" , TeamColor .r);
        PlayerPrefs.SetFloat("TeamColo.g", TeamColor.g);
        PlayerPrefs.SetFloat("TeamColo.b", TeamColor.b);
        PlayerPrefs.SetFloat("TeamColo.a", TeamColor.a);*/

    }

    public void LoadColor()
    {

        string folder = Application.persistentDataPath;
        string fileName = "saveData.json";
        string fullPath = Path.Combine(folder, fileName);

        if (File.Exists(fullPath))
        {

            string j = File.ReadAllText(fullPath);
            //string j = PlayerPrefs.GetString("saveData");
            var data = JsonUtility.FromJson<SaveData>(j);
            TeamColor = data.TeamColor;

        }

        /*TeamColor.r = PlayerPrefs.GetFloat("TeamColo.r");
        TeamColor.g = PlayerPrefs.GetFloat("TeamColo.g");
        TeamColor.b = PlayerPrefs.GetFloat("TeamColo.b");
        TeamColor.a = PlayerPrefs.GetFloat("TeamColo.a");*/

    }
}
