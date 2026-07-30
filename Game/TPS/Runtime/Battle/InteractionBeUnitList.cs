// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.InteractionBeUnitList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime.Battle;

public class InteractionBeUnitList : 
  ICommonBeUnitList,
  IDynamicParams<ICommonBeUnitList>,
  IDynamicReference,
  IDynamicCopy<ICommonBeUnitList>,
  IReference,
  IDynamicEditorInit
{
  public bool Invoke(ref List<BeUnit> list)
  {
    if (list == null)
      return false;
    list.AddRange((IEnumerable<BeUnit>) Singleton<InteractiveManager>.GetInstance().GetAllUnitAsBeUnit());
    return true;
  }

  public void SafeSetReferenceID(int id)
  {
  }

  public ICommonBeUnitList Copy()
  {
    return (ICommonBeUnitList) ReferencePool.Acquire<InteractionBeUnitList>();
  }

  public void Clear()
  {
  }

  public void EditorInit()
  {
  }
}
