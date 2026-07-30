// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillFrameSnapshot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Skill;

public class SkillFrameSnapshot
{
  public SkillFrameSnapshot.InputStatus inputStatus;
  public List<int> triggeredSkillEvents = new List<int>();
  public int targetFrame;
  private int _index;

  public int Index => this._index;

  public void SetIndex(int index)
  {
    if (this._index == index)
      return;
    this._index = index;
  }

  public bool DontRevertRecover { get; set; }

  public bool DontResetFlag { get; set; }

  public void Reset()
  {
    this._index = -1;
    this.targetFrame = -1;
    this.triggeredSkillEvents.Clear();
    this.inputStatus = SkillFrameSnapshot.InputStatus.None;
  }

  [Flags]
  public enum InputStatus
  {
    None = 0,
    ButtonDownEvent = 1,
    ButtonUpEvent = 2,
    ButtonDownState = 4,
    ButtonUpState = 8,
    DoublePress = 16, // 0x00000010
    RealButtonUpState = 32, // 0x00000020
    RealButtonDownState = 64, // 0x00000040
  }
}
