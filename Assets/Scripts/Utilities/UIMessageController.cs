using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIMessageController : MonoBehaviour
{
    [SerializeField] private GameObject[] messages;
    [SerializeField] private Button[] heads;

    void Start()
    {
        for (int i = 0; i < heads.Length; i++)
        {
            int index = i;
            heads[i].onClick.AddListener(() => ShowMessage(index));
        }

        if (heads.Length > 0 && messages.Length > 0)
        {
            ShowMessage(0);
        }
    }

    public void ShowMessage(int index)
    {
        for (int i = 0; i < messages.Length; i++)
        {
            messages[i].SetActive(i == index);
        }

        if (index >= 0 && index < heads.Length)
        {
            heads[index].Select();
        }
    }
}