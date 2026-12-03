using System.Collections;
using UnityEngine;

public class SpawnJumpHigherController : MonoBehaviour
{
    public GameObject appearEffect;
    public JumpHigherController jumpHigherPrefab;
    public JumpHigherController initialItem;
    public float waitTime = 10f;

    private JumpHigherController currentItem;
    private bool isRespawning;

    private void Start()
    {
        currentItem = initialItem;

        if (currentItem == null)
        {
            SpawnItem();
        }
    }

    private void Update()
    {
        if (isRespawning || currentItem == null || !currentItem.disappearBool)
        {
            return;
        }

        isRespawning = true;
        StartCoroutine(Respawn());
    }

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(waitTime);

        if (appearEffect != null)
        {
            GameObject appearEffectTmp = Instantiate(appearEffect, transform.position, Quaternion.identity);
            yield return new WaitForSeconds(0.5f);
            Destroy(appearEffectTmp);
        }
        
        SpawnItem();
        isRespawning = false;
    }

    private void SpawnItem()
    {
        currentItem = Instantiate(
            jumpHigherPrefab,
            transform.position,
            Quaternion.identity
        );
    }
}