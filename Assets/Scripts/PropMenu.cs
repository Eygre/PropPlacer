using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 點選場景中的物件，在旁邊顯示刪除按鈕。
/// </summary>
public class PropMenu : MonoBehaviour
{
    [SerializeField] Button deleteButton;

    GameObject selected;//目前選到的物件
    int propLayer;//物件Layer
    int clickMask;//射線遮罩

    void Start()
    {
        propLayer = LayerMask.NameToLayer("Prop");
        clickMask = LayerMask.GetMask("Prop", "Ground");

        if (deleteButton == null || propLayer < 0 || Camera.main == null)
            Debug.LogError(name + ": 未設定");

        deleteButton.onClick.AddListener(Delete);
        deleteButton.gameObject.SetActive(false);
    }

    void Update()
    {
        //點在UI時不處理
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject()) Select();

        //每幀更新位置
        if (selected != null)
            deleteButton.transform.position = Camera.main.WorldToScreenPoint(selected.transform.position + Vector3.up);
    }

    //點到道具就選取，點其他地方就關閉選單
    void Select()
    {
        //檢測射線有沒有打到東西
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        bool hitSomething = Physics.Raycast(ray, out hit, Mathf.Infinity, clickMask);

        //判定打到甚麼
        bool hitProp = false;
        if (hitSomething)
        {
            hitProp = hit.collider.gameObject.layer == propLayer;
        }

        selected = hitProp ? hit.collider.transform.root.gameObject : null;
        deleteButton.gameObject.SetActive(hitProp);
    }

    void Delete()
    {
        Destroy(selected);
        selected = null;
        deleteButton.gameObject.SetActive(false);
    }
}