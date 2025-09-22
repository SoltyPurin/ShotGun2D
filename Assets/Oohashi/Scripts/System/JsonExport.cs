using System.IO;
using UnityEngine;

public class JsonExport : MonoBehaviour
{
    private bool _canWrite = true;
    void Awake()
    {
        if (_canWrite)
        {
            WriteProtocol();
        }
    }

    private void WriteProtocol()
    {
        string folderPath = Path.Combine(Application.streamingAssetsPath, "EnemyConfigs");

        // フォルダがなければ作成
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        ALLEnemyJson allJson = new ALLEnemyJson();

        // JSON書き出し
        File.WriteAllText(Path.Combine(folderPath, "ALLEnemy.json"), JsonUtility.ToJson(allJson, true));

        _canWrite = false;
        Debug.Log("すべてのJSONを書き出したよ！");
    }
}
