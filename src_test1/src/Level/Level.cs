public partial class Level : Node2D
{
    private const int GRID_COLUMNS = 21;
    private const int GRID_ROWS = 65;
    private const int CELL_WIDTH = 50;
    private const int CELL_HEIGHT = 30;
    private static readonly Vector2 GridOrigin = new Vector2(15, 100);

    protected Bilge b;
    private Sprite2D TurretSprite;
    private PackedScene ballScene;
    private PackedScene boxScene;
    protected Controller ctrl;

    protected int boxCount = 0;
    private bool isBallOnScreen;
    [Export] private Player PlayerArea;

    public override void _Ready()
    {
        ballScene = ResourceLoader.Load<PackedScene>("res://Ball/Ball.tscn");
        boxScene = ResourceLoader.Load<PackedScene>("res://Boxes/Box.tscn");
        ctrl = GetNode<Controller>("/root/Controller");
        b = ctrl.dt.CreateBilge("Main");

        TurretSprite = PlayerArea.Turret;
        SignalHub.Instance.OnBallExit += OnBallExit;
        foreach (var request in ctrl.BoxesRequired(GRID_COLUMNS)) {
            SpawnBox(request);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        base._UnhandledInput(@event);

        if (@event.IsActionPressed("ui_launchBall") && !isBallOnScreen) {
            b.Info.Log("ball launch request recieved");
            FireBall(Vector2.Zero);
        }
    }
    public override void _Process(double delta)
    {

        if (Input.IsActionPressed("ui_aimBall")) {
            b.Verbose.Log("Aiming");
            Vector2 mousePosition = GetGlobalMousePosition();
            Vector2 direction = mousePosition - TurretSprite.GlobalPosition;
            if (direction != Vector2.Zero) {
                var target = Vector2.Up.AngleTo(direction);
                TurretSprite.GlobalRotation = Mathf.Clamp(target, -Mathf.Pi / 2 + 0.2f, Mathf.Pi / 2 - 0.2f);
            }
        }

        if (Input.IsActionJustReleased("ui_aimBall") && !isBallOnScreen) {
            b.Verbose.Log("Aiming released");
            Vector2 direction = Vector2.Up.Rotated(TurretSprite.GlobalRotation);
            b.Info.Log($"fire control T:{Mathf.RadToDeg(TurretSprite.GlobalRotation)}[{TurretSprite.GlobalRotation}] B:{Mathf.RadToDeg(direction.Angle()).ToString()} [{direction.Angle()}]");

            FireBall(direction);
        }
    }

    private void SpawnBox(BoxRequest b)
    {
        if (!b.IsWithinGrid(GRID_COLUMNS, GRID_ROWS)) {
            GD.PushWarning($"Box grid position ({b.GridX}, {b.GridY}) is outside the grid.");
            return;
        }

        var boxInstance = boxScene.Instantiate<Box>();
        AddChild(boxInstance);
        boxInstance.Position = CellCentre(b.GridX, b.GridY);
        ctrl.BoxCreated();
        ctrl.totalLevelBoxes++;
    }

    private static Vector2 CellCentre(int column, int row)
    {
        return GridOrigin + new Vector2(
            (column + 0.5f) * CELL_WIDTH,
            (row + 0.5f) * CELL_HEIGHT);
    }

    private void FireBall(Vector2 mousePosition)
    {
        if (mousePosition == Vector2.Zero) {
            mousePosition = Vector2.Up.Rotated(TurretSprite.GlobalRotation);
        }

        var ballInstance = ballScene.Instantiate<Ball>();
        AddChild(ballInstance);

        var spawn = PlayerArea.LaunchPosition;


        ballInstance.GlobalPosition = spawn.GlobalPosition;
        mousePosition = mousePosition.Normalized() * ctrl.Speed;
        ballInstance.Velocity = mousePosition;
        isBallOnScreen = true;
    }
    private void OnBallExit()
    {
        foreach (var b in GetChildren())
        {
            if (b is Box box)
                box.Position += new Vector2(0, CELL_HEIGHT); // move down one step
        }
        var br = ctrl.BoxesRequired(GRID_COLUMNS);
        GD.Print("Boxes required: " + ctrl.BoxCount);
        foreach (var b in br) {
        SpawnBox(b);
        }
       // SpawnBox(new BoxRequest());
        isBallOnScreen = false;
    }
}
