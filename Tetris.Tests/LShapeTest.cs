using System.Collections;
using FluentAssertions;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using Raylib_cs;

namespace Tetris.Tests;

public class LShapeTest
{
    static List<Block> north =
    [
        new(new Coordinate(0, 1)),
        new(new Coordinate(1, 1)),
        new(new Coordinate(2, 1)),
        new(new Coordinate(2, 0))
    ];

    public static List<Block> east =
    [
        new(new Coordinate(1, 0)),
        new(new Coordinate(1, 1)),
        new(new Coordinate(1, 2)),
        new(new Coordinate(2, 2))
    ];

    static List<Block> west =
    [
        new(new Coordinate(1, 0)),
        new(new Coordinate(1, 1)),
        new(new Coordinate(1, 2)),
        new(new Coordinate(0, 0))
    ];
        
    [Fact]
    public void EnsureInitialOrientationIsNorthL()
    {
        var lShape = new LShape(new Coordinate(1, 2));
        lShape.currentOrientation = Orientation.zero;
            lShape.Blocks.Should().BeEquivalentTo(
                north,
                (options) => options.Excluding(Block => Block.color)
            );
    }

    public static TheoryData<Direction, List<Block>, Orientation> RotationCases => new()
    {
        { Direction.Clockwise,        east, Orientation.right },
        { Direction.CounterClockwise, west, Orientation.left  }, 
    };
    
    [Theory]
    [MemberData(nameof(RotationCases))]
    public void rotationFindsNextOrientation(Direction direction, List<Block> desiredShape, Orientation desiredOrientation)
    {
        var longShape = new LShape(new Coordinate(1,1));
        longShape.currentOrientation = Orientation.zero;
        longShape.Rotate(direction);
        longShape.Blocks.Should().BeEquivalentTo(
            desiredShape,
            (options)=>options.Excluding((Block)=>Block.color)
        );
        longShape.currentOrientation.Should().Be(desiredOrientation);
    } 
}