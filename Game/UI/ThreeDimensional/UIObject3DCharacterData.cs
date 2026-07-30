// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.UIObject3DCharacterData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

public class UIObject3DCharacterData : UIObject3DDataBase, IObject3DLoad
{
  public CharaWFData WeaponFrameData;

  public override void StartLoad()
  {
    this.IsLoadingComplete = false;
    EntityExtension.Show3DUICharacterObject(this, this.ResPath);
  }

  public override void Recycle()
  {
    if (this.id != 0)
    {
      if ((Object) this.BeObject != (Object) null)
      {
        ((UIObject3DCharacterObject) this.BeObject).ResetDissollve();
        EntityExtension.HideShowCharacterObject((BaseObject) this.BeObject);
      }
      else
        EntityExtension.HideCommonEntity(this.id);
    }
    this.WeaponFrameData = new CharaWFData();
  }

  protected override void SetSpecificLoadData(I3DOtherLoadInfo otherLoadInfo)
  {
    if (!(otherLoadInfo is CharaWFData charaWfData))
      charaWfData = new CharaWFData();
    this.WeaponFrameData = charaWfData;
  }

  protected override void ClearSpecificData()
  {
    if ((Object) this.BeObject != (Object) null && this.BeObject.Id == this.Id)
    {
      Singleton<CharacterManager>.instance.RecycleShowCharacterCommonAccessories(this.BeObject.transform);
      Singleton<CharacterManager>.instance.RecycleShowCharacterWeapons((BaseObject) this.BeObject);
      Singleton<CharacterManager>.instance.RecycleShowCharacterAccessories((BaseObject) this.BeObject);
    }
    this.WeaponFrameData = new CharaWFData();
  }

  public override void UpdateAnimatorParam()
  {
    if (this.aniData == null)
      return;
    ((UIObject3DObjectBase) this.BeObject).SetAnimatorParam(this.aniData.ParamterHashID, this.aniData.aniType);
  }
}
