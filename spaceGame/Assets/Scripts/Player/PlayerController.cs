using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Move Settings")]
    [SerializeField] float moveSpeed = 6f;

    [Header("Control Settings")]
    [SerializeField] bool allowDrag = true;
    [SerializeField] bool allowKeyboard = true;

    Rigidbody2D _rb;
    Vector2 _input;
    bool _isDragging = false;
    Vector3 _mouseOffset;

    Vector2 clampMin;
    Vector2 clampMax;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        Camera cam = Camera.main;
        Vector3 bottomLeft = cam.ScreenToWorldPoint(new Vector3(0, 0, 0));
        Vector3 topRight = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0));

        clampMin = bottomLeft;
        clampMax = topRight;

        float margin = 0.5f;
        clampMin += Vector2.one * margin;
        clampMax -= Vector2.one * margin;
    }

    void Update()
    {
        if (allowKeyboard && !_isDragging)
        {
            _input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;
        }
        else
        {
            _input = Vector2.zero;
        }

        if (allowDrag)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                mousePos.z = 0f;

                Collider2D hit = Physics2D.OverlapPoint(mousePos);
                if (hit != null && hit.gameObject == gameObject)
                {
                    _isDragging = true;
                    _mouseOffset = transform.position - mousePos;
                }
            }

            if (Input.GetMouseButtonUp(0))
                _isDragging = false;

            if (_isDragging)
            {
                Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                mousePos.z = 0f;
                Vector3 targetPos = mousePos + _mouseOffset;

                transform.position = Vector3.Lerp(transform.position, targetPos, 0.25f);
            }
        }

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, clampMin.x, clampMax.x);
        pos.y = Mathf.Clamp(pos.y, clampMin.y, clampMax.y);
        transform.position = pos;
    }

    void FixedUpdate()
    {
    #if UNITY_6000_0_OR_NEWER
            if (!_isDragging)
                _rb.linearVelocity = _input * moveSpeed;
            else
                _rb.linearVelocity = Vector2.zero;
    #else
            if (!_isDragging)
                _rb.velocity = _input * moveSpeed;
            else
                _rb.velocity = Vector2.zero;
    #endif
    }
}
