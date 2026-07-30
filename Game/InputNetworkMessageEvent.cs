// Decompiled with JetBrains decompiler
// Type: InputNetworkMessageEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.Net;

#nullable disable
public class InputNetworkMessageEvent : IInputEventBase
{
  public string m_MessgaeType = "";
  public string m_content = "";
  public Contract contracvt;
  private Dictionary<string, object> m_data;

  public Dictionary<string, object> Data
  {
    get
    {
      if (this.m_data == null && (this.m_content == null || !(this.m_content != "")))
        this.m_data = new Dictionary<string, object>();
      return this.m_data;
    }
    set => this.m_data = value;
  }

  public override void Reset()
  {
    base.Reset();
    this.m_content = (string) null;
  }

  protected override string GetEventKey() => this.m_MessgaeType;

  public override string Serialize()
  {
    if (this.m_content == null || this.m_content == "")
      this.m_content = Serializer.Serialize((object) this.Data);
    return base.Serialize();
  }
}
