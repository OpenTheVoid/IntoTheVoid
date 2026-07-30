// Decompiled with JetBrains decompiler
// Type: SuperScrollView.RowColumnPair
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace SuperScrollView;

public struct RowColumnPair(int row1, int column1)
{
  public int mRow = row1;
  public int mColumn = column1;

  public bool Equals(RowColumnPair other)
  {
    return this.mRow == other.mRow && this.mColumn == other.mColumn;
  }

  public static bool operator ==(RowColumnPair a, RowColumnPair b)
  {
    return a.mRow == b.mRow && a.mColumn == b.mColumn;
  }

  public static bool operator !=(RowColumnPair a, RowColumnPair b)
  {
    return a.mRow != b.mRow || a.mColumn != b.mColumn;
  }

  public override int GetHashCode() => 0;

  public override bool Equals(object obj)
  {
    return obj != null && obj is RowColumnPair other && this.Equals(other);
  }
}
