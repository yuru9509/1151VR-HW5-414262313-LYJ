using UnityEngine;
using UnityEngine.InputSystem; // 支援 Unity 6 新版輸入系統

public class PokeballGenerator : MonoBehaviour
{
    [Header("精靈球 Prefab")]
    public GameObject pokeballPrefab;

    [Header("由左至右的拋出力道 (X=向右, Y=向上)")]
    public Vector3 throwForce = new Vector3(450f, 250f, 0f);

    void Update()
    {
        bool triggerThrow = false;

        // 偵測滑鼠左鍵點擊 或 空白鍵按下
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            triggerThrow = true;
        }
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            triggerThrow = true;
        }

        if (triggerThrow && pokeballPrefab != null)
        {
            // 在訓練家手邊的位置生成精靈球
            GameObject ball = Instantiate(pokeballPrefab, transform.position, Quaternion.identity);

            // 呼叫拋出函式，讓球由左至右飛向寶可夢
            PokeballController controller = ball.GetComponent<PokeballController>();
            if (controller != null)
            {
                controller.Throw(throwForce);
            }
        }
    }
}