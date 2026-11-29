using FluentAssertions;

namespace Tetris.Tests;

public class SquareShapeTest
{
    private static List<Pixel> north =
    [
        new (new Coordinate(1, 0)),
        new (new Coordinate(1, 1)),
        new (new Coordinate(2, 0)),
        new (new Coordinate(2, 1))
    ];
        

    [Fact]
    public void SquareIsInstantiatedAtNorth()
    {
        Shape squareShape = new SquareShape(new Coordinate(2,1));
        squareShape.pixels.Should().BeEquivalentTo(
            north,
            (options) => options.Excluding(pixel => pixel.color)
        );
    }

    [Theory]
    [InlineData(Direction.Clockwise)]
    [InlineData(Direction.CounterClockwise)]
    public void RotatatingShapeDoesNotChangeLocation(Direction direction)
    {
        Shape squareShape = new SquareShape(new Coordinate(2, 1));
        squareShape.ActuallyRotateShape(direction);
        squareShape.pixels.Should().BeEquivalentTo(
            north,
            (options) => options.Excluding(pixel => pixel.color)
            );
    }
}