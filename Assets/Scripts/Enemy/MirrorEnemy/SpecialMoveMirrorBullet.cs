using UnityEngine;

public class SpecialMoveMirrorBullet : EnemyMirrorBullet
{
    //“ñ‰ñŒ‚‚½‚ê‚½‚ç”½Ë‚·‚é
    //ˆê‰ñŒ‚‚Â‚²‚Æ‚É’e‚ÌF•Ï‰»
    

    public override void DecBulletHP(float chargeTime, Vector2 playerDirection)
    {
        _bulletHP -= chargeTime;
        if(_bulletHP <= 0)
        {
            Mirror(2,playerDirection);
        }
    }
}
