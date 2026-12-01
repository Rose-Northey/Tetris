using FluentAssertions;

namespace Tetris.Tests;

public class JShapeTest
{
    static List<Pixel> northJ =
    [
        new(new Coordinate(0, 0)),
        new(new Coordinate(0, 1)),
        new(new Coordinate(1, 1)),
        new(new Coordinate(2, 1))
    ];

    public static List<Pixel> eastJ =
    [
        new(new Coordinate(1, 0)),
        new(new Coordinate(1, 1)),
        new(new Coordinate(1, 2)),
        new(new Coordinate(2, 0))
    ];

    static List<Pixel> westJ =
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
        jShape.pixels.Should().BeEquivalentTo(
            northJ,
            (options) => options.Excluding(pixel => pixel.color)
        );
    }

    public static TheoryData<Direction, List<Pixel>, Orientation> RotationCases => new()
    {
        { Direction.Clockwise,        eastJ, Orientation.right },
        { Direction.CounterClockwise, westJ, Orientation.left  }, 
    };
    
    [Theory]
    [MemberData(nameof(RotationCases))]
    public void rotationFindsNextOrientation(Direction direction, List<Pixel> desiredShape, Orientation desiredOrientation)
    {
        var jShape = new JShape(new Coordinate(1,1));
        jShape.currentOrientation = Orientation.zero;
        jShape.ActuallyRotateShape(direction);
        jShape.pixels.Should().BeEquivalentTo(
            desiredShape,
            (options)=>options.Excluding((pixel)=>pixel.color)
        );
        jShape.currentOrientation.Should().Be(desiredOrientation);
    } 
}