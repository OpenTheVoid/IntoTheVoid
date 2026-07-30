// Decompiled with JetBrains decompiler
// Type: SaveDynamicParamsComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class SaveDynamicParamsComponent : BuffComponentBase
{
  public SharedParams[] SaveData;

  public override void OnAwake(int uid)
  {
    SharedParams[] saveData = this.SaveData;
    if (saveData == null)
      return;
    saveData.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SaveDynamicParamsComponent dynamicParamsComponent = ReferencePool.Acquire<SaveDynamicParamsComponent>();
    SharedParams[] saveData = this.SaveData;
    dynamicParamsComponent.SaveData = saveData != null ? saveData.Copy() : (SharedParams[]) null;
    return (IComponent) dynamicParamsComponent;
  }

  public override void Clear()
  {
    SharedParams[] saveData = this.SaveData;
    if (saveData == null)
      return;
    saveData.Release();
  }

  public override bool OnEnter()
  {
    if (this.SaveData == null)
      return false;
    this.m_Buff.SaveData = new SharedParams[this.SaveData.Length];
    for (int index = 0; index < this.SaveData.Length; ++index)
      this.m_Buff.SaveData[index] = this.SaveData[index];
    return true;
  }

  public override bool OnExit() => true;
}
