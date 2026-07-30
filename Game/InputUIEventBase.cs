// Decompiled with JetBrains decompiler
// Type: InputUIEventBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public abstract class InputUIEventBase : IInputEventBase
{
  public string m_name;
  public string m_compName;
  public InputUIEventType m_type;
  public string m_pram;
  public long m_eventID;

  public InputUIEventBase()
  {
    this.m_name = "";
    this.m_compName = "";
  }

  public InputUIEventBase(long eventID, InputUIEventType type)
  {
    this.m_eventID = eventID;
    this.m_type = type;
  }

  protected override string GetEventKey() => this.m_eventID.ToString() + this.m_type.ToString();

  public static string GetEventKey(long eventID, InputUIEventType type)
  {
    return eventID.ToString() + type.ToString();
  }
}
