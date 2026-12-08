using UnityEngine;

public class Player : MonoBehaviour
{
	[SerializeField] private GameLogic _game;

	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
			_game.TryThrow();
	}
}
