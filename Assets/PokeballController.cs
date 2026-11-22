using UnityEngine;

public class PokeballController : MonoBehaviour
{
    private Rigidbody rb;
    private ParticleSystem captureEffect;
    private bool isCaptured = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        captureEffect = GetComponent<ParticleSystem>();
    }

    // 由產生器呼叫，給予精靈球「向右上方」的拋出力道
    public void Throw(Vector3 force)
    {
        if (rb != null)
        {
            rb.AddForce(force);
        }
    }

    // 碰撞偵測
    private void OnCollisionEnter(Collision collision)
    {
        if (isCaptured) return;

        // 如果撞到 Tag 為 Pokemon 的物件
        if (collision.gameObject.CompareTag("Pokemon"))
        {
            isCaptured = true;

            // 1. 讓精靈球停在原地（取消物理重力與速度）
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;

            // 2. 播放收服粒子特效
            if (captureEffect != null)
            {
                captureEffect.Play();
            }

            // 3. 讓寶可夢消失（模擬被收進球裡）
            collision.gameObject.SetActive(false);

            Debug.Log("成功收服寶可夢！");
        }
    }
}