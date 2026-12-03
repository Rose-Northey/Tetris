namespace Tetris;

public class ZShape: JLSTZSShape
{
    public ZShape(Coordinate center) : base(center)
    {
    }

    protected override void CreateShape()
    {
        var Block1 = new Block(new Coordinate(center.x - 1, center.y - 1));
        var Block2 = new Block(center with { y = center.y - 1 });
        var Block3 = new Block(center);
        var Block4 = new Block(center with { x = center.x + 1 });
        
        Blocks.AddRange(Block1, Block2, Block3, Block4);
    }
}