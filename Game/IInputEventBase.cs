// Decompiled with JetBrains decompiler
// Type: IInputEventBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public abstract class IInputEventBase
{
  public float m_t;
  protected string m_eventKey;

  public string EventKey
  {
    get
    {
      if (this.m_eventKey == null)
        this.m_eventKey = this.GetEventKey();
      return this.m_eventKey;
    }
    set => this.m_eventKey = value;
  }

  public IInputEventBase() => this.Reset();

  public virtual void Reset() => this.m_eventKey = (string) null;

  protected virtual string GetEventKey()
  {
    if (this.m_eventKey == null)
      this.m_eventKey = this.ToString();
    return this.m_eventKey;
  }

  public virtual string Serialize() => Serializer.Serialize((object) this);

  public IInputEventBase Analysis(string data) => JsonUtility.FromJson<IInputEventBase>(data);
}
