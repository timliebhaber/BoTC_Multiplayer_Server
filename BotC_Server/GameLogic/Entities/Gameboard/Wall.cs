namespace BotC_Server.GameLogic.Entities.Gameboard;

public class Wall
{
    public int[] Tile1 { get; set; }
    public int[] Tile2 { get; set; }

    public Wall(int[] tile1, int[] tile2)
    {
        Tile1 = tile1;
        Tile2 = tile2;
    }
    public override bool Equals(object obj)
    {
        if (!(obj is Wall other))
            return false;

        return this.Tile1.SequenceEqual(other.Tile1) && this.Tile2.SequenceEqual(other.Tile2);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + Tile1.Sum();
            hash = hash * 23 + Tile2.Sum();
            return hash;
        }
    }
}
