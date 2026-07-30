// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.BuildSystem.GridCell
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace CODEROR.Scripts.BuildSystem;

public class GridCell
{
  private int posX;
  private int posY;
  private bool canAttatch;

  public GridCell(int _x, int _y, bool _canAttatch)
  {
    this.posX = _x;
    this.posY = _y;
    this.canAttatch = _canAttatch;
  }

  public int X
  {
    get => this.posX;
    set => this.posX = value;
  }

  public int Y
  {
    get => this.posY;
    set => this.posY = value;
  }

  public bool CanAttatch
  {
    get => this.canAttatch;
    set => this.canAttatch = value;
  }
}
