using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Camera))]
public class TopDownCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Tilemap ground;

    private Camera view;

    private void Awake()
    {
        view = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        BoundsInt cells = ground.cellBounds;
        Vector3 min = ground.CellToWorld(cells.min);
        Vector3 max = ground.CellToWorld(cells.max);
        Vector3 center = (min + max) * 0.5f;
        float limitX = Mathf.Max(0f, (max.x - min.x) * 0.5f - view.orthographicSize * view.aspect);
        float limitY = Mathf.Max(0f, (max.y - min.y) * 0.5f - view.orthographicSize);

        transform.position = new Vector3(
            Mathf.Clamp(target.position.x, center.x - limitX, center.x + limitX),
            Mathf.Clamp(target.position.y, center.y - limitY, center.y + limitY),
            transform.position.z);
    }
}
