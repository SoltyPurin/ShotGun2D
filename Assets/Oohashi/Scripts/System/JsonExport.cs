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

        SlowEnemyState slow = new SlowEnemyState();
        FatSlowStatus fat = new FatSlowStatus();
        LockOnState lockOn = new LockOnState();
        BombState bomb = new BombState();
        ArmorStatus armor = new ArmorStatus();
        CockRoachStatus cockRoach = new CockRoachStatus();
        TurretStatus turret = new TurretStatus();
        BossStatus boss = new BossStatus();

        // JSON書き出し
        File.WriteAllText(Path.Combine(folderPath, "Slow.json"), JsonUtility.ToJson(slow, true));
        File.WriteAllText(Path.Combine(folderPath, "Fat.json"), JsonUtility.ToJson(fat, true));
        File.WriteAllText(Path.Combine(folderPath, "LockOn.json"), JsonUtility.ToJson(lockOn, true));
        File.WriteAllText(Path.Combine(folderPath, "Bomb.json"), JsonUtility.ToJson(bomb, true));
        File.WriteAllText(Path.Combine(folderPath, "Armor.json"), JsonUtility.ToJson(armor, true));
        File.WriteAllText(Path.Combine(folderPath, "CockRoach.json"), JsonUtility.ToJson(cockRoach, true));
        File.WriteAllText(Path.Combine(folderPath, "Turret.json"), JsonUtility.ToJson(turret, true));
        File.WriteAllText(Path.Combine(folderPath, "Boss.json"), JsonUtility.ToJson(boss, true));

        Debug.Log("すべてのJSONを書き出したよ！");
    }
}
