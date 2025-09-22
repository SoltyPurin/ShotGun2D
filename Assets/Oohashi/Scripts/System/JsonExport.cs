using System.IO;
using UnityEngine;

public class JsonExport : MonoBehaviour
{
    void Awake()
    {
        WriteProtocol();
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

        Debug.Log("すべてのJSONを書き出したよ！");
    }
}
