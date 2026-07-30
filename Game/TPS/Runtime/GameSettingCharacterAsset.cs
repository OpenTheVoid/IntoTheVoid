// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameSettingCharacterAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class GameSettingCharacterAsset
{
  private Dictionary<int, GameSettingAsset> frameSetting;
  private HashSet<int> frameSettingHasEmpty;

  public Dictionary<int, GameSettingAsset> FrameSetting
  {
    get
    {
      if (this.frameSetting == null)
        this.frameSetting = new Dictionary<int, GameSettingAsset>();
      return this.frameSetting;
    }
    private set => this.frameSetting = value;
  }

  public HashSet<int> FrameSettingHasEmpty
  {
    get
    {
      if (this.frameSettingHasEmpty == null)
        this.frameSettingHasEmpty = new HashSet<int>();
      return this.frameSettingHasEmpty;
    }
    private set => this.frameSettingHasEmpty = value;
  }

  public bool HasEmpty => this.frameSettingHasEmpty.Count > 0;

  public bool HasEmptyByFrameID(int frameID)
  {
    bool flag = false;
    foreach (int num in this.frameSettingHasEmpty)
    {
      if (num == 0)
        flag = true;
      if (num == frameID)
        return true;
    }
    return flag && !this.FrameSetting.ContainsKey(frameID);
  }

  public void ResetAll()
  {
    this.FrameSetting.Clear();
    this.FrameSettingHasEmpty.Clear();
  }

  public void Remove(int frameID)
  {
    this.FrameSetting.Remove(frameID);
    this.FrameSettingHasEmpty.Remove(frameID);
  }
}
