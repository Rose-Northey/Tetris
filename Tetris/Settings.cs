namespace Tetris;

public static class Settings
{
    private static Dimension WindowInBlocks = new(30, 30);
    public static readonly Dimension GridInBlocks = new(5, 10);
    public static readonly Dimension BlockInPixels = new(30, 30); 

    public static Dimension WindowInPixels => new (
        BlockInPixels.width * WindowInBlocks.width,
        BlockInPixels.height* WindowInBlocks.height
    );

    public static Dimension GridInPixels => new(
        GridInBlocks.width * BlockInPixels.width,
        GridInBlocks.height * BlockInPixels.height
    );
    
    public static Coordinate Origin => new(
        (WindowInPixels.width - BlockInPixels.width * GridInBlocks.width) / 2,
        (WindowInPixels.height - BlockInPixels.height * GridInBlocks.height) / 2
    );
}
