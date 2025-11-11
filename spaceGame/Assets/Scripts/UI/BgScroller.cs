using UnityEngine;

public class BGScroller : MonoBehaviour
{
    public float scrollSpeed = 0.05f;

    private Material _mat;
    private Vector2 _offset;

    void Start()
    {
        _mat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        _offset.y += scrollSpeed * Time.deltaTime;
        _mat.mainTextureOffset = _offset;
    }
}
