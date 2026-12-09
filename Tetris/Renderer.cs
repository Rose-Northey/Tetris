using Raylib_cs;
using static Tetris.Settings;

namespace Tetris;

public static class Renderer
{
    private static int lineWidth = 1;

    
    public static void DrawGrid()
    {
        Raylib.DrawRectangle(Origin.x, Origin.y, GridInPixels.width, GridInPixels.height,Colours.Fill);
     
        for (var i = Origin.x; i <= GridInPixels.width + Origin.x; i+= BlockInPixels.width)
        {
            Raylib.DrawRectangle(i, Origin.y,lineWidth, GridInPixels.height, Colours.SecondaryLines);
        }
        for (var i = Origin.y; i <= GridInPixels.height + Origin.y; i += BlockInPixels.height)
        {
            Raylib.DrawRectangle(Origin.x, i, GridInPixels.width, lineWidth, Colours.SecondaryLines);
        }
        Raylib.DrawRectangleLines(Origin.x-1, Origin.y-1, GridInPixels.width+2, GridInPixels.height+2, Colours.PrimaryLines);
    }

    
    private static Coordinate gridToWindowCoordinates(Coordinate gridLocation)
    {
        var windowX = gridLocation.x * BlockInPixels.width + Origin.x;
        var windowY = gridLocation.y * BlockInPixels.width+ Origin.y;
        return new Coordinate(windowX, windowY);
    }
    
    private static void DrawBlock(Block Block)
    {
        var absolutePosition = gridToWindowCoordinates(Block.coordinate); 
        Raylib.DrawRectangle(absolutePosition.x, absolutePosition.y, BlockInPixels.width, BlockInPixels.width, Block.color);
    }

    
    public static void DrawFrame(Shape fallingShape, List<Block> settledBlocks, Queue<Shape> waitingShapes)
    {
        DrawGrid();
        DrawFallingShape(fallingShape);
        DrawSettledBlocks(settledBlocks);
        DrawWaitingShapes(waitingShapes);
    }

    public static void DrawFallingShape(Shape fallingShape)
    {
        foreach (var Block in fallingShape.Blocks)
        { 
            if (Block.coordinate.y<0) continue;
            DrawBlock(Block);
        }
    }

    private static void DrawSettledBlocks(List<Block> settledBlocks)
    {
        foreach (var Block in settledBlocks)
        {
            DrawBlock(Block);
        }
    }

    private static void DrawWaitingShapes(Queue<Shape> waitingShapes)
    {
        const int topOfGameGrid = 1;
        var rightCorner = new Coordinate(GridInBlocks.width, topOfGameGrid);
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
    
    public static void OpenTetrisInMiddleOfScreen()
    {
        Raylib.InitWindow(Settings.WindowInPixels.width, Settings.WindowInPixels.height, "Tetris");
        var monitorPos = Raylib.GetMonitorPosition(1);
        var monitorWidth = Raylib.GetMonitorWidth(1);
        var monitorHeight = Raylib.GetMonitorHeight(1);
        Raylib.SetWindowPosition(
            (int)(monitorPos.X + (monitorWidth - Settings.WindowInPixels.width) / 2),
            (int)(monitorPos.Y + (monitorHeight - Settings.WindowInPixels.width) / 2)
        );  
    }
    
    
}