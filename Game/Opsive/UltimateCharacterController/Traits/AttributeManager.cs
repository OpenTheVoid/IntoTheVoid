// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Traits.AttributeManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Traits;

public class AttributeManager : MonoBehaviour
{
  [Tooltip("The array of Attributes on the object.")]
  [SerializeField]
  protected Attribute[] m_Attributes = new Attribute[1]
  {
    new Attribute("Health", 100f)
  };
  private Dictionary<string, Attribute> m_NameAttributeMap = new Dictionary<string, Attribute>();

  public Attribute[] Attributes
  {
    get => this.m_Attributes;
    set
    {
      if (this.m_Attributes == value)
        return;
      this.m_Attributes = value;
      if (!Application.isPlaying)
        return;
      this.Initialize();
    }
  }

  private void Awake() => this.Initialize();

  private void Initialize()
  {
    this.m_NameAttributeMap.Clear();
    for (int index = 0; index < this.m_Attributes.Length; ++index)
    {
      this.m_NameAttributeMap.Add(this.m_Attributes[index].Name, this.m_Attributes[index]);
      this.m_Attributes[index].Initialize(this.gameObject);
    }
  }

  public Attribute GetAttribute(string name)
  {
    if (string.IsNullOrEmpty(name))
      return (Attribute) null;
    Attribute attribute;
    if (this.m_NameAttributeMap.TryGetValue(name, out attribute))
      return attribute;
    Debug.LogErrorFormat("dont find attribute in gameObject={0},name={1}", new object[2]
    {
      (object) this.gameObject.name,
      (object) name
    });
    return (Attribute) null;
  }
}
