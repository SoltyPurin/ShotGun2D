using UnityEngine;
using System.IO;

public class JsonSaver : MonoBehaviour
{
    public static JsonSaver Instance { get; private set; }
    private ALLEnemyJson _enemyJsons;
    public ALLEnemyJson EnemyJson
    {
        get { return _enemyJsons; }
    }

    #region シングルトン化
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadAllConfigs();
    }
    #endregion


    public void LoadAllConfigs()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "EnemyConfigs/ALLEnemy.json");

        if (File.Exists(path))
        {
            Debug.Log("json読み込みしたよ！");
            string json = File.ReadAllText(path);
            _enemyJsons = JsonUtility.FromJson<ALLEnemyJson>(json);
        }
    }
}
