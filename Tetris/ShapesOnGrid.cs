using Raylib_cs;

namespace Tetris;

public class ShapesOnGrid
{
    private int nWidth;
    private int nHeight;
    private readonly Coordinate origin;
    private int nXBlocksInGrid= 5;
    private int nYBlocksInGrid= 10;
    private Shape fallingShape;
    private Queue<Shape> waitingShapes;
    private List<Block> settledBlocks;
    private int singleFrameScore;
    public Action onRowClear;
  
    
    public ShapesOnGrid()
    {
        ResetGrid();
        onRowClear = () => {};
    }

    public ShapesOnGrid(int windowWidth, int windowHeight, Shape fallingShape, List<Block> settledBlocks, int nXBlocksInGrid, int nYBlocksInGrid )
    {
        var xOrigin = (windowWidth - Settings.BlockInPixels.width * nXBlocksInGrid) / 2;
        var yOrigin = (windowHeight - Settings.BlockInPixels.width * nYBlocksInGrid) / 2;
        this.nXBlocksInGrid = nXBlocksInGrid;
        this.nYBlocksInGrid = nYBlocksInGrid;
        origin = new Coordinate(xOrigin, yOrigin);
        waitingShapes = [];
        this.fallingShape = fallingShape;
        this.settledBlocks = settledBlocks;
        onRowClear = () => {};
        //TODO: remove this constructor once I've refactored to make only the necessary properties available
    }
    

    

    public void PlaySingleFrame()
    {
        enactGravity();
    }
 
    private void DrawBlock(Block Block)
    {
        var absolutePosition = gridToWindowCoordinates(Block.coordinate); 
        Raylib.DrawRectangle(absolutePosition.x, absolutePosition.y, Settings.BlockInPixels.width, Settings.BlockInPixels.width, Block.color);
    }
    
    public void DrawFrame()
    {
        Renderer.DrawGrid();
        foreach (var Block in fallingShape.Blocks)
        { 
            if (Block.coordinate.y<0) continue;
            DrawBlock(Block);
        }
        
        foreach (var Block in settledBlocks)
        {
           DrawBlock(Block);
        }

  
        int rightHandEdgeOfGameGrid = nXBlocksInGrid;
        const int topOfGameGrid = 1;
        var rightCorner = new Coordinate(rightHandEdgeOfGameGrid, topOfGameGrid);
        var(rightHandEdgeOfGameGridCanvas,topOfGameGridCanvas) = gridToWindowCoordinates(rightCorner);
        var centerX = rightHandEdgeOfGameGridCanvas + 10;
        var centerY = topOfGameGridCanvas - 15;
                    
        foreach (var shape in waitingShapes)
        {
            foreach (var Block in shape.Blocks)
            {
                var diffX = Block.coordinate.x - shape.center.x;
                var diffY = Block.coordinate.y - shape.center.y;
                
                var gridObjX = centerX + diffX*6;
                var gridObjY = centerY + diffY*6;

                Raylib.DrawRectangle(gridObjX, gridObjY, 6, 6, Block.color);
            }
            centerY += 30;
        }
    }

    private Coordinate gridToWindowCoordinates(Coordinate gridLocation)
    {
        var windowX = gridLocation.x * Settings.BlockInPixels.width + origin.x;
        var windowY = gridLocation.y * Settings.BlockInPixels.width+ origin.y;
        return new Coordinate(windowX, windowY);
    }


    private void SpawnShape()
    {
        var newShape = ShapeFactory.Create(new Coordinate(nXBlocksInGrid / 2, -1));
        waitingShapes.Enqueue(newShape);
    }
    
    public void ResetGrid()
    {
        waitingShapes = [];
        SpawnShape();
        SpawnShape();
        SpawnShape();
        SpawnShape();
        SpawnShape();
        fallingShape = waitingShapes.Dequeue();
        settledBlocks = [];
    }

    private void enactGravity()
    {
        
        if (isShapeMovementAllowed(fallingShape,Direction.None,new Coordinate(0,1)))
        {
            fallingShape.ActuallyTranslateShape(new Coordinate(0, 1));
            return;
        }
        setFallingShape();
    }
    
    public void translateFallingShape(Coordinate movement)
    {
        if(!isShapeMovementAllowed(fallingShape,Direction.None, movement)) return;
        fallingShape.ActuallyTranslateShape(movement);
    }
    
    public void rotateFallingShape(Direction direction)
    {
        var initialOrientation = fallingShape.currentOrientation;
        var nextOrientation = fallingShape.FindNewOrientation(direction);
        if (fallingShape.wallKickLookup == null) return;
        var wallKickCoordinates = fallingShape.wallKickLookup[(initial:initialOrientation, next: nextOrientation)];
        var viableWallKickTranslation = wallKickCoordinates.FirstOrDefault(coordinate => isWallKickViable(coordinate, direction),null);
        if (viableWallKickTranslation is null) return;
        fallingShape.ActuallyRotateShape(direction);
        fallingShape.ActuallyTranslateShape(viableWallKickTranslation);
    }


    private bool isWallKickViable(Coordinate translation,Direction rotation )
    {
        return fallingShape.Blocks.All(Block =>
        {
            var newLocation = fallingShape.findRotatedTranslatedBlockLocation(Block, translation, rotation);
            return isPlacementAllowed(newLocation);
        });
    }

    private void setFallingShape()
    {
        foreach (var Block in fallingShape.Blocks)
        {
            Block.color.GetHSV(out var h, out var s, out var v);
            Block.color = Color.FromHSV(h, s - 0.1f, v - 0.1f);
            settledBlocks.Add(Block);
        }
        fallingShape = waitingShapes.Dequeue();
        SpawnShape();
        removeFullRows();
    }

    public bool isGameOver()
    {
        foreach (var Block in settledBlocks)
        {
            if (Block.coordinate.y < 0) return true;
        }
        return false;
    }

    private bool isPlacementAllowed(Coordinate location)
    {
        return isLocatedInsideGrid(location) && isLocationFree(location);
    }

    private bool isShapeMovementAllowed(Shape shape, Direction direction,Coordinate movement)
    {
        return shape.Blocks.All(Block =>
        {
            var aspiringLocation = shape.findRotatedTranslatedBlockLocation(Block, movement, direction);
            return isPlacementAllowed(aspiringLocation);
        });
    }

    private void removeFullRows()
    {
        for (var rowNumber = 0; rowNumber < nYBlocksInGrid; rowNumber++)
        {
            var BlocksInRow = settledBlocks.Where((Block) => Block.coordinate.y == rowNumber);
            if (isRowFull(BlocksInRow)) continue;
            onRowClear();
            settledBlocks.RemoveAll((Block)=>BlocksInRow.Contains(Block));
            moveSettledBlocksDown(rowNumber);
        }
    }

    private bool isLocatedInsideGrid(Coordinate location)
    {
        var isXInBounds = location.x >= 0 && location.x < nXBlocksInGrid;
        var isYInBounds = location.y <= nYBlocksInGrid - 1;
        return isXInBounds && isYInBounds;
    }

    private bool isLocationFree(Coordinate location)
    {
        var locationIsTaken = settledBlocks.Any((Block) => Block.coordinate.x == location.x && Block.coordinate.y == location.y);
        return !locationIsTaken;
    }
    
    private bool isRowFull(IEnumerable<Block> BlocksInRow)
    {
        return BlocksInRow.Count() != nXBlocksInGrid;
    }

    private void moveSettledBlocksDown(int removedRowNumber)
    {
        foreach (var settledBlock in settledBlocks)
        {
            if (settledBlock.coordinate.y < removedRowNumber)
            {
                settledBlock.coordinate = settledBlock.coordinate with { y = settledBlock.coordinate.y+1 };
            }
        }
    }
}

