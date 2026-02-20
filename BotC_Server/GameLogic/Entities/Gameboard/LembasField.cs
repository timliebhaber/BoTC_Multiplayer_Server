namespace BotC_Server.GameLogic.Entities.Gameboard;
public class LembasField
{
  public  int[] position { get; set; }
  public  int amount { get; set; }

  public LembasField(int[] _position, int _amount)
  {
     position = _position;
     amount = _amount;
  }

  public void TakeLembas()
  {
     if (amount > 0)
     {
        amount--;
     } 
  }
}
