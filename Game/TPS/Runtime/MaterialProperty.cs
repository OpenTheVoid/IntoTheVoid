// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MaterialProperty
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class MaterialProperty : ColorLerpEffectComponent
{
  public string meshOwner;
  public string materialProperty;
  private int propertyId = -1;
  private Transform targetMeshTrans;
  private SkinnedMeshRenderer targetMesh;
  private List<Material> runtimeMats;

  private void TryUpdatePropertyId()
  {
    this.propertyId = Shader.PropertyToID(this.materialProperty);
  }

  public override bool CanStart(GameObject ownerObj)
  {
    if (!base.CanStart(ownerObj))
      return false;
    if ((Object) this.targetMeshTrans == (Object) null)
    {
      LogManager.LogError($"@美术:{ownerObj.name}下没有{this.meshOwner}");
      return false;
    }
    if ((Object) this.targetMesh == (Object) null)
    {
      LogManager.LogError($"@美术:{ownerObj.name},{this.meshOwner},没有SkinnedMeshRenderer");
      return false;
    }
    foreach (Material material in this.targetMesh.materials)
    {
      if ((Object) material != (Object) null)
        this.runtimeMats.Add(material);
    }
    if (this.runtimeMats.Count != 0)
      return true;
    LogManager.LogError($"@美术:{ownerObj.name},{this.meshOwner}的SkinnedMeshRenderer里没有材质");
    return false;
  }

  public override Color Getter() => this.runtimeMats[0].GetColor(this.propertyId);

  public override void Setter(Color val)
  {
    foreach (Material runtimeMat in this.runtimeMats)
      runtimeMat.SetColor(this.propertyId, val);
  }

  public override void Enter(GameObject ownerObj)
  {
    this.TryUpdatePropertyId();
    this.m_effectOwner = ownerObj;
    this.targetMeshTrans = this.m_effectOwner.transform.Find(this.meshOwner);
    if ((Object) this.targetMeshTrans != (Object) null)
      this.targetMesh = this.targetMeshTrans.gameObject.GetComponent<SkinnedMeshRenderer>();
    this.runtimeMats = new List<Material>();
  }

  public override void Exit(GameObject ownerObj) => this.runtimeMats = (List<Material>) null;
}
