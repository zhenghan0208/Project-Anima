
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class IceBlock : MonoBehaviour
{
    [Header("Rigidbody")]
    public Rigidbody rb;

    [Header("Hit Me Animation")]
    public GameObject hitMeSprite;

    [Header("Melt Settings")]
    public float meltTime = 3f;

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
            rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;

        if (hitMeSprite != null)
            hitMeSprite.SetActive(true);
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

        // 关闭 Hit Me Sprite
        if (hitMeSprite != null)
            hitMeSprite.SetActive(false);

        // 开始掉落
        rb.isKinematic = false;
        rb.useGravity = true;

        // 从被攻击的这一刻开始计算融化时间
        StartCoroutine(MeltRoutine());
    }

    IEnumerator MeltRoutine()
    {
        yield return new WaitForSeconds(meltTime);

        RespawnIceBlock();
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

        // 通知 Pressure Plates 移除当前 Ice Block
        PressurePlate[] pressurePlates =
            FindObjectsByType<PressurePlate>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (PressurePlate plate in pressurePlates)
        {
            if (plate != null)
                plate.RemoveIceBlock(this);
        }

        // 生成新的 Ice Block
        if (iceBlockPrefab != null && respawnPoint != null)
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

        Destroy(gameObject);
    }
}