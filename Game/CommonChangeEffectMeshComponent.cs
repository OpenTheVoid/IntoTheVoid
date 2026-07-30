// Decompiled with JetBrains decompiler
// Type: CommonChangeEffectMeshComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonChangeEffectMeshComponent : CommonComponentBase
{
  public SharedPGameObject effectObject;
  public SharedPBeUnit dynamicMeshUnit;
  public CommonChangeEffectMeshComponent.IEffectChangeMesh[] effectMesh;

  public override void EditorInit()
  {
    this.effectObject = SharedPGameObject.Acquire();
    this.dynamicMeshUnit = SharedPBeUnit.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.effectObject?.SafeSetReferenceID(uid);
    CommonChangeEffectMeshComponent.IEffectChangeMesh[] effectMesh = this.effectMesh;
    if (effectMesh != null)
      effectMesh.SafeSetReferenceID(uid);
    this.dynamicMeshUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonChangeEffectMeshComponent effectMeshComponent = ReferencePool.Acquire<CommonChangeEffectMeshComponent>();
    effectMeshComponent.effectObject = this.effectObject?.Copy();
    CommonChangeEffectMeshComponent.IEffectChangeMesh[] effectMesh = this.effectMesh;
    effectMeshComponent.effectMesh = effectMesh != null ? effectMesh.Copy() : (CommonChangeEffectMeshComponent.IEffectChangeMesh[]) null;
    effectMeshComponent.dynamicMeshUnit = this.dynamicMeshUnit?.Copy();
    return (IComponent) effectMeshComponent;
  }

  public override void Clear()
  {
    SharedPGameObject effectObject = this.effectObject;
    if (effectObject != null)
      ((IReference) effectObject).Release();
    CommonChangeEffectMeshComponent.IEffectChangeMesh[] effectMesh = this.effectMesh;
    if (effectMesh != null)
      effectMesh.Release();
    SharedPBeUnit dynamicMeshUnit = this.dynamicMeshUnit;
    if (dynamicMeshUnit == null)
      return;
    ((IReference) dynamicMeshUnit).Release();
  }

  public override bool OnEnter()
  {
    if (this.effectObject == null || (Object) this.effectObject.Value == (Object) null)
    {
      LogManager.LogError("@策划 [CommonChangeEffectMeshComponent] 特效数据为null");
      return false;
    }
    if (this.effectMesh == null || this.effectMesh.Length == 0)
    {
      LogManager.LogError("@策划 [CommonChangeEffectMeshComponent] effectMesh为null");
      return false;
    }
    BeUnit beUnit = this.dynamicMeshUnit?.Value ?? this.Caster;
    if (beUnit == null || beUnit.Invalid())
    {
      LogManager.LogError($"@策划 [CommonChangeEffectMeshComponent] Mesh对象={beUnit?.beObject.name} 为null");
      return false;
    }
    foreach (CommonChangeEffectMeshComponent.IEffectChangeMesh effectChangeMesh in this.effectMesh)
      effectChangeMesh?.ChangeEffectMesh(this.effectObject.Value, beUnit.beObject.gameObject);
    return true;
  }

  public override bool OnExit() => true;

  public interface IEffectChangeMesh : 
    IReference,
    IDynamicCopy<CommonChangeEffectMeshComponent.IEffectChangeMesh>,
    IDynamicReference
  {
    void ChangeEffectMesh(GameObject effect, GameObject meshObj);
  }

  public class EffectChangeMeshData : 
    CommonChangeEffectMeshComponent.IEffectChangeMesh,
    IReference,
    IDynamicCopy<CommonChangeEffectMeshComponent.IEffectChangeMesh>,
    IDynamicReference
  {
    public SharedPString effectRootName;
    public SharedPString objectRootName;

    public void SafeSetReferenceID(int uid)
    {
      this.effectRootName?.SafeSetReferenceID(uid);
      this.objectRootName?.SafeSetReferenceID(uid);
    }

    public CommonChangeEffectMeshComponent.IEffectChangeMesh Copy()
    {
      CommonChangeEffectMeshComponent.EffectChangeMeshData effectChangeMeshData = ReferencePool.Acquire<CommonChangeEffectMeshComponent.EffectChangeMeshData>();
      effectChangeMeshData.effectRootName = this.effectRootName?.Copy();
      effectChangeMeshData.objectRootName = this.objectRootName?.Copy();
      return (CommonChangeEffectMeshComponent.IEffectChangeMesh) effectChangeMeshData;
    }

    public void Clear()
    {
      SharedPString effectRootName = this.effectRootName;
      if (effectRootName != null)
        ((IReference) effectRootName).Release();
      SharedPString objectRootName = this.objectRootName;
      if (objectRootName == null)
        return;
      ((IReference) objectRootName).Release();
    }

    public void ChangeEffectMesh(GameObject effect, GameObject meshObj)
    {
      if ((Object) effect == (Object) null || (Object) meshObj == (Object) null)
        LogManager.LogError("@策划 [CommonChangeEffectMeshComponent] 物体子节点名字为空");
      else if (this.effectRootName == null || string.IsNullOrEmpty(this.effectRootName?.Value))
        LogManager.LogError("@策划 [CommonChangeEffectMeshComponent] 特效子节点名字为空");
      else if (this.objectRootName == null || string.IsNullOrEmpty(this.objectRootName?.Value))
        LogManager.LogError("@策划 [CommonChangeEffectMeshComponent] 特效子节点名字为空");
      else if (effect.transform.childCount <= 0 || meshObj.transform.childCount <= 0)
      {
        LogManager.LogError("@策划 [CommonChangeEffectMeshComponent] 特效或者mesh对象无子节点");
      }
      else
      {
        ParticleSystem component1 = effect.transform.GetChild(0).Find(this.effectRootName.Value)?.GetComponent<ParticleSystem>();
        if ((Object) component1 == (Object) null)
        {
          LogManager.LogError($"@策划 [CommonChangeEffectMeshComponent] 没有发现 特效 {effect.name} 对应子节点 {this.effectRootName.Value} 的 ParticleSystem");
        }
        else
        {
          SkinnedMeshRenderer component2 = meshObj.transform.Find(this.objectRootName.Value)?.GetComponent<SkinnedMeshRenderer>();
          if (!(bool) (Object) component2)
          {
            LogManager.LogError($"@策划 [CommonChangeEffectMeshComponent] 没有发现 特效 {meshObj.name} 对应子节点 {this.objectRootName.Value} 的 SkinnedMeshRenderer");
          }
          else
          {
            ParticleSystem.ShapeModule shape = component1.shape;
            (shape).skinnedMeshRenderer = component2;
          }
        }
      }
    }
  }
}
