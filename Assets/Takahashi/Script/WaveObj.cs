using UnityEngine;

public class WaveObj : MonoBehaviour
{
    //“G‚ª‘¶İ‚µ‚È‚¢ê‡‚Ítrue‚ğ•Ô‚·B
    public bool IsEnd()
    {
        if (gameObject)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
