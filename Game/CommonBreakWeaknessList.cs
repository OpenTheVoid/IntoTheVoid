// Decompiled with JetBrains decompiler
// Type: CommonBreakWeaknessList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonBreakWeaknessList : CommonComponentBase
{
  public SharedPGameObjectList PointObjectList;

  public override void EditorInit() => this.PointObjectList = SharedPGameObjectList.Acquire();

  public override void OnAwake(int uid) => this.PointObjectList?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonBreakWeaknessList breakWeaknessList = ReferencePool.Acquire<CommonBreakWeaknessList>();
    breakWeaknessList.PointObjectList = this.PointObjectList?.Copy();
    return (IComponent) breakWeaknessList;
  }

  public override void Clear()
  {
    SharedPGameObjectList pointObjectList = this.PointObjectList;
    if (pointObjectList == null)
      return;
    ((IReference) pointObjectList).Release();
  }

  public override bool OnEnter()
  {
    if (this.PointObjectList == null || this.PointObjectList.Value == null)
      return false;
    foreach (GameObject gameObject in this.PointObjectList.Value)
    {
      HurtBox component = gameObject.GetComponent<HurtBox>();
      if (!((Object) component == (Object) null))
      {
        if (component.AttachPointUnit != null)
        {
          if (component.AttachPointUnit.attachPointSht.ShowUIBlood && !component.AttachPointUnit.IsBroken)
            component.AttachPointUnit.Break();
        }
        else
          break;
      }
      else
        break;
    }
    return true;
  }

  public override bool OnExit() => true;
}
