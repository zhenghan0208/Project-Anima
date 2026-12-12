
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class IceBlock : MonoBehaviour
{
    [Header("Rigidbody")]
    public Rigidbody rb;

    [Header("Hit Me Animation")]
    public GameObject hitMeSprite;

    [Header("Respawn")]
    public GameObject iceBlockPrefab;
    public Transform respawnPoint;

    [Header("Fall Destroy")]
    public bool enableFallDestroy = true;
    public float destroyHeight = -10f;

    private bool isReleased;
    private bool isMelting;

    void Awake()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

        rb.isKinematic = true;
        rb.useGravity = false;

        // 初始显示 Hit Me Sprite
        if (hitMeSprite != null)
        {
            hitMeSprite.SetActive(true);
        }
    }

    void Update()
    {
        // 检查是否掉落到指定高度
        if (enableFallDestroy &&
            isReleased &&
            !isMelting &&
            transform.position.y <= destroyHeight)
        {
            RespawnIceBlock();
        }
    }

    public void TakeDamage()
    {
        if (isReleased || isMelting)
            return;

        isReleased = true;

        // 关闭 Hit Me Sprite Animation
        if (hitMeSprite != null)
        {
            hitMeSprite.SetActive(false);
        }

        rb.isKinematic = false;
        rb.useGravity = true;
    }

    public void StartMelting()
    {
        if (isMelting)
            return;

        RespawnIceBlock();
    }

    void RespawnIceBlock()
    {
        if (isMelting)
            return;

        isMelting = true;

        // 通知 Pressure Plate 移除当前 Ice Block
        PressurePlate[] pressurePlates =
            FindObjectsByType<PressurePlate>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (PressurePlate plate in pressurePlates)
        {
            plate.RemoveIceBlock(this);
        }

        // 生成新的 Ice Block
        if (iceBlockPrefab != null &&
            respawnPoint != null)
        {
            Instantiate(
                iceBlockPrefab,
                respawnPoint.position,
                respawnPoint.rotation
            );
        }
        else
        {
            Debug.LogWarning(
                "IceBlock: Prefab or Respawn Point is missing!"
            );
        }

        // 删除旧 Ice Block
        Destroy(gameObject);
    }
}