using Raylib_cs;

namespace Tetris;

public static class Renderer
{
    private static int lineWidth = 1;

    
    public static void DrawGrid()
    {
        Raylib.DrawRectangle(Settings.Origin.x, Settings.Origin.y, Settings.GridInPixels.width, Settings.GridInPixels.height,Colours.Fill);
     
        for (var i = Settings.Origin.x; i <= Settings.GridInPixels.width+Settings.Origin.x; i+= Settings.BlockInPixels.width)
        {
            Raylib.DrawRectangle(i, Settings.Origin.y,lineWidth, Settings.GridInPixels.height, Colours.PrimaryLines);
        }
        for (var i = Settings.Origin.y; i <= Settings.GridInPixels.height + Settings.Origin.y; i += Settings.BlockInPixels.height)
        {
            Raylib.DrawRectangle(Settings.Origin.x, i, Settings.GridInPixels.width, lineWidth, Colours.SecondaryLines);
        }
        Raylib.DrawRectangleLines(Settings.Origin.x-1, Settings.Origin.y-1, Settings.GridInPixels.width+2, Settings.GridInPixels.height+2, Colours.PrimaryLines);
    }
    
}