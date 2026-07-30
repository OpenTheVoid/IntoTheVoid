// Decompiled with JetBrains decompiler
// Type: SetMaterialParamByCampComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.Lua;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class SetMaterialParamByCampComponent : EntityComponentBase
{
  public LandMarkType landMarkType;
  public SetMaterialParamByCampComponent.MaterialInfo[] materialInfos;

  public override void EditorInit()
  {
    this.materialInfos = new SetMaterialParamByCampComponent.MaterialInfo[1];
    this.materialInfos[0] = new SetMaterialParamByCampComponent.MaterialInfo();
    this.materialInfos[0].EditorInit();
    base.EditorInit();
  }

  public override void OnAwake(int uid)
  {
    SetMaterialParamByCampComponent.MaterialInfo[] materialInfos = this.materialInfos;
    if (materialInfos == null)
      return;
    materialInfos.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SetMaterialParamByCampComponent paramByCampComponent = ReferencePool.Acquire<SetMaterialParamByCampComponent>();
    SetMaterialParamByCampComponent.MaterialInfo[] materialInfos = this.materialInfos;
    paramByCampComponent.materialInfos = materialInfos != null ? materialInfos.Copy() : (SetMaterialParamByCampComponent.MaterialInfo[]) null;
    paramByCampComponent.landMarkType = this.landMarkType;
    return (IComponent) paramByCampComponent;
  }

  public override void Clear()
  {
    SetMaterialParamByCampComponent.MaterialInfo[] materialInfos = this.materialInfos;
    if (materialInfos == null)
      return;
    materialInfos.Release();
  }

  public override bool OnEnter()
  {
    this.Register();
    this.RefreshMaterialParam();
    return true;
  }

  private void Register()
  {
    GlobalEvent.AddEvent("MilestoneEventRefresh", new EventHandle(this.RefreshMaterialParam));
  }

  private void UnRegister()
  {
    GlobalEvent.RemoveEvent("MilestoneEventRefresh", new EventHandle(this.RefreshMaterialParam));
  }

  private void RefreshMaterialParam(object[] args) => this.RefreshMaterialParam();

  private void RefreshMaterialParam()
  {
    MilestoneInfo milestoneInfo = GameEntry.Lua.GetMilestoneInfo(60500054, (int) this.landMarkType);
    if (milestoneInfo == null)
      return;
    for (int index = this.materialInfos.Length - 1; index >= 0; --index)
    {
      SetMaterialParamByCampComponent.MaterialInfo materialInfo = this.materialInfos[index];
      int num1 = materialInfo.Progress.Value;
      SharedPString gameObjectName = materialInfo.gameObjectName;
      int num2 = materialInfo.MaterialIndex.Value;
      string name = materialInfo.paramName.Value;
      int num3 = materialInfo.paramValue.Value;
      if (milestoneInfo.Progress >= num1)
      {
        GameObject gameObject = this.m_Entity.GetOwner.beObject.gameObject;
        GameObject childByName = this.FindChildByName(gameObject, gameObjectName.Value);
        if ((UnityEngine.Object) childByName == (UnityEngine.Object) null)
        {
          LogManager.LogError($"SetMaterialParamByCampComponent: GameObject '{gameObjectName.Value}' not found in children of {gameObject.name}");
        }
        else
        {
          Renderer component = childByName.GetComponent<Renderer>();
          if ((UnityEngine.Object) component == (UnityEngine.Object) null)
            LogManager.LogError("SetMaterialParamByCampComponent: Renderer not found on object");
          else if (component.sharedMaterials.Length >= num2)
          {
            MaterialPropertyBlock properties = new MaterialPropertyBlock();
            component.GetPropertyBlock(properties, num2 - 1);
            properties.SetInt(name, num3);
            component.SetPropertyBlock(properties, num2 - 1);
          }
        }
      }
    }
  }

  private GameObject FindChildByName(GameObject parent, string name)
  {
    if ((UnityEngine.Object) parent == (UnityEngine.Object) null || string.IsNullOrEmpty(name))
      return (GameObject) null;
    Transform transform1 = parent.transform.Find(name);
    if ((UnityEngine.Object) transform1 != (UnityEngine.Object) null)
      return transform1.gameObject;
    foreach (Transform transform2 in parent.transform)
    {
      if (transform2.name == name)
        return transform2.gameObject;
      GameObject childByName = this.FindChildByName(transform2.gameObject, name);
      if ((UnityEngine.Object) childByName != (UnityEngine.Object) null)
        return childByName;
    }
    return (GameObject) null;
  }

  public override bool OnExit()
  {
    this.UnRegister();
    return true;
  }

  [Serializable]
  public class MaterialInfo : IReference, IDynamicEditorInit
  {
    public SharedPInt Progress;
    public SharedPString gameObjectName;
    public SharedPInt MaterialIndex;
    public SharedPString paramName;
    public SharedPInt paramValue;

    public void EditorInit()
    {
      this.Progress = SharedPInt.Acquire();
      this.MaterialIndex = SharedPInt.Acquire();
      this.paramName = SharedPString.Acquire();
      this.paramValue = SharedPInt.Acquire();
      this.gameObjectName = SharedPString.Acquire();
    }

    public void OnAwake(int uid)
    {
      this.Progress?.SafeSetReferenceID(uid);
      this.MaterialIndex?.SafeSetReferenceID(uid);
      this.paramName?.SafeSetReferenceID(uid);
      this.paramValue?.SafeSetReferenceID(uid);
      this.gameObjectName?.SafeSetReferenceID(uid);
    }

    public SetMaterialParamByCampComponent.MaterialInfo Copy()
    {
      SetMaterialParamByCampComponent.MaterialInfo materialInfo = ReferencePool.Acquire<SetMaterialParamByCampComponent.MaterialInfo>();
      materialInfo.Progress = this.Progress?.Copy();
      materialInfo.MaterialIndex = this.MaterialIndex?.Copy();
      materialInfo.paramName = this.paramName?.Copy();
      materialInfo.paramValue = this.paramValue?.Copy();
      materialInfo.gameObjectName = this.gameObjectName?.Copy();
      return materialInfo;
    }

    public void Clear()
    {
      SharedPInt progress = this.Progress;
      if (progress != null)
        ((IReference) progress).Release();
      SharedPInt materialIndex = this.MaterialIndex;
      if (materialIndex != null)
        ((IReference) materialIndex).Release();
      SharedPString paramName = this.paramName;
      if (paramName != null)
        ((IReference) paramName).Release();
      SharedPInt paramValue = this.paramValue;
      if (paramValue != null)
        ((IReference) paramValue).Release();
      SharedPString gameObjectName = this.gameObjectName;
      if (gameObjectName == null)
        return;
      ((IReference) gameObjectName).Release();
    }
  }
}
