using System.Collections;
using UnityEngine;

public class GameLogic : MonoBehaviour
{
	[SerializeField] private BallComponent _ballPrefab;
	[SerializeField] private Transform _throwPoint;
	[SerializeField] private PinRack _pinRack;

	private readonly GameScore _score = new GameScore();
	private BallComponent _readyBall;

	public int TotalScore => _score.Total;
	public bool IsRolling => _readyBall == null;
	public int LastPins { get; private set; }
	public RollResult LastResult { get; private set; }

	private void Start()
	{
		PrepareBall();
	}

	public void TryThrow()
	{
		if (_readyBall == null) return;

		_readyBall.Launch(_throwPoint.forward);
		StartCoroutine(FinishRoll(_readyBall));
		_readyBall = null;
	}

	private IEnumerator FinishRoll(BallComponent ball)
	{
		float finishTime = Time.time + 5f;
		var physicsStep = new WaitForFixedUpdate();
		do
		{
			yield return physicsStep;
			_pinRack.TrackFalls();
		}
		while (Time.fixedTime < finishTime);

		ball.gameObject.SetActive(false);
		Destroy(ball.gameObject);

		LastPins = _pinRack.RemoveFallen();
		LastResult = _score.RecordRoll(LastPins);
		_pinRack.ResetPins(newFrame: LastResult != RollResult.FirstRoll);

		PrepareBall();
	}

	private void PrepareBall()
	{
		_readyBall = Instantiate(_ballPrefab, _throwPoint.position, _throwPoint.rotation);
	}
}
