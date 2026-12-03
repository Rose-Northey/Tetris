using System.Runtime.InteropServices;
using FluentAssertions;

namespace Tetris.Tests;

public class LongShapeTest
{
    [Fact]
    public void EnsureZeroOrientationIsHorizontal()
    {
        //on a 4x4 grid, 0 at top left, center is at 2,2
        List<Block> desiredBlocks =
        [
            new (new Coordinate(0, 1)),
            new (new Coordinate(1, 1)),
            new (new Coordinate(2, 1)),
            new (new Coordinate(3, 1))
        ];
        
        var longShape = new LongShape(new Coordinate(2, 2));
        longShape.currentOrientation = Orientation.zero;
        longShape.Blocks.Should().BeEquivalentTo(
            desiredBlocks,
            (options)=>options.Excluding((Block)=>Block.color)
            );
    }

    //TODO: fix other shapes initial orientations 
    
    [Theory]
    [InlineData(Direction.Clockwise, 2, Orientation.right)]
    [InlineData(Direction.CounterClockwise, 1, Orientation.left)]
    public void rotationFindsNextOrientation(Direction direction, int desiredBlockX, Orientation desiredOrientation)
    {
        List<Block> desiredBlocks =
        [
            new (new Coordinate(desiredBlockX, 0)),
            new (new Coordinate(desiredBlockX, 1)),
            new (new Coordinate(desiredBlockX, 2)),
            new (new Coordinate(desiredBlockX, 3))
        ];
        var longShape = new LongShape(new Coordinate(2, 2));
        longShape.currentOrientation = Orientation.zero;
        longShape.ActuallyRotateShape(direction);
        longShape.Blocks.Should().BeEquivalentTo(
            desiredBlocks,
            (options)=>options.Excluding((Block)=>Block.color)
        );
        longShape.currentOrientation.Should().Be(desiredOrientation);
    } 
}