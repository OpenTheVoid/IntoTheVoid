// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DPetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

public class UIObject3DPetData : UIObject3DDataBase, IObject3DLoad
{
  public PetHelpData PetData;

  public override void StartLoad()
  {
    this.IsLoadingComplete = false;
    EntityExtension.Show3DUIPetObject(this, this.ResPath);
  }

  public override void Recycle()
  {
    if (this.id == 0)
      return;
    if ((Object) this.BeObject != (Object) null)
    {
      ((UIObject3DPetObject) this.BeObject).ResetDissollve();
      Singleton<CharacterManager>.instance.RecycleShowPetAppearance(this.BeObject.transform);
      EntityExtension.HideShowCharacterObject((BaseObject) this.BeObject);
    }
    else
      EntityExtension.HideCommonEntity(this.id);
  }

  protected override void SetSpecificLoadData(I3DOtherLoadInfo otherLoadInfo)
  {
    if (!(otherLoadInfo is PetHelpData petHelpData))
      petHelpData = new PetHelpData();
    this.PetData = petHelpData;
  }

  protected override void ClearSpecificData()
  {
    if ((Object) this.BeObject != (Object) null)
      Singleton<CharacterManager>.instance.RecycleShowPetAppearance(this.BeObject.transform);
    this.PetData = new PetHelpData();
  }

  public override void UpdateAnimatorParam()
  {
    if (this.aniData == null)
      return;
    ((UIObject3DObjectBase) this.BeObject).SetAnimatorParam(this.aniData.ParamterHashID, this.aniData.aniType);
  }
}
