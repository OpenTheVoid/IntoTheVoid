// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MaterialFloatProperty
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class MaterialFloatProperty : FloatLerpEffectComponent
{
  public bool changeAllChild;
  public string meshOwner;
  public string materialProperty;
  private int propertyId = -1;
  private Transform targetMeshTrans;
  private SkinnedMeshRenderer[] targetMesh;
  private List<Material> runtimeMats;

  private void TryUpdatePropertyId()
  {
    this.propertyId = Shader.PropertyToID(this.materialProperty);
  }

  public override bool CanStart(GameObject ownerObj)
  {
    if (!base.CanStart(ownerObj))
      return false;
    if (this.changeAllChild)
    {
      if (this.targetMesh == null)
      {
        LogManager.LogError($"@美术:{ownerObj.name}子物体下没有SkinnedMeshRenderer");
        return false;
      }
      foreach (Renderer renderer in this.targetMesh)
      {
        foreach (Material material in renderer.materials)
        {
          if ((Object) material != (Object) null)
            this.runtimeMats.Add(material);
        }
      }
      if (this.runtimeMats.Count == 0)
      {
        LogManager.LogError($"@美术:{ownerObj.name}子物体下所有的SkinnedMeshRenderer里没有材质");
        return false;
      }
    }
    else
    {
      if ((Object) this.targetMeshTrans == (Object) null)
      {
        LogManager.LogError($"@美术:{ownerObj.name}下没有{this.meshOwner}");
        return false;
      }
      if ((Object) this.targetMesh[0] == (Object) null)
      {
        LogManager.LogError($"@美术:{ownerObj.name},{this.meshOwner},没有MeshRenderer");
        return false;
      }
      foreach (Material material in this.targetMesh[0].materials)
      {
        if ((Object) material != (Object) null)
          this.runtimeMats.Add(material);
      }
      if (this.runtimeMats.Count == 0)
      {
        LogManager.LogError($"@美术:{ownerObj.name},{this.meshOwner}的SkinnedMeshRenderer里没有材质");
        return false;
      }
    }
    return true;
  }

  public override float Getter() => this.runtimeMats[0].GetFloat(this.propertyId);

  public override void Setter(float val)
  {
    foreach (Material runtimeMat in this.runtimeMats)
      runtimeMat.SetFloat(this.propertyId, val);
  }

  public override void Enter(GameObject ownerObj)
  {
    this.TryUpdatePropertyId();
    this.m_effectOwner = ownerObj;
    if (this.changeAllChild)
    {
      this.targetMesh = this.m_effectOwner.gameObject.GetComponents<SkinnedMeshRenderer>();
    }
    else
    {
      this.targetMeshTrans = this.m_effectOwner.transform.Find(this.meshOwner);
      if ((Object) this.targetMeshTrans != (Object) null)
      {
        this.targetMesh = new SkinnedMeshRenderer[1];
        this.targetMesh[0] = this.targetMeshTrans.gameObject.GetComponent<SkinnedMeshRenderer>();
      }
    }
    this.runtimeMats = new List<Material>();
  }

  public override void Exit(GameObject ownerObj)
  {
    this.targetMesh = (SkinnedMeshRenderer[]) null;
    this.runtimeMats = (List<Material>) null;
  }
}
