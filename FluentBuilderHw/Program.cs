PlayerBuilder playerb = new PlayerBuilder();
Player player = playerb.SetName("hero").SetLevel(5).Build();
class Player
{
    public int level = 0;
    public string name = "joe";
    public int health;
    public Player(int lvl, string nam)
    {
        level = lvl;
        name = nam;
    }
    public Player()
    {

    }
}
class PlayerBuilder
{
    private Player player;

    public Player Build()
    {
        Player current = player;
        player = new Player();
        return current;
    }
    public PlayerBuilder SetName(string name)
    {
        player.name = name;
        return this;
    }
    public PlayerBuilder SetLevel(int level)
    {
        player.level = level;
        return this;
    }
    public PlayerBuilder Sethealth(int sethealth)
    {
        player.health = sethealth;
        return this;
    }
}