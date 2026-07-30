// Decompiled with JetBrains decompiler
// Type: CommonBeUnitAddMaterial
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class CommonBeUnitAddMaterial : CommonComponentBase
{
  public SharedPBeUnit TargetBeUnit;
  public SharedPBool Replace;
  public SharedPBool ContainWeapon;
  public SharedPBool ContainAccessory;
  public SharedPInt MaterialID;
  public SharedPFloat Duration;
  public SharedPString SkinRenderName;
  public SharedPInt Index;
  private BeUnit target;

  public override void EditorInit()
  {
    this.TargetBeUnit = SharedPBeUnit.Acquire();
    this.Replace = SharedPBool.Acquire();
    this.MaterialID = SharedPInt.Acquire();
    this.Duration = SharedPFloat.Acquire();
    this.SkinRenderName = SharedPString.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.TargetBeUnit?.SafeSetReferenceID(uid);
    this.Replace?.SafeSetReferenceID(uid);
    this.MaterialID?.SafeSetReferenceID(uid);
    this.Duration?.SafeSetReferenceID(uid);
    this.SkinRenderName?.SafeSetReferenceID(uid);
    this.Index?.SafeSetReferenceID(uid);
    this.ContainWeapon?.SafeSetReferenceID(uid);
    this.ContainAccessory?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonBeUnitAddMaterial beUnitAddMaterial = ReferencePool.Acquire<CommonBeUnitAddMaterial>();
    beUnitAddMaterial.TargetBeUnit = this.TargetBeUnit?.Copy();
    beUnitAddMaterial.Replace = this.Replace?.Copy();
    beUnitAddMaterial.MaterialID = this.MaterialID?.Copy();
    beUnitAddMaterial.Duration = this.Duration?.Copy();
    beUnitAddMaterial.SkinRenderName = this.SkinRenderName?.Copy();
    beUnitAddMaterial.Index = this.Index?.Copy();
    beUnitAddMaterial.ContainWeapon = this.ContainWeapon?.Copy();
    beUnitAddMaterial.ContainAccessory = this.ContainAccessory?.Copy();
    return (IComponent) beUnitAddMaterial;
  }

  public override void Clear()
  {
    SharedPBeUnit targetBeUnit = this.TargetBeUnit;
    if (targetBeUnit != null)
      ((IReference) targetBeUnit).Release();
    SharedPBool replace = this.Replace;
    if (replace != null)
      ((IReference) replace).Release();
    SharedPInt materialId = this.MaterialID;
    if (materialId != null)
      ((IReference) materialId).Release();
    SharedPFloat duration = this.Duration;
    if (duration != null)
      ((IReference) duration).Release();
    SharedPString skinRenderName = this.SkinRenderName;
    if (skinRenderName != null)
      ((IReference) skinRenderName).Release();
    SharedPInt index = this.Index;
    if (index != null)
      ((IReference) index).Release();
    SharedPBool containWeapon = this.ContainWeapon;
    if (containWeapon != null)
      ((IReference) containWeapon).Release();
    SharedPBool containAccessory = this.ContainAccessory;
    if (containAccessory == null)
      return;
    ((IReference) containAccessory).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt materialId = this.MaterialID;
    int resID = materialId != null ? materialId.Value : 0;
    if (resID == 0)
      return false;
    this.target = this.Owner;
    if (this.TargetBeUnit != null && this.TargetBeUnit.Value != null)
      this.target = this.TargetBeUnit.Value;
    string skinRenderName = this.SkinRenderName?.Value ?? "";
    SharedPFloat duration1 = this.Duration;
    float duration = (float) (duration1 != null ? (double) duration1.Value : 0.0);
    string path = "";
    SharedPBool replace1 = this.Replace;
    bool replace = (replace1 != null ? (replace1.Value ? 1 : 0) : 0) != 0;
    SharedPInt index1 = this.Index;
    int index = index1 != null ? index1.Value : -1;
    SharedPBool containWeapon1 = this.ContainWeapon;
    bool containWeapon = (containWeapon1 != null ? (containWeapon1.Value ? 1 : 0) : 0) != 0;
    SharedPBool containAccessory1 = this.ContainAccessory;
    bool containAccessory = (containAccessory1 != null ? (containAccessory1.Value ? 1 : 0) : 0) != 0;
    if (ResourceSheetMananger.GetPath(resID, ref path))
      ResourceManager.LoadAsset<Material>(AssetPathUtility.GetVFXMaterialAsset(path), (CallBack<Material>) (material =>
      {
        if (this.target == null || (Object) this.target.beObject == (Object) null || this.target.beObject.skinRenderGroup == null)
          return;
        if (replace)
        {
          this.target.beObject.skinRenderGroup.ReplaceMat(skinRenderName, material, duration, index);
          if (containWeapon)
            ((CharacterSkinRendererGroup) this.target.beObject.skinRenderGroup).ReplaceWeaponMat(skinRenderName, material, duration, index);
          if (!containAccessory)
            return;
          ((CharacterSkinRendererGroup) this.target.beObject.skinRenderGroup).ReplaceAccessoryMat(skinRenderName, material, duration, index);
        }
        else
        {
          this.target.beObject.skinRenderGroup.AddMat(skinRenderName, material, duration);
          if (containWeapon)
            ((CharacterSkinRendererGroup) this.target.beObject.skinRenderGroup).AddWeaponMat(skinRenderName, material, duration);
          if (!containAccessory)
            return;
          ((CharacterSkinRendererGroup) this.target.beObject.skinRenderGroup).AddAccessoryMat(skinRenderName, material, duration);
        }
      }));
    return true;
  }

  public override bool OnExit()
  {
    if (this.target != null && (Object) this.target.beObject != (Object) null)
    {
      SharedPBool replace = this.Replace;
      int num = replace != null ? (replace.Value ? 1 : 0) : 0;
      SharedPBool containWeapon = this.ContainWeapon;
      bool flag1 = containWeapon != null && containWeapon.Value;
      SharedPBool containAccessory = this.ContainAccessory;
      bool flag2 = containAccessory != null && containAccessory.Value;
      if (num != 0)
      {
        this.target.beObject.skinRenderGroup.ResetSkin();
        if (flag1)
          ((CharacterSkinRendererGroup) this.target.beObject.skinRenderGroup).ResetWeaponSkin();
        if (flag2)
          ((CharacterSkinRendererGroup) this.target.beObject.skinRenderGroup).ResetAccessorySkin();
      }
      else
      {
        this.target.beObject.skinRenderGroup.ResetMat();
        if (flag1)
          ((CharacterSkinRendererGroup) this.target.beObject.skinRenderGroup).ResetWeaponMat();
        if (flag2)
          ((CharacterSkinRendererGroup) this.target.beObject.skinRenderGroup).ResetAccessoryMat();
      }
    }
    return true;
  }
}
