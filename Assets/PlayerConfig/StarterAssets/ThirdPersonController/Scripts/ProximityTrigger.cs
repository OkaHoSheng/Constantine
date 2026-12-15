using UnityEngine;

public class ProximityTrigger : MonoBehaviour
{
    // ตัวแปรสำหรับเชื่อมต่อ Script ควบคุมกล้องใน Inspector
    [SerializeField] private CameraSwitcher cameraSwitcher;

    private bool playerIsInside = false; // สถานะว่าผู้เล่นอยู่ในระยะหรือไม่

    void Update()
    {
        // 1. ตรวจสอบว่าผู้เล่นอยู่ในระยะ (playerIsInside = true)
        // 2. ตรวจสอบว่ากล้องยังไม่ได้อยู่ในโหมด Top View (!cameraSwitcher.IsTopViewActive)
        // 3. ตรวจสอบการกดปุ่ม 'E'
        if (playerIsInside && !cameraSwitcher.IsTopViewActive && Input.GetKeyDown(KeyCode.E))
        {
            // สั่งให้ CameraSwitcher สลับกล้อง
            cameraSwitcher.SwitchToTopView();

            // ล็อกไม่ให้กด E ซ้ำจนกว่าจะสลับกลับ (Optional: หากต้องการให้กดได้ครั้งเดียว)
            // playerIsInside = false; 

            Debug.Log("กด E สำเร็จ! เข้าสู่ภารกิจ");
        }
    }

    // เมื่อ Player เดินเข้า Trigger Zone (Is Trigger ต้องถูกติ๊ก)
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsInside = true;
            Debug.Log("Player เข้าสู่ระยะทำการ: สามารถกด E ได้");
        }
    }

    // เมื่อ Player เดินออกจาก Trigger Zone
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsInside = false;
            Debug.Log("Player ออกจากระยะทำการ: ไม่สามารถกด E ได้");
        }
    }
}