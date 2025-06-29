using UnityEngine;

public class SpecialMoveMirrorBullet : EnemyMirrorBullet
{
    [SerializeField, Header("スプライト登録")]
    private SpriteRenderer _sprite = default;

    Color _decreaseColor = new Color(0.2f, 0, 0);
    Color _plusColor = new Color(0, 0.2f, 0.2f);

    //二回撃たれたら反射する
    //一回撃つごとに弾の色変化


    public override void DecBulletHP(float chargeTime, Vector2 playerDirection)
    {
        Color currentColor = _sprite.color;
        _sprite.color = currentColor - _decreaseColor + _plusColor;

        _bulletHP -= chargeTime;
        if (_bulletHP <= 0)
        {
            _sprite.color = new Color32(25, 210, 180, 255);
            Mirror(2, playerDirection);
        }

    }

    public void ColorChange()
    {

    }
}
