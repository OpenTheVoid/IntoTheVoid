// Decompiled with JetBrains decompiler
// Type: TPS.Lua.ScriptReference
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.Lua;

[Serializable]
public class ScriptReference : ISerializationCallbackReceiver
{
  [SerializeField]
  protected TextAsset text;
  [SerializeField]
  protected string filename;
  [SerializeField]
  protected ScriptReferenceType type;

  public virtual ScriptReferenceType Type
  {
    get => this.type;
    set => this.type = value;
  }

  public virtual TextAsset Text
  {
    get => this.text;
    set => this.text = value;
  }

  public virtual string Filename
  {
    get => this.filename;
    set => this.filename = value;
  }

  public void OnAfterDeserialize()
  {
    switch (this.type)
    {
      case ScriptReferenceType.TextAsset:
        this.filename = (string) null;
        break;
      case ScriptReferenceType.Filename:
        this.text = (TextAsset) null;
        break;
    }
  }

  public void OnBeforeSerialize()
  {
    switch (this.type)
    {
      case ScriptReferenceType.TextAsset:
        this.filename = (string) null;
        break;
      case ScriptReferenceType.Filename:
        this.text = (TextAsset) null;
        break;
    }
  }
}
