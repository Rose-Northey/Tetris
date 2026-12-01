using FluentAssertions;

namespace Tetris.Tests;

public class SShapeTests
{
    
    private readonly List<Pixel> north =
    [
        new(new Coordinate(1,0)),
        new(new Coordinate(2,0)),
        new(new Coordinate(0,1)),
        new(new Coordinate(1,1))
    ];

    private static readonly List<Pixel> east =
    [
        new(new Coordinate(1,0)),
        new(new Coordinate(1,1)),
        new(new Coordinate(2,1)),
        new(new Coordinate(2,2))
    ];

    private static readonly List<Pixel> west =
    [
        new(new Coordinate(0,0)),
        new(new Coordinate(0,1)),
        new(new Coordinate(1,1)),
        new(new Coordinate(1,2))
    ];

    [Fact]
    public void InitialShapeIsNorth()
    {
        Shape mySShape = new SShape(new Coordinate(1, 1));
        mySShape.pixels.Should().BeEquivalentTo(
            north,
            options => options.Excluding(pixel => pixel.color));
    }

    public static TheoryData<Direction, List<Pixel>, Orientation> RotationCases = new()
    {
        { Direction.Clockwise, east, Orientation.right },
        { Direction.CounterClockwise, west, Orientation.left }
    };

    [Theory]
    [MemberData(nameof(RotationCases))]
    public void RotatesToOrientation(Direction rotation, List<Pixel> desiredPixels, Orientation desiredOrientation)
    {
        Shape mySShape = new SShape(new Coordinate(1, 1));
        mySShape.ActuallyRotateShape(rotation);
        mySShape.pixels.Should().BeEquivalentTo(
            desiredPixels,
            options => options.Excluding(pixel => pixel.color)
        );
        mySShape.currentOrientation.Should().Be(desiredOrientation);
    }
}