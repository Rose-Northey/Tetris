using FluentAssertions;

namespace Tetris.Tests;

public class ShapesOnGridTests
{
    [Fact]
    public void LongShapeShouldRotateWhenAgainstLeftWall()
    {
        List<Block> desiredBlocks =
        [
            new(new Coordinate(0, 2)),
            new(new Coordinate(1, 2)),
            new(new Coordinate(2, 2)),
            new(new Coordinate(3, 2))
        ];

        var nGridSquaresAcross = 4;
        var shapeLocation = new Coordinate(2, 2);
        var fallingShape = new LongShape(shapeLocation);
        fallingShape.Rotate(Direction.Clockwise);
        fallingShape.Translate(new Coordinate(-2, 0));
        List<Block> settledBlocks = new List<Block>();
        var myGrid = new ShapesOnGrid(
            fallingShape,
            settledBlocks,
            nGridSquaresAcross,
            nGridSquaresAcross
        );
        myGrid.rotateFallingShape(Direction.Clockwise);
        fallingShape.currentOrientation.Should().Be(Orientation.two);
        fallingShape.Blocks.Should()
            .BeEquivalentTo(desiredBlocks, options => options.Excluding(block => block.color));
    }

    public static TheoryData<List<Block>, Shape> EastCases = new()
    {
        {
            [
                new Block(new Coordinate(0, 1)),
                new Block(new Coordinate(1, 1)),
                new Block(new Coordinate(2, 1)),
                new Block(new Coordinate(1, 2))
            ],
            new TShape(new Coordinate(1, 1))
        },
        {
            [
                new Block(new Coordinate(0, 1)),
                new Block(new Coordinate(1, 1)),
                new Block(new Coordinate(2, 1)),
                new Block(new Coordinate(0, 2))
            ],
            new LShape(new Coordinate(1, 1))
        },
        {
            [
                new Block(new Coordinate(0, 1)),
                new Block(new Coordinate(1, 1)),
                new Block(new Coordinate(2, 1)),
                new Block(new Coordinate(0, 2))
            ],
            new LShape(new Coordinate(1, 1))
        }
    };

    [Theory]
    [MemberData(nameof(EastCases))]
    public void EastShapeShouldRotateWhenAgainstLeftWall(List<Block> desiredBlocks, Shape fallingShape)
    {
        const int nGridSquaresAcross = 3;
        fallingShape.Rotate(Direction.Clockwise);
        fallingShape.Translate(new Coordinate(-1, 0));
        List<Block> settledBlocks = [];

        var myGrid = new ShapesOnGrid(
            fallingShape,
            settledBlocks,
            nGridSquaresAcross,
            nGridSquaresAcross
        );

        myGrid.rotateFallingShape(Direction.Clockwise);
        fallingShape.Blocks.Should()
            .BeEquivalentTo(desiredBlocks, options => options.Excluding(block => block.color));
    }


    public static TheoryData<List<Block>, Shape> WestCases = new()
    {
        {
            [
                new Block(new Coordinate(0, 1)),
                new Block(new Coordinate(1, 1)),
                new Block(new Coordinate(2, 1)),
                new Block(new Coordinate(1, 0))
            ],
            new TShape(new Coordinate(1, 1))
        },
        {
            [
                new Block(new Coordinate(0, 1)),
                new Block(new Coordinate(1, 1)),
                new Block(new Coordinate(2, 1)),
                new Block(new Coordinate(2, 0))
            ],
            new LShape(new Coordinate(1, 1))
        }
    };

    [Theory]
    [MemberData(nameof(WestCases))]
    public void WestShapeShouldRotateWhenAgainstRightWall(List<Block>desiredBlocks, Shape fallingShape)
    {
        const int nGridSquaresAcross = 3;
        fallingShape.Rotate(Direction.CounterClockwise);
        fallingShape.Translate(new Coordinate(1,0));
        List<Block> settledBlocks = [];
        
        var myGrid = new ShapesOnGrid(
            fallingShape,
            settledBlocks,
            nGridSquaresAcross,
            nGridSquaresAcross
        );
        
        myGrid.rotateFallingShape(Direction.Clockwise);
        fallingShape.Blocks.Should()
            .BeEquivalentTo(desiredBlocks, options => options.Excluding(block => block.color));
    }


    public static TheoryData<List<Block>, Shape> NorthCases = new()
    {
        {
            [
                new Block(new Coordinate(1, 0)),
                new Block(new Coordinate(1, 1)),
                new Block(new Coordinate(1, 2)),
                new Block(new Coordinate(2, 1))
            ],
            new TShape(new Coordinate(1, 2))
        }
    };
    
    [Theory]
    [MemberData(nameof(NorthCases))]
    public void NorthShapeShouldRotateWhenAgainstFloor(List<Block>desiredBlocks, Shape fallingShape)
    {
        const int nGridSquaresAcross = 3;
        List<Block> settledBlocks = [];
        
        var myGrid = new ShapesOnGrid(
            fallingShape,
            settledBlocks,
            nGridSquaresAcross,
            nGridSquaresAcross
        );
        
        myGrid.rotateFallingShape(Direction.Clockwise);
        fallingShape.Blocks.Should()
            .BeEquivalentTo(desiredBlocks, options => options.Excluding(block => block.color));
    }
    
    
    
        
    
    
    
    
}