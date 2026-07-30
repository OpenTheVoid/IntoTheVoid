// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DItemData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

public class UIObject3DItemData : UIObject3DDataBase, IObject3DLoad
{
  public override void StartLoad()
  {
    this.IsLoadingComplete = false;
    EntityExtension.UIObject3DShowNormalEntity(this, this.ResPath);
  }

  public override void Recycle()
  {
    if (this.id == 0)
      return;
    if ((Object) this.BeObject != (Object) null)
      EntityExtension.HideShowItemObject((BaseObject) this.BeObject);
    else
      EntityExtension.HideCommonEntity(this.id);
  }

  protected override void ClearSpecificData()
  {
  }

  protected override void SetSpecificLoadData(I3DOtherLoadInfo otherLoadInfo)
  {
  }

  public override void UpdateAnimatorParam()
  {
    if (this.aniData == null)
      return;
    ((UIObject3DObjectBase) this.BeObject).SetAnimatorParam(this.aniData.ParamterHashID, this.aniData.aniType);
  }
}
