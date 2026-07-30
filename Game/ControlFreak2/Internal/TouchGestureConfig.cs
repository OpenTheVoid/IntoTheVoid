// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.TouchGestureConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class TouchGestureConfig
{
  public int maxTapCount;
  public bool cleanTapsOnly;
  public bool detectLongPress;
  public bool detectLongTap;
  public bool endLongPressWhenMoved;
  public bool endLongPressWhenSwiped;
  public TouchGestureConfig.DirMode dirMode;
  public DirectionState.OriginalDirResetMode swipeOriginalDirResetMode;
  public TouchGestureConfig.DirConstraint swipeConstraint;
  public TouchGestureConfig.DirConstraint swipeDirConstraint;
  public TouchGestureConfig.DirConstraint scrollConstraint;

  public TouchGestureConfig()
  {
    this.maxTapCount = 1;
    this.cleanTapsOnly = true;
    this.swipeOriginalDirResetMode = DirectionState.OriginalDirResetMode.On180;
  }

  public enum DirMode
  {
    FourWay,
    EightWay,
  }

  public enum DirConstraint
  {
    None,
    Horizontal,
    Vertical,
    Auto,
  }
}
