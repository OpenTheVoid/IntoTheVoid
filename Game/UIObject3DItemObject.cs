// Decompiled with JetBrains decompiler
// Type: UIObject3DItemObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
public class UIObject3DItemObject : UIObject3DObjectBase
{
  protected override bool IsValidUserData(object userData) => userData is UIObject3DItemData;

  protected override UIObject3DDataBase GetLoadData(object userData)
  {
    return (UIObject3DDataBase) (userData as UIObject3DItemData);
  }

  protected override void OnLoadEntityEnd(UIObject3DDataBase data)
  {
    this.SetResEntityComponent();
    this.SetAnimatorParamBase(data);
  }

  protected override void OnAnimationLoadComplete() => this.LoadEnd();

  private void LoadEnd()
  {
    if (!(this.entityData is UIObject3DItemData entityData))
      return;
    if ((Object) entityData.object3DScript == (Object) null)
      LogManager.LogError("[LoadEnd] BUG:normalLoad.object3DScript == null");
    else
      entityData.object3DScript?.LoadAssetEnd((IObject3DLoad) entityData);
    entityData.IsLoadingComplete = true;
  }
}
