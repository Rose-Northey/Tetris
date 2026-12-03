using FluentAssertions;

namespace Tetris.Tests;

public class ShapesOnGridTests
{
    [Fact]
    public void LongShapeShouldRotateWhenAgainstLeftWall()
    {
        List<Block> desiredBlocks =
        [
            new (new Coordinate(0,2)),
            new (new Coordinate(1,2)),
            new (new Coordinate(2,2)),
            new (new Coordinate(3,2))
        ];
        var nXSquaresAcrossInWindow = 10;
        var nYSquaresAcrossInWindow = 10;
        var nGridSquaresAcross = 4;
        var shapeLocation = new Coordinate(2,2);
        var fallingShape = new LongShape(shapeLocation);
        fallingShape.ActuallyRotateShape(Direction.Clockwise);
        fallingShape.ActuallyTranslateShape(new Coordinate(-2,0));
        List<Block> settledBlocks = new List<Block>();
        var myGrid = new ShapesOnGrid(
            nXSquaresAcrossInWindow * Settings.BlockInPixels.width, 
            nYSquaresAcrossInWindow * Settings.BlockInPixels.height,
            fallingShape,
            settledBlocks,
            nGridSquaresAcross,
            nGridSquaresAcross
            );
        myGrid.rotateFallingShape(Direction.Clockwise);
        fallingShape.currentOrientation.Should().Be(Orientation.two);
        fallingShape.Blocks.Should()
            .BeEquivalentTo(desiredBlocks, (options) => options.Excluding((Block => Block.color)));
    }
    
    //things I need to do this test:
    //I need to know how many Blocks are up and across
    //I need to know where the other Blocks are
    //Falling Shape and Location
    //I don't need to know how it translates into the window dimentions
    //I just need to have the grid and draw it using another class
    
}