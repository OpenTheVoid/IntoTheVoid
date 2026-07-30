// Decompiled with JetBrains decompiler
// Type: CommonSetSharedPBeUnitList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public class CommonSetSharedPBeUnitList : CommonComponentBase
{
  public SharedPBeUnitList BeUnitListValue;
  public SharedPBeUnitList BeUnitListVariable;

  public override void EditorInit()
  {
    this.BeUnitListValue = SharedPBeUnitList.Acquire();
    this.BeUnitListVariable = SharedPBeUnitList.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BeUnitListValue?.SafeSetReferenceID(uid);
    this.BeUnitListVariable?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSetSharedPBeUnitList sharedPbeUnitList = ReferencePool.Acquire<CommonSetSharedPBeUnitList>();
    sharedPbeUnitList.BeUnitListValue = this.BeUnitListValue?.Copy();
    sharedPbeUnitList.BeUnitListVariable = this.BeUnitListVariable?.Copy();
    return (IComponent) sharedPbeUnitList;
  }

  public override void Clear()
  {
    SharedPBeUnitList beUnitListValue = this.BeUnitListValue;
    if (beUnitListValue != null)
      ((IReference) beUnitListValue).Release();
    SharedPBeUnitList unitListVariable = this.BeUnitListVariable;
    if (unitListVariable == null)
      return;
    ((IReference) unitListVariable).Release();
  }

  public override bool OnEnter()
  {
    this.BeUnitListValue.SetValue(this.BeUnitListVariable.Value);
    return base.OnEnter();
  }
}
