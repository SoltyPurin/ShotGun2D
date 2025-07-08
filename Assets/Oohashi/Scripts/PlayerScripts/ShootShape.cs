using UnityEngine;

public class ShootShape : MonoBehaviour
{
    [SerializeField,Header("ラインレンダラー")] 
    private LineRenderer _lenderer = default;

    [SerializeField,Header("ショットの当たり判定のスクリプト")]
    private ShootRange _shootRange = default;

    [SerializeField,Header("プレイヤーの射撃入力スクリプト")]
    private InputPlayerShot _playerShot = default;

    [SerializeField, Header("プレイヤーのステート")]
    private PlayerStateManager _playerState = default;

    [SerializeField, Header("オバヒ取得用のインプットスクリプト")]
    private InputPlayerShot _inputState = default;

    private Color32 _overHeatColor = new Color32(255, 0, 0,255);

    private Color32 _normalColor = new Color32(255, 242, 85,255);

    //なにも入力してないときの見てる方向
    private Vector3 _notShootTimeDirection = default;
    public Vector3 NotShootTimeDirection
    {
        set { _notShootTimeDirection = value; }
    }

    //表示する横幅
    private float _width = default;

    private void Update()
    {
        if(_playerState.PlayerState == PlayerState.Ultimate)
        {
            return; //ウルト状態だったら処理しない
        }

        if(_inputState.ShootState == ShootState.OverHeat)
        {
            _lenderer.material.color = _overHeatColor;
        }
        else
        {
            _lenderer.material.color = _normalColor;
        }
        _lenderer.startWidth = 0.1f;//線の幅
        _lenderer.endWidth = 0.1f;//線の幅
        //現在のチャージ時間を割って0,1で出力、補正値とする
        float t = Mathf.Clamp01(_playerShot.ChargeValue / 2f);
        //射程距離を代入
        float radius = Mathf.Lerp(6.5f, _shootRange.MaxRange, t);
        //現在の最大角度を代入
        float maxAngle = Mathf.Lerp(90f, 15f, t);
        //最大チャージかどうかのフラグ
        bool isMaxCharge = (_playerShot.ChargeValue >= 2);
        if (isMaxCharge)
        {
            //大小のピンポン
            _width = radius * Mathf.Tan(Mathf.Deg2Rad * (_shootRange.ViewAngle / 2));

        }
        else
        {
            //徐々に横幅を変える
            _width = radius * Mathf.Tan(Mathf.Deg2Rad * (maxAngle / 2));
        }


        _lenderer.positionCount = 5; //頂点の数、終点と始点をつなげるために5個用意

        Vector3 leftBottom = new Vector3(0, 0, 0);//左下
        Vector3 leftTop = new Vector3(-_width, radius, 0);//左上
        Vector3 rightTop = new Vector3(_width, radius, 0);//右上
        Vector3 rightBottom = new Vector3(0, 0, 0);//右下
        //プレイヤーの向いてる方に回転
        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, _notShootTimeDirection);

        leftBottom = rotation * leftBottom + transform.position;
        leftTop = rotation * leftTop + transform.position;
        rightTop = rotation * rightTop + transform.position;
        rightBottom = rotation * rightBottom + transform.position;

        _lenderer.SetPosition(0, leftBottom);
        _lenderer.SetPosition(1, leftTop);
        _lenderer.SetPosition(2, rightTop);
        _lenderer.SetPosition(3, rightBottom);
        _lenderer.SetPosition(4, leftBottom); // 戻る

    }

    public void UltShape(Vector3 direction)
    {
        _lenderer.startWidth = 0.1f;//線の幅
        _lenderer.endWidth = 0.1f;//線の幅
        float radius = 15;       // 射程固定
        float maxAngle = 80f;     // 前方90度以内だけ
        float width = radius * Mathf.Tan(Mathf.Deg2Rad * (maxAngle / 2));


        _lenderer.positionCount = 5; //頂点の数、終点と始点をつなげるために5個用意

        Vector3 leftBottom = new Vector3(0, 0, 0);//左下
        Vector3 leftTop = new Vector3(-width, radius, 0);//左上
        Vector3 rightTop = new Vector3(width, radius, 0);//右上
        Vector3 rightBottom = new Vector3(0, 0, 0);//右下
        //プレイヤーの向いてる方に回転
        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, direction);

        leftBottom = rotation * leftBottom + transform.position;
        leftTop = rotation * leftTop + transform.position;
        rightTop = rotation * rightTop + transform.position;
        rightBottom = rotation * rightBottom + transform.position;

        _lenderer.SetPosition(0, leftBottom);
        _lenderer.SetPosition(1, leftTop);
        _lenderer.SetPosition(2, rightTop);
        _lenderer.SetPosition(3, rightBottom);
        _lenderer.SetPosition(4, leftBottom); // 戻る


    }
}
