// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.StateSystem.PersistablePreset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Utility;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.StateSystem;

public class PersistablePreset : Preset
{
  [Tooltip("The serialized properties.")]
  [SerializeField]
  protected Serialization m_Data;

  public Serialization Data
  {
    get => this.m_Data;
    set => this.m_Data = value;
  }

  public static PersistablePreset CreatePreset(object obj)
  {
    return PersistablePreset.CreatePreset(obj, (MemberVisibility) 0);
  }

  public static PersistablePreset CreatePreset(object obj, MemberVisibility visibility)
  {
    Serialization serialization = new Serialization();
    serialization.Serialize(obj, false, visibility);
    PersistablePreset instance = ScriptableObject.CreateInstance<PersistablePreset>();
    instance.Data = serialization;
    return instance;
  }

  public override void Initialize(object obj, MemberVisibility visibility)
  {
    this.m_Delegates = new Preset.BaseDelegate[this.m_Data.ValueHashes.Length];
    Dictionary<int, int> valuePositionMap = new Dictionary<int, int>(this.m_Data.ValueHashes.Length);
    for (int index = 0; index < this.m_Data.ValueHashes.Length; ++index)
      valuePositionMap.Add(this.m_Data.ValueHashes[index], index);
    int newSize = 0;
    PropertyInfo[] serializedProperties = Serialization.GetSerializedProperties(obj.GetType(), visibility);
    for (int index = 0; index < serializedProperties.Length; ++index)
    {
      int key = Serialization.StringHash(serializedProperties[index].PropertyType.FullName) + Serialization.StringHash(serializedProperties[index].Name);
      if (valuePositionMap.TryGetValue(key, out int _))
      {
        System.Type type = typeof (Preset.GenericDelegate<>).MakeGenericType(serializedProperties[index].PropertyType);
        this.m_Delegates[newSize] = Activator.CreateInstance(type) as Preset.BaseDelegate;
        if (this.m_Delegates[newSize] != null)
          this.m_Delegates[newSize].Initialize(obj, serializedProperties[index], valuePositionMap, this.m_Data, visibility);
        else
          Debug.LogWarning((object) ("Warning: Unable to create preset of type " + serializedProperties[index].PropertyType?.ToString()));
        ++newSize;
      }
    }
    if (this.m_Delegates.Length == newSize)
      return;
    Array.Resize<Preset.BaseDelegate>(ref this.m_Delegates, newSize);
  }
}
