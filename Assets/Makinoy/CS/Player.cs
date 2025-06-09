using UnityEngine;

public class Player : MonoBehaviour
{
    Vector2 _nextPos;
    void Update()
    {

            if (Input.GetKeyDown(KeyCode.D))
            {
                _nextPos = transform.position;
                _nextPos = new Vector2(_nextPos.x + 1, _nextPos.y);
                transform.position = _nextPos;
            }
            if (Input.GetKeyDown(KeyCode.A))
            {
                _nextPos = transform.position;
                _nextPos = new Vector2(_nextPos.x - 1, _nextPos.y);
                transform.position = _nextPos;
            }
            
    }

}
