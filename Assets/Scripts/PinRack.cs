using System.Collections.Generic;
using UnityEngine;

public class PinRack : MonoBehaviour
{
	[SerializeField] private BoxCollider _lane;

	private readonly HashSet<Rigidbody> _fallen = new HashSet<Rigidbody>();
	private Rigidbody[] _pins;
	private Pose[] _startingPoses;

	private void Awake()
	{
		_pins = GetComponentsInChildren<Rigidbody>();
		_startingPoses = new Pose[_pins.Length];
		for (int i = 0; i < _pins.Length; i++)
			_startingPoses[i] = new Pose(_pins[i].position, _pins[i].rotation);
	}

	public void TrackFalls()
	{
		var lane = _lane.bounds;
		foreach (var pin in _pins)
		{
			if (!pin.gameObject.activeSelf || _fallen.Contains(pin)) continue;

			var position = pin.position;
			var footprint = new Vector3(position.x, lane.center.y, position.z);
			bool offLane = position.y < lane.min.y || !lane.Contains(footprint);
			bool tipped = Vector3.Angle(pin.rotation * Vector3.up, Vector3.up) >= 45f;
			if (offLane || tipped)
				_fallen.Add(pin);
		}
	}

	public int RemoveFallen()
	{
		int count = _fallen.Count;
		foreach (var pin in _fallen)
			pin.gameObject.SetActive(false);
		_fallen.Clear();
		return count;
	}

	public void ResetPins(bool newFrame)
	{
		for (int i = 0; i < _pins.Length; i++)
		{
			var pin = _pins[i];
			if (!newFrame && !pin.gameObject.activeSelf) continue;

			var startingPose = _startingPoses[i];
			pin.transform.SetPositionAndRotation(startingPose.position, startingPose.rotation);
			pin.gameObject.SetActive(true);
			pin.velocity = Vector3.zero;
			pin.angularVelocity = Vector3.zero;
			pin.Sleep();
		}
	}
}
