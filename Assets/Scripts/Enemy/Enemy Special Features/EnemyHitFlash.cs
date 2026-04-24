// using System.Collections;
// using UnityEngine;

// public class EnemyHitFlash : MonoBehaviour
// {
//     [Header("Settings")]
//     [SerializeField] float fadeDuration = 0.15f; 
//     [SerializeField] SpriteRenderer sprite;

//     [Header("Optional")]
//     [ColorUsage(true, true)] [SerializeField] Color defaultFlashColor = new Color(2.5f, 2.5f, 2.5f, 1f); 
//     [ColorUsage(true, true)] [SerializeField] Color critFlashColor = new Color(3f, 0.5f, 0.5f, 1f);

//     private Coroutine routine;
//     private MaterialPropertyBlock mpb;
//     private int flashAmountID;
//     private int flashColorID;

//     private void Awake()
//     {
//         if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
        
//         mpb = new MaterialPropertyBlock();
//         flashAmountID = Shader.PropertyToID("_FlashAmount");
//         flashColorID = Shader.PropertyToID("_FlashColor");
//     }

//     public void Play()
//     {
//         PlayFlash(defaultFlashColor);
//     }

//     public void PlayCrit()
//     {
//         PlayFlash(critFlashColor);
//     }

//     private void PlayFlash(Color colorToFlash)
//     {
//         if (sprite == null) return;

//         sprite.GetPropertyBlock(mpb);
//         mpb.SetColor(flashColorID, colorToFlash);
//         sprite.SetPropertyBlock(mpb);

//         if (routine != null) StopCoroutine(routine);
//         routine = StartCoroutine(FlashRoutine());
//     }

//     IEnumerator FlashRoutine()
//     {
//         SetFlashAmount(1f);
//         yield return new WaitForSeconds(0.02f); 

//         float elapsed = 0f;
//         while (elapsed < fadeDuration)
//         {
//             elapsed += Time.deltaTime;
//             float currentAmount = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
//             SetFlashAmount(currentAmount);
//             yield return null; 
//         }

//         SetFlashAmount(0f);
//     }

//     private void SetFlashAmount(float amount)
//     {
//         sprite.GetPropertyBlock(mpb);
//         mpb.SetFloat(flashAmountID, amount);
//         sprite.SetPropertyBlock(mpb);
//     }

//     private void OnDisable()
//     {
//         if (routine != null) StopCoroutine(routine);
//         SetFlashAmount(0f);
//     }
// }

using UnityEngine;

public class EnemyHitFlash : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float fadeDuration = 0.15f; 
    [SerializeField] SpriteRenderer sprite;

    [Header("Colors")]
    [ColorUsage(true, true)] [SerializeField] Color defaultFlashColor = new Color(2.5f, 2.5f, 2.5f, 1f); 

    private void Awake()
    {
        sprite ??= GetComponentInChildren<SpriteRenderer>();
    }

    public void Play()
    {
        if (EnemyFlashSystem.Instance != null && sprite != null)
        {
            EnemyFlashSystem.Instance.Register(sprite, fadeDuration, defaultFlashColor);
        }
    }

    private void OnDisable()
    {
        if (EnemyFlashSystem.Instance != null && sprite != null)
        {
            EnemyFlashSystem.Instance.Unregister(sprite);
        }
    }

    public void ResetFlash()
    {
        if (EnemyFlashSystem.Instance != null && sprite != null)
        {
            EnemyFlashSystem.Instance.ResetSprite(sprite);
        }
    }
}