// Decompiled with JetBrains decompiler
// Type: CommonGetBeUnitListCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonGetBeUnitListCount : CommonComponentBase
{
  public SharedPBeUnitList InputBeUnitList;
  public SharedPFloat OutCount;

  public override void EditorInit()
  {
    this.InputBeUnitList = SharedPBeUnitList.Acquire();
    this.OutCount = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.InputBeUnitList?.SafeSetReferenceID(uid);
    this.OutCount?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetBeUnitListCount getBeUnitListCount = ReferencePool.Acquire<CommonGetBeUnitListCount>();
    getBeUnitListCount.InputBeUnitList = this.InputBeUnitList?.Copy();
    getBeUnitListCount.OutCount = this.OutCount?.Copy();
    return (IComponent) getBeUnitListCount;
  }

  public override void Clear()
  {
    SharedPBeUnitList inputBeUnitList = this.InputBeUnitList;
    if (inputBeUnitList != null)
      ((IReference) inputBeUnitList).Release();
    SharedPFloat outCount = this.OutCount;
    if (outCount == null)
      return;
    ((IReference) outCount).Release();
  }

  public override bool OnEnter()
  {
    this.OutCount?.SetValue(0.0f);
    if (this.InputBeUnitList?.Value == null)
      return false;
    this.OutCount?.SetValue((float) this.InputBeUnitList.Value.Count);
    return true;
  }

  public override bool OnExit() => true;
}
