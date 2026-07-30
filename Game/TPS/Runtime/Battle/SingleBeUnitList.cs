// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.SingleBeUnitList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public class SingleBeUnitList : 
  ICommonBeUnitList,
  IDynamicParams<ICommonBeUnitList>,
  IDynamicReference,
  IDynamicCopy<ICommonBeUnitList>,
  IReference,
  IDynamicEditorInit
{
  public SharedPBeUnit singleTarget;

  public bool Invoke(ref List<BeUnit> list)
  {
    if (this.singleTarget == null)
      return false;
    list.Add(this.singleTarget.Value);
    return true;
  }

  public void SafeSetReferenceID(int uid) => this.singleTarget?.SafeSetReferenceID(uid);

  public ICommonBeUnitList Copy()
  {
    SingleBeUnitList singleBeUnitList = ReferencePool.Acquire<SingleBeUnitList>();
    singleBeUnitList.singleTarget = this.singleTarget?.Copy();
    return (ICommonBeUnitList) singleBeUnitList;
  }

  public void Clear()
  {
    SharedPBeUnit singleTarget = this.singleTarget;
    if (singleTarget == null)
      return;
    ((IReference) singleTarget).Release();
  }

  public void EditorInit()
  {
  }
}
