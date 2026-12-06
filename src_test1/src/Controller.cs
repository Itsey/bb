using BaB;

public partial class Controller : Node {
    protected Bilge b;
    public DynamicTrace dt = new DynamicTrace();
    public float Speed { get; set; } = 500.0f;
    public int totalLevelBoxes = 0;


    // Called when the node enters the scene tree for the first time.
    public override void _Ready() {
        b = dt.CreateBilge("Controller");
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) {
    }


    public int BoxCount { get; set; } = 0;
    internal BoxRequest[] BoxesRequired(int gridColumns) {

        //if (BoxCount > 0) {
        //    return [];
        //}
        int boxesToCreateCount = Math.Min(BoxesToCreateCount(), gridColumns);
        var columns = new int[gridColumns];
        for (int i = 0; i < columns.Length; i++) {
            columns[i] = i;
        }

        var boxRequests = new BoxRequest[boxesToCreateCount];
        for (int i = 0; i < boxesToCreateCount; i++) {
            // Columns before i are already used; choose from the remaining columns.
            int selectedColumnIndex = GD.RandRange(i, gridColumns - 1);

            // Swap the chosen column into position i, keeping each column unique.
            int temporary = columns[i];
            columns[i] = columns[selectedColumnIndex];
            columns[selectedColumnIndex] = temporary;
            boxRequests[i] = new BoxRequest() { GridX = columns[i], GridY = 0 };
        }
        return boxRequests;

        //return [new BoxRequest() { GridX = 2, GridY = 3 }];
    }

    internal void BoxCreated() {
        b.Verbose.Log("Box Created");
        BoxCount++;
    }

    internal void BoxDestroyed() {
        b.Verbose.Log("Box Destroyed");
        BoxCount--;
    }

    private int BoxesToCreateCount() {
        int boxesSoFar = totalLevelBoxes;
        return boxesSoFar switch {
            0 => 1,
            1 => 1,
            < 15 => GD.RandRange(1, 5),
            _ => GD.RandRange(1, 10),
        };
    }

    internal string GetSpritePath(BbSprites boxGrid) {
        string theme = "t-plain";
        string item = "";

        switch (boxGrid) {
            case BbSprites.BoxGrid: item = "ga-1000x1500.png"; break;
            default: throw new NotImplementedException();
        }
        return $"res://Assets/{theme}/{item}";
    }
}
