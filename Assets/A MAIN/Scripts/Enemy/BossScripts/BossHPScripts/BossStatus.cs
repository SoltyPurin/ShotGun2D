[System.Serializable]
public class BossStatus
{
    public int BossHP = 10000;
    //敵が湧くまでの時間
    public float EnemyPopTime = 5;
    //パンチ減衰度
    public float AttenuationRate = 0.91f;
    //パンチの速度
    public float PunchSpeed = 70;
}