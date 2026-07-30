// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlFromBuffLayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlFromBuffLayer : EditorControlFromCharacter<int>
{
  public int BuffID;

  public override void Init()
  {
  }

  public override bool TryGetValue(out int value)
  {
    value = 0;
    if (this._characterUnit == null || this.BuffID == 0)
      return false;
    BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) this._characterUnit, this.BuffID);
    value = buff != null ? buff.buffLayer : 0;
    return true;
  }
}
