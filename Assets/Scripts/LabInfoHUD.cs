using UnityEngine;

public class LabInfoHUD : MonoBehaviour
{
    private void OnGUI()
    {
        GUI.Box(new Rect(10, 10, 540, 140), "LAB C8 - PREFABS DEMO");
        GUI.Label(new Rect(20, 40, 520, 20), "- Lab 1: Prefab Enemy đã có trong Assets/Prefabs/Enemy.prefab");
        GUI.Label(new Rect(20, 60, 520, 20), "- Lab 2: Scene có nhiều instance Enemy với Position/Scale khác nhau");
        GUI.Label(new Rect(20, 80, 520, 20), "- Lab 4/5: Có Nested Prefab Player->Gun và Variants EnemyFast/EnemyStrong");
        GUI.Label(new Rect(20, 100, 520, 20), "- Lab 6: Nhấn SPACE để spawn Enemy (đang tự spawn theo interval)");
        GUI.Label(new Rect(20, 120, 520, 20), "- Lab 3: Dùng menu LABC8/Apply Lab3 Prefab Update để cập nhật Prefab gốc");
    }
}
