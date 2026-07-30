// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.DirectionState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

public class DirectionState
{
  private Dir dirCur;
  private Dir dirPrev;
  private Dir dirOriginalCur;
  private Dir dirOriginalPrev;

  public DirectionState() => this.Reset();

  public Dir GetCur() => this.dirCur;

  public Dir GetPrev() => this.dirPrev;

  public Dir GetOriginal() => this.dirOriginalCur;

  public Dir GetPrevOriginal() => this.dirOriginalPrev;

  public bool JustPressed(Dir dir) => this.dirPrev != dir && this.dirCur == dir;

  public bool JustReleased(Dir dir) => this.dirPrev == dir && this.dirCur != dir;

  public void Reset()
  {
    this.dirCur = Dir.N;
    this.dirPrev = Dir.N;
    this.dirOriginalCur = Dir.N;
    this.dirOriginalPrev = Dir.N;
  }

  public void BeginFrame()
  {
    this.dirPrev = this.dirCur;
    this.dirOriginalPrev = this.dirOriginalCur;
  }

  public void SetDir(Dir dir, DirectionState.OriginalDirResetMode resetMode)
  {
    this.dirCur = dir;
    if (this.dirCur == this.dirPrev)
      return;
    if (this.dirCur == Dir.N)
      this.dirOriginalCur = Dir.N;
    else if (this.dirPrev == Dir.N)
    {
      this.dirOriginalCur = this.dirCur;
    }
    else
    {
      if (resetMode == DirectionState.OriginalDirResetMode.OnNeutral || Mathf.Abs(CFUtils.DirDeltaAngle(this.dirOriginalPrev, this.dirCur)) < (resetMode == DirectionState.OriginalDirResetMode.On90 ? 90 : (resetMode == DirectionState.OriginalDirResetMode.On135 ? 135 : 180)))
        return;
      this.dirOriginalCur = this.dirCur;
    }
  }

  public enum OriginalDirResetMode
  {
    OnNeutral,
    On180,
    On135,
    On90,
  }
}
