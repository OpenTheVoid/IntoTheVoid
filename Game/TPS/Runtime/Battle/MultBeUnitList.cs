// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.MultBeUnitList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public class MultBeUnitList : 
  ICommonBeUnitList,
  IDynamicParams<ICommonBeUnitList>,
  IDynamicReference,
  IDynamicCopy<ICommonBeUnitList>,
  IReference,
  IDynamicEditorInit
{
  public SharedPBeUnitList TargetList;

  public bool Invoke(ref List<BeUnit> list)
  {
    if (this.TargetList == null || this.TargetList.Value == null)
      return false;
    list.AddRange((IEnumerable<BeUnit>) this.TargetList.Value);
    return true;
  }

  public void SafeSetReferenceID(int uid) => this.TargetList?.SafeSetReferenceID(uid);

  public ICommonBeUnitList Copy()
  {
    MultBeUnitList multBeUnitList = ReferencePool.Acquire<MultBeUnitList>();
    multBeUnitList.TargetList = this.TargetList?.Copy();
    return (ICommonBeUnitList) multBeUnitList;
  }

  public void Clear()
  {
    SharedPBeUnitList targetList = this.TargetList;
    if (targetList == null)
      return;
    ((IReference) targetList).Release();
  }

  public void EditorInit()
  {
  }
}
