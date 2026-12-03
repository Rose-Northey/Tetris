using FluentAssertions;

namespace Tetris.Tests;

public class ZShapeTests
{
        
    private readonly List<Block> north =
    [
        new(new Coordinate(0,0)),
        new(new Coordinate(1,0)),
        new(new Coordinate(1,1)),
        new(new Coordinate(2,1))
    ];

    private static readonly List<Block> east =
    [
        new(new Coordinate(1,1)),
        new(new Coordinate(1,2)),
        new(new Coordinate(2,0)),
        new(new Coordinate(2,1))
    ];

    private static readonly List<Block> west =
    [
        new(new Coordinate(1,0)),
        new(new Coordinate(1,1)),
        new(new Coordinate(0,1)),
        new(new Coordinate(0,2))
    ];

    [Fact]
    public void InitialShapeIsNorth()
    {
        Shape myZShape = new ZShape(new Coordinate(1, 1));
        myZShape.Blocks.Should().BeEquivalentTo(
            north,
            options => options.Excluding(Block => Block.color));
    }

    public static TheoryData<Direction, List<Block>, Orientation> RotationCases = new()
    {
        { Direction.Clockwise, east, Orientation.right },
        { Direction.CounterClockwise, west, Orientation.left }
    };

    [Theory]
    [MemberData(nameof(RotationCases))]
    public void RotatesToOrientation(Direction rotation, List<Block> desiredBlocks, Orientation desiredOrientation)
    {
        Shape myZShape = new ZShape(new Coordinate(1, 1));
        myZShape.ActuallyRotateShape(rotation);
        myZShape.Blocks.Should().BeEquivalentTo(
            desiredBlocks,
            options => options.Excluding(Block => Block.color)
        );
        myZShape.currentOrientation.Should().Be(desiredOrientation);
    }
}