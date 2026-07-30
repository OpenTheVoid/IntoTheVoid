// Decompiled with JetBrains decompiler
// Type: TPS.UI.TeamCharacterData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
namespace TPS.UI;

public class TeamCharacterData : TeamEntityData
{
  public CharaWFData OtherLoadInfo;
  public TeamEntityObj TeamEntityObject;
  public int EffectID;
  public CommonEntityObject EffectEntityObject;

  public override void SetLoadData(
    int resID,
    int posIndex,
    Vector3 position,
    IUIObject3DAnimInter animaData,
    I3DOtherLoadInfo otherLoadInfo,
    Action<GameObject> callBack)
  {
    base.SetLoadData(resID, posIndex, position, animaData, otherLoadInfo, callBack);
    this.EffectID = this.GetShowEffectID();
  }

  private int GetShowEffectID()
  {
    int showEffectId = 0;
    if (this.OtherLoadInfo.frameShtID > 0)
    {
      FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(this.OtherLoadInfo.frameShtID);
      if (frameSht != null)
      {
        CharacterUISht characterUiSht = Singleton<ExcelDataLoader>.instance.Get<CharacterUISht>(frameSht.CharacterUI);
        if (characterUiSht != null && this.PosIndex <= characterUiSht.FX_Team.Length)
          showEffectId = characterUiSht.FX_Team[this.PosIndex - 1];
      }
    }
    return showEffectId;
  }

  public override void StartLoad()
  {
    this.IsLoadingComplete = false;
    EntityExtension.ShowTeamCharacterObject(this.ResID, this);
  }

  public override void Recycle()
  {
    if (this.id != 0)
    {
      if ((UnityEngine.Object) this.TeamEntityObject != (UnityEngine.Object) null)
      {
        this.OtherLoadInfo = new CharaWFData();
        Singleton<CharacterManager>.instance.RecycleShowCharacterWeapons((BaseObject) this.TeamEntityObject);
        EntityExtension.HideShowCharacterObject((BaseObject) this.TeamEntityObject);
      }
      else
        EntityExtension.HideCommonEntity(this.id);
    }
    this.RecycleEffect();
    this.OtherLoadInfo = new CharaWFData();
  }

  public void RecycleEffect()
  {
    if (!((UnityEngine.Object) this.EffectEntityObject != (UnityEngine.Object) null))
      return;
    EntityExtension.HideCommonEntity((BaseObject) this.EffectEntityObject);
    this.EffectEntityObject = (CommonEntityObject) null;
  }

  protected override void SetSpecificLoadData(I3DOtherLoadInfo otherLoadInfo)
  {
    if (!(otherLoadInfo is CharaWFData charaWfData))
      return;
    this.OtherLoadInfo = charaWfData;
  }

  protected override void ClearSpecificData()
  {
    if ((UnityEngine.Object) this.TeamEntityObject != (UnityEngine.Object) null)
    {
      Singleton<CharacterManager>.instance.RecycleShowCharacterCommonAccessories(this.TeamEntityObject.transform);
      Singleton<CharacterManager>.instance.RecycleShowCharacterWeapons((BaseObject) this.TeamEntityObject);
      Singleton<CharacterManager>.instance.RecycleShowCharacterAccessories((BaseObject) this.TeamEntityObject);
    }
    this.OtherLoadInfo = new CharaWFData();
  }
}
