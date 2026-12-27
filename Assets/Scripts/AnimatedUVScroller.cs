using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class AnimatedUVScroller : MonoBehaviour
{
    [SerializeField] private Vector2 scrollSpeed = new Vector2(0.08f, 0.14f);
    private Material _mat;
    private Vector2 _offset;

    private void Awake()
    {
        _mat = GetComponent<Renderer>().material;
    }

    private void Update()
    {
        _offset += scrollSpeed * Time.deltaTime;
        _mat.SetTextureOffset("_BaseMap", _offset);

        if (_mat.HasProperty("_BumpMap"))
        {
            _mat.SetTextureOffset("_BumpMap", _offset * 0.7f);
        }
    }
}