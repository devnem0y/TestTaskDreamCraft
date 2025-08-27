using UnityEngine;

public class LineRendererController : MonoBehaviour
{
    [SerializeField] private LineRenderer _line;
    [SerializeField] private Material _material;

    public void Init(int lineCount)
    {
        _line.useWorldSpace = true;
        _line.startWidth = .02f;
        _line.endWidth = .02f;
        _line.material = _material;
        _line.startColor = Color.red;
        _line.endColor = Color.red;
        _line.positionCount = lineCount * 2;
    }

    public void Draw(Vector3 endPoint)
    {
        _line.SetPosition(0, transform.position);
        _line.SetPosition(1, endPoint);
    }
    
    public void Draw(int index, Vector3 endPoint)
    {
        var pointIndex = index * 2;
        _line.SetPosition(pointIndex, transform.position);
        _line.SetPosition(pointIndex + 1, endPoint);
    }
}