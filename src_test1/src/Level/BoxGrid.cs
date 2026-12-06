using BaB;

public partial class BoxGrid : Sprite2D {
    protected Bilge b;
    protected Controller ctrl;


    // Called when the node enters the scene tree for the first time.
    public override void _Ready() {
        ctrl = GetNode<Controller>("/root/Controller");
        b = ctrl.dt.CreateBilge("Main");
        string spritePath = ctrl.GetSpritePath(BbSprites.BoxGrid);
        this.Texture = ResourceLoader.Load<Texture2D>(spritePath);
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) {
    }
}
