using FluentAssertions;

namespace Tetris.Tests;

public class JShapeTest
{
    static List<Block> northJ =
    [
        new(new Coordinate(0, 0)),
        new(new Coordinate(0, 1)),
        new(new Coordinate(1, 1)),
        new(new Coordinate(2, 1))
    ];

    public static List<Block> eastJ =
    [
        new(new Coordinate(1, 0)),
        new(new Coordinate(1, 1)),
        new(new Coordinate(1, 2)),
        new(new Coordinate(2, 0))
    ];

    static List<Block> westJ =
    [
        new(new Coordinate(1,0)),
        new(new Coordinate(1,1)),
        new(new Coordinate(1,2)),
        new(new Coordinate(0,2))
    ];
        
    [Fact]
    public void EnsureInitialOrientationIsNorthJ()
    {
        var jShape = new JShape(new Coordinate(1, 1));
        jShape.currentOrientation = Orientation.zero;
        jShape.Blocks.Should().BeEquivalentTo(
            northJ,
            (options) => options.Excluding(Block => Block.color)
        );
    }

    public static TheoryData<Direction, List<Block>, Orientation> RotationCases => new()
    {
        { Direction.Clockwise,        eastJ, Orientation.right },
        { Direction.CounterClockwise, westJ, Orientation.left  }, 
    };
    
    [Theory]
    [MemberData(nameof(RotationCases))]
    public void rotationFindsNextOrientation(Direction direction, List<Block> desiredShape, Orientation desiredOrientation)
    {
        var jShape = new JShape(new Coordinate(1,1));
        jShape.currentOrientation = Orientation.zero;
        jShape.ActuallyRotateShape(direction);
        jShape.Blocks.Should().BeEquivalentTo(
            desiredShape,
            (options)=>options.Excluding((Block)=>Block.color)
        );
        jShape.currentOrientation.Should().Be(desiredOrientation);
    } 
}