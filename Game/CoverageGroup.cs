// Decompiled with JetBrains decompiler
// Type: CoverageGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using TPS.RunTime;

#nullable disable
[Serializable]
public class CoverageGroup : IDynamicCopy<CoverageGroup>, IDynamicReference, IReference
{
  public EntityTriggerType eType;
  public int Index;
  public IEntityComponent com;

  public CoverageGroup Copy()
  {
    CoverageGroup coverageGroup = ReferencePool.Acquire<CoverageGroup>();
    coverageGroup.eType = this.eType;
    coverageGroup.Index = this.Index;
    coverageGroup.com = (IEntityComponent) this.com?.Copy();
    return coverageGroup;
  }

  private static IEnumerable GetComponentName()
  {
    ValueDropdownList<IEntityComponent> componentName = new ValueDropdownList<IEntityComponent>();
    foreach (Type type in EditorTool.GetAllChildClassByInterface(typeof (IEntityComponent)))
    {
      object[] customAttributes = type.GetCustomAttributes(typeof (LabelTextAttribute), false);
      if (customAttributes.Length != 0)
      {
        object obj = customAttributes[0];
        componentName.Add(((LabelTextAttribute) obj).Text, (IEntityComponent) Activator.CreateInstance(type));
      }
    }
    return (IEnumerable) componentName;
  }

  public void Clear()
  {
    IEntityComponent com = this.com;
    if (com == null)
      return;
    ((IReference) com).Release();
  }

  public void SafeSetReferenceID(int uid) => this.com?.OnAwake(uid);
}
