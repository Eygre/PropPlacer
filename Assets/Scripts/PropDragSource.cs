using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 掛在物件清單的按鈕上：從按鈕拖曳出一個道具，放到地形上。
/// </summary>
public class PropDragSource : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    const float MissDistance = 25f;//游標沒指到地面時，物件與相機的距離
    const float HoverDistance = 3f;//拖曳時浮在落點上方的高度

    [SerializeField] GameObject prefab;//要生成的預置物
    [SerializeField] LayerMask groundMask;//地面Layer
    [SerializeField] LineRenderer guideLine;//射線

    GameObject preview;//拖曳中的物件
    Vector3 dropPoint;//物件要落下的位置
    bool canPlace;//能不能放置

    void Start()
    {
        if (prefab == null || groundMask == 0 || guideLine == null || Camera.main == null)
        {
            Debug.LogError(name + ": 未設定");
        }
    }

    //生成物件
    public void OnBeginDrag(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left) return;//左鍵
        preview = Instantiate(prefab);
        Follow(e);
    }

    //物件跟隨滑鼠
    public void OnDrag(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left && preview) Follow(e);
    }

    //決定保留或刪除
    public void OnEndDrag(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left || !preview) return;

        Follow(e);//用放開瞬間的位置再算一次
        if (canPlace) preview.transform.position = dropPoint;
        else Destroy(preview);

        //關閉射線及物件引用
        guideLine.enabled = false;
        preview = null;
    }

    //更新物件位置和射線
    void Follow(PointerEventData e)
    {
        //判定射線有沒有落到地面
        Ray ray = Camera.main.ScreenPointToRay(e.position);
        bool cursorOnGround = Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, groundMask);
        float distance = MissDistance;
        if (cursorOnGround)
        {
            distance = hit.distance - HoverDistance;
        }
        preview.transform.position = ray.GetPoint(distance);

        //垂直找落點
        bool hasDrop = Physics.Raycast(preview.transform.position, Vector3.down, out RaycastHit below, Mathf.Infinity, groundMask);

        //游標和落點都要在地面上，且不在介面上或視窗外
        bool overUI = e.pointerCurrentRaycast.gameObject != null;
        bool inWindow = new Rect(0, 0, Screen.width, Screen.height).Contains(e.position);
        canPlace = cursorOnGround && hasDrop && !overUI && inWindow;

        //可放置時更新落點與指引線
        guideLine.enabled = canPlace;
        if (!canPlace) return;
        dropPoint = below.point;
        guideLine.SetPosition(0, preview.transform.position);
        guideLine.SetPosition(1, dropPoint);
    }
}