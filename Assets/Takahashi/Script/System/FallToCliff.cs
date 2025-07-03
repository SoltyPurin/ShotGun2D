using UnityEngine;

public class FallToCliff : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision == null) return;

        EntityFall entityFall = collision.GetComponent<EntityFall>();

        if (entityFall == null) return;

        entityFall.Fall();
    }
}
