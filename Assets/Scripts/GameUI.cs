using UnityEngine;

public class GameUI : MonoBehaviour
{
	[SerializeField] private GameLogic _game;

	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect(12, 12, 210, 84), GUI.skin.box);
		GUILayout.Label($"Очки: {_game.TotalScore}");
		if (_game.IsRolling)
			GUILayout.Label("Идёт бросок…");
		else
		{
			GUILayout.Label($"Сбито за бросок: {_game.LastPins}");
			if (_game.LastResult == RollResult.Strike)
				GUILayout.Label("Страйк!");
			else if (_game.LastResult == RollResult.Spare)
				GUILayout.Label("Спэр!");
		}
		GUILayout.EndArea();
	}
}
