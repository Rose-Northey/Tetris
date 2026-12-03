using Raylib_cs;

namespace Tetris;

public abstract class Shape
{
    public readonly List<Block> Blocks = [];
    public Coordinate center;
    protected float xOffset;
    protected float yOffset;
    public Orientation currentOrientation;
    public Dictionary<(Orientation initial, Orientation next), List<Coordinate>> wallKickLookup;
    
    public Shape(Coordinate center)
    {
        this.center = center;
        xOffset = 0;
        yOffset = 0;
        currentOrientation = Orientation.zero;
        CreateShape();
        wallKickLookup = FindWallKickLookup();
        colorShape();
    }

    private Color GenerateColor()
    {
        var randomHue = new Random().Next(180, 360);
        var randomSaturation = GenerateRandomFloat(0.7f, 0.9f);
        var randomValue = GenerateRandomFloat(0.8f, 0.9f);
        return Color.FromHSV(randomHue, randomSaturation, randomValue);
    }

    private float GenerateRandomFloat(float min, float max)
    {
        return new Random().NextSingle() * (max - min) + min;
    }


    private void colorShape()
    {
        var randomColor = GenerateColor();
        foreach (var Block in Blocks)
        {
            Block.color = randomColor;
        }
    }
    

    public void ActuallyTranslateShape(Coordinate translation)
    {
        center = new Coordinate(center.x+translation.x, center.y+translation.y);
        foreach (var Block in Blocks)
        {
            Block.coordinate = new Coordinate(Block.coordinate.x + translation.x, Block.coordinate.y + translation.y);
        }
    }

    public void ActuallyRotateShape(Direction direction)
    {
        currentOrientation = FindNewOrientation(direction);
        foreach (var Block in Blocks)
        {
            var (aspiringX, aspiringY) = findBlockRotatedCoordinates(direction, Block.coordinate);
            Block.coordinate = new Coordinate(aspiringX, aspiringY);
        }
    }
    

    public Orientation FindNewOrientation(Direction direction)
    {
        Orientation newOrientation;
        if (direction == Direction.Clockwise)
        {
            newOrientation = currentOrientation switch
            {
                Orientation.zero => Orientation.right,
                Orientation.right => Orientation.two,
                Orientation.two => Orientation.left,
                _ => Orientation.zero
            };
        } else {
            newOrientation = currentOrientation switch
            {
                Orientation.zero => Orientation.left,
                Orientation.left => Orientation.two,
                Orientation.two => Orientation.right,
                _ => Orientation.zero
            };
        }
        return newOrientation;
    }
    
    private Coordinate findBlockRotatedCoordinates(Direction direction, Coordinate coordinate)
    {
        if (direction == Direction.None) return coordinate;
        
        var calculatedCenterX = center.x + xOffset;
        var calculatedCenterY = center.y + yOffset;
        var xDiff = coordinate.x - calculatedCenterX;
        var yDiff = coordinate.y - calculatedCenterY;
        var aspiringXRaw = calculatedCenterX - yDiff * (int)direction;
        var aspiringYRaw = calculatedCenterY + xDiff * (int)direction;
        var aspiringX = (int)Math.Round(aspiringXRaw); ;
        var aspiringY = (int)Math.Round(aspiringYRaw);

        return new Coordinate(aspiringX, aspiringY);
    }
    
    private Coordinate findTranslatedCoordinatetes(Coordinate translation, Coordinate originalLocation)
    {
        return new Coordinate(originalLocation.x + translation.x, originalLocation.y + translation.y);
    }

    public Coordinate findRotatedTranslatedBlockLocation(Block Block, Coordinate translation,
        Direction rotation)
    {
        var rotatedLocation = findBlockRotatedCoordinates(rotation, Block.coordinate);
        var rotatedAndTranslatedLocation = findTranslatedCoordinatetes(translation, rotatedLocation);
        return rotatedAndTranslatedLocation;
    }


    protected abstract Dictionary<(Orientation initial, Orientation next), List<Coordinate>> FindWallKickLookup();
    protected abstract void CreateShape();

}

public enum Orientation{
zero, left, two, right
}




