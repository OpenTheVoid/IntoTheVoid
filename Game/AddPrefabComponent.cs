// Decompiled with JetBrains decompiler
// Type: AddPrefabComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class AddPrefabComponent : EntityComponentBase
{
  public SharedPInt beObj;
  public SharedPVector3 scale;
  public SharedPVector3 offsetPos;
  public SharedPVector3 rotation;

  public override void OnAwake(int uid)
  {
    this.beObj?.SafeSetReferenceID(uid);
    this.scale?.SafeSetReferenceID(uid);
    this.offsetPos?.SafeSetReferenceID(uid);
    this.rotation?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    AddPrefabComponent addPrefabComponent = ReferencePool.Acquire<AddPrefabComponent>();
    addPrefabComponent.beObj = this.beObj?.Copy();
    addPrefabComponent.scale = this.scale?.Copy();
    addPrefabComponent.offsetPos = this.offsetPos?.Copy();
    addPrefabComponent.rotation = this.rotation?.Copy();
    return (IComponent) addPrefabComponent;
  }

  public override void Clear()
  {
    SharedPInt beObj = this.beObj;
    if (beObj != null)
      ((IReference) beObj).Release();
    SharedPVector3 scale = this.scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPVector3 offsetPos = this.offsetPos;
    if (offsetPos != null)
      ((IReference) offsetPos).Release();
    SharedPVector3 rotation = this.rotation;
    if (rotation == null)
      return;
    ((IReference) rotation).Release();
  }

  public override bool OnEnter()
  {
    if (this.beObj == null)
      return false;
    EntityExtension.ShowCommonEntity(this.beObj.Value, (TPSFramework.CreateBeObjectSuccessCallback) (effect_obj =>
    {
      if ((Object) effect_obj == (Object) null)
      {
        LogManager.LogError($"@策划 [RES_LOADERROR] ---> ID: {this.m_Entity.ExcelID} ---> pathID:{this.beObj.Value}");
      }
      else
      {
        effect_obj.transform.localPosition = Vector3.zero;
        effect_obj.gameObject.CustomActive(true);
        effect_obj.transform.localPosition = effect_obj.transform.localPosition + this.offsetPos.Value;
        effect_obj.transform.localEulerAngles = this.rotation.Value;
        effect_obj.transform.localScale = this.scale.Value;
      }
    }));
    return base.OnEnter();
  }

  public override bool OnExit() => base.OnExit();
}
