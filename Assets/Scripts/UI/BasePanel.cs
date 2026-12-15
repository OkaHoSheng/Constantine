using UnityEngine;


public abstract class BasePanel : MonoBehaviour
{
    
    protected RectTransform rectTransform;


    protected virtual void Awake()
    {
       
        rectTransform = GetComponent<RectTransform>();

        if (gameObject.activeSelf)
        {
            gameObject.SetActive(false);
        }
    }


    public virtual void OnOpen()
    {
        
        gameObject.SetActive(true);

        
        // 可以在此处添加通用的入场动画逻辑
    }


    public virtual void OnClose()
    {
        // 隐藏 GameObject
        gameObject.SetActive(false);
        
    }


}