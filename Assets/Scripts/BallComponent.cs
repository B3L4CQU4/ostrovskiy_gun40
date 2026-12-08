using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BallComponent : MonoBehaviour
{
	[SerializeField] private float _startVelocity = 28f;

	public void Launch(Vector3 direction)
	{
		var body = GetComponent<Rigidbody>();
		body.isKinematic = false;
		body.velocity = direction * _startVelocity;
	}
}
