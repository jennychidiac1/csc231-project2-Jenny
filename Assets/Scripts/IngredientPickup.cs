using UnityEngine;

public enum IngredientType
{
    VoodooDoll, ZombieHand, Feather, Jewelry, MandrakeRoot,
    AmethystCluster, Frostglass, Verdantite, Emberstone, Deepglow
}
public class IngredientPickup : MonoBehaviour
{
    [SerializeField] private IngredientType type;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerHealth>() == null) return;
        IngredientInventory.Instance.Add(type);
        AudioManager.Instance.PlayCollect();
        Effects.Instance.PickupSparkle(transform.position);
        Destroy(gameObject);
    }
}