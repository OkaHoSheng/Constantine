using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    // เปลี่ยนเป็น [SerializeField] เพื่อให้สามารถลาก Script มาใส่ใน Inspector ได้
    [SerializeField] private CameraSwitcher cameraSwitcher;

    // ลบฟังก์ชัน Start() ออกไปเลย

    private void OnTriggerEnter(Collider other)
    {
        // ตรวจสอบว่าผู้ที่ชนคือ Player และมีการเชื่อมต่อ CameraSwitcher แล้ว
        if (other.CompareTag("Player") && cameraSwitcher != null)
        {
            cameraSwitcher.SwitchToDefaultView();
            Debug.Log("สลับกล้องกลับสำเร็จ!");

            // (ทางเลือก) ปิด Trigger ของเป้าหมาย เพื่อไม่ให้สลับซ้ำ
            // GetComponent<Collider>().enabled = false; 
        }
        else if (cameraSwitcher == null)
        {
            Debug.LogError("ERROR: CameraSwitcher Reference is missing in GoalTrigger Inspector!");
        }
    }
}