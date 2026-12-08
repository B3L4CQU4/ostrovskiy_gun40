public enum RollResult { FirstRoll, OpenFrame, Strike, Spare }

public class GameScore
{
	private int? _firstRollPins;
	private int _bonusesOnNextRoll;
	private int _bonusesOnFollowingRoll;

	public int Total { get; private set; }

	public RollResult RecordRoll(int pins)
	{
		Total += pins * (1 + _bonusesOnNextRoll);
		_bonusesOnNextRoll = _bonusesOnFollowingRoll;
		_bonusesOnFollowingRoll = 0;

		if (_firstRollPins.HasValue)
		{
			bool spare = _firstRollPins.Value + pins == 10;
			_firstRollPins = null;
			if (spare)
			{
				_bonusesOnNextRoll++;
				return RollResult.Spare;
			}
			return RollResult.OpenFrame;
		}

		if (pins == 10)
		{
			_bonusesOnNextRoll++;
			_bonusesOnFollowingRoll = 1;
			return RollResult.Strike;
		}

		_firstRollPins = pins;
		return RollResult.FirstRoll;
	}
}
