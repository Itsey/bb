internal class BoxRequest {
    public int GridY { get; set; }
    public int GridX { get; set; }

    public bool IsWithinGrid(int columns, int rows) {
        return GridX >= 0 && GridX < columns
            && GridY >= 0 && GridY < rows;
    }
}