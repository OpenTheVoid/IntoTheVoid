// Decompiled with JetBrains decompiler
// Type: ModifyMaterialPropertiesComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class ModifyMaterialPropertiesComponent : EntityComponentBase
{
  public SharedPString PropertyName;
  public ModifyMaterialPropertiesComponent.IPropertyValue PropertyValue;

  public override void OnAwake(int uid)
  {
    this.PropertyName?.SafeSetReferenceID(uid);
    this.PropertyValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ModifyMaterialPropertiesComponent propertiesComponent = ReferencePool.Acquire<ModifyMaterialPropertiesComponent>();
    propertiesComponent.PropertyName = this.PropertyName?.Copy();
    propertiesComponent.PropertyValue = this.PropertyValue?.Copy();
    return (IComponent) propertiesComponent;
  }

  public override void Clear()
  {
    SharedPString propertyName = this.PropertyName;
    if (propertyName != null)
      ((IReference) propertyName).Release();
    ModifyMaterialPropertiesComponent.IPropertyValue propertyValue = this.PropertyValue;
    if (propertyValue == null)
      return;
    ((IReference) propertyValue).Release();
  }

  public override bool OnEnter()
  {
    if (this.PropertyName == null)
      return false;
    MeshRenderer[] componentsInChildren = this.m_EntityObj.GetComponentsInChildren<MeshRenderer>();
    if (componentsInChildren == null)
      return false;
    this.PropertyValue?.Invoke(this.PropertyName?.Value, componentsInChildren);
    return true;
  }

  public override bool OnExit() => true;

  public interface IPropertyValue : 
    IDynamicParams<ModifyMaterialPropertiesComponent.IPropertyValue>,
    IDynamicReference,
    IDynamicCopy<ModifyMaterialPropertiesComponent.IPropertyValue>,
    IReference,
    IDynamicEditorInit
  {
    void Invoke(string property, MeshRenderer[] meshRenderers);
  }

  public class Color32Value : 
    ModifyMaterialPropertiesComponent.IPropertyValue,
    IDynamicParams<ModifyMaterialPropertiesComponent.IPropertyValue>,
    IDynamicReference,
    IDynamicCopy<ModifyMaterialPropertiesComponent.IPropertyValue>,
    IReference,
    IDynamicEditorInit
  {
    public Color Color;
    public SharedPFloat Intensity;

    public void SafeSetReferenceID(int uid) => this.Intensity?.SafeSetReferenceID(uid);

    public ModifyMaterialPropertiesComponent.IPropertyValue Copy()
    {
      ModifyMaterialPropertiesComponent.Color32Value color32Value = ReferencePool.Acquire<ModifyMaterialPropertiesComponent.Color32Value>();
      color32Value.Color = this.Color;
      color32Value.Intensity = this.Intensity?.Copy();
      return (ModifyMaterialPropertiesComponent.IPropertyValue) color32Value;
    }

    public void Clear()
    {
      SharedPFloat intensity = this.Intensity;
      if (intensity == null)
        return;
      ((IReference) intensity).Release();
    }

    public void Invoke(string property, MeshRenderer[] meshRenderers)
    {
      if (this.Intensity != null)
      {
        float num = Mathf.Pow(2f, this.Intensity.Value);
        this.Color = new Color(this.Color.r * num, this.Color.g * num, this.Color.b * num, this.Color.a);
      }
      for (int index = 0; index < meshRenderers.Length; ++index)
      {
        MeshRenderer meshRenderer = meshRenderers[index];
        if (!meshRenderer.material.HasProperty(property))
          break;
        meshRenderer.material.SetColor(property, this.Color);
      }
    }

    public void EditorInit()
    {
    }
  }
}
