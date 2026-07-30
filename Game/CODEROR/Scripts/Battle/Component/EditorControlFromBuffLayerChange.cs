// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.EditorControlFromBuffLayerChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class EditorControlFromBuffLayerChange : EditorControlFromCharacterBoolCondBase
{
  public int BuffID;
  public EditorControlFromBuffLayerChange.ChangeType CheckType;
  private int oldLayer;
  private bool hasInit;

  public override void Init()
  {
    if (this._characterUnit == null || this.BuffID == 0)
    {
      this.oldLayer = 0;
      this.hasInit = false;
    }
    else
    {
      BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) this._characterUnit, this.BuffID);
      this.oldLayer = buff != null ? buff.buffLayer : 0;
      this.hasInit = true;
    }
  }

  public override bool TryGetValue(out bool value)
  {
    value = false;
    if (this._characterUnit == null || this.BuffID == 0)
      return false;
    BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) this._characterUnit, this.BuffID);
    int buffLayer = buff != null ? buff.buffLayer : 0;
    if (!this.hasInit)
    {
      this.oldLayer = buffLayer;
      this.hasInit = true;
      return true;
    }
    switch (this.CheckType)
    {
      case EditorControlFromBuffLayerChange.ChangeType.LayerIncrease:
        value = buffLayer > this.oldLayer;
        break;
      case EditorControlFromBuffLayerChange.ChangeType.LayerDecrease:
        value = buffLayer < this.oldLayer;
        break;
      case EditorControlFromBuffLayerChange.ChangeType.BuffRemoved:
        value = this.oldLayer > 0 && (buff == null || buffLayer == 0);
        break;
      case EditorControlFromBuffLayerChange.ChangeType.AnyChange:
        value = buffLayer != this.oldLayer;
        break;
    }
    this.oldLayer = buffLayer;
    return true;
  }

  public enum ChangeType
  {
    LayerIncrease,
    LayerDecrease,
    BuffRemoved,
    AnyChange,
  }
}
