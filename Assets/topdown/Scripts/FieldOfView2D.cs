using System.Collections;
using UnityEngine;

public class FieldOfView2D : MonoBehaviour
{
    [SerializeField, Min(0f)] private float radius = 4f;
    [SerializeField, Range(0f, 360f)] private float angle = 90f;
    [SerializeField] private LayerMask targetMask;
    [SerializeField] private LayerMask obstacleMask;

    public float Radius => radius;
    public float Angle => angle;
    public Vector2 Facing => -transform.up;
    public Collider2D VisiblePlayer { get; private set; }
    public bool CanSeePlayer => VisiblePlayer != null;

    private void OnEnable()
    {
        StartCoroutine(FovRoutine());
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        VisiblePlayer = null;
    }

    private IEnumerator FovRoutine()
    {
        var wait = new WaitForSeconds(0.2f);
        while (true)
        {
            VisiblePlayer = FindVisiblePlayer();
            yield return wait;
        }
    }

    private Collider2D FindVisiblePlayer()
    {
        Vector2 center = transform.position;
        Collider2D player = Physics2D.OverlapCircle(center, radius, targetMask);
        if (player == null)
            return null;

        Vector2 toPlayer = (Vector2)player.bounds.center - center;
        float distance = toPlayer.magnitude;
        if (distance > radius || Vector2.Angle(Facing, toPlayer) > angle / 2f)
            return null;

        if (distance > 0f && Physics2D.Raycast(center, toPlayer, distance, obstacleMask))
            return null;

        return player;
    }
}
