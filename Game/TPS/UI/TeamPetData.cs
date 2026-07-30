// Decompiled with JetBrains decompiler
// Type: TPS.UI.TeamPetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPSFramework;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
namespace TPS.UI;

public class TeamPetData : TeamEntityData
{
  public PetHelpData PetData;

  public override void SetLoadData(
    int resID,
    int posIndex,
    Vector3 position,
    IUIObject3DAnimInter animaData,
    I3DOtherLoadInfo otherLoadInfo,
    Action<GameObject> callBack)
  {
    base.SetLoadData(resID, posIndex, position, animaData, otherLoadInfo, callBack);
  }

  public override void StartLoad()
  {
    this.IsLoadingComplete = false;
    EntityExtension.ShowTeamPetObject(this.ResID, this);
  }

  public override void Recycle()
  {
    if (this.id != 0)
    {
      if ((UnityEngine.Object) this.BeObject != (UnityEngine.Object) null)
      {
        Singleton<CharacterManager>.instance.RecycleShowPetAppearance(this.BeObject.transform);
        EntityExtension.HideShowCharacterObject((BaseObject) this.BeObject);
      }
      else
        EntityExtension.HideCommonEntity(this.id);
    }
    this.PetData = new PetHelpData();
  }

  protected override void SetSpecificLoadData(I3DOtherLoadInfo otherLoadInfo)
  {
    if (!(otherLoadInfo is PetHelpData petHelpData))
      petHelpData = new PetHelpData();
    this.PetData = petHelpData;
  }

  protected override void ClearSpecificData()
  {
    if ((UnityEngine.Object) this.BeObject != (UnityEngine.Object) null)
      Singleton<CharacterManager>.instance.RecycleShowPetAppearance(this.BeObject.transform);
    this.PetData = new PetHelpData();
  }
}
