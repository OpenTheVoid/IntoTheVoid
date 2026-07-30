// Decompiled with JetBrains decompiler
// Type: CommonDebugComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
public class CommonDebugComponent : CommonComponentBase
{
  public SharedPString text;
  public SharedPBool logError;

  public override void EditorInit()
  {
    this.text = SharedPString.Acquire();
    this.logError = SharedPBool.Acquire();
  }

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.OnEnter(this.Self);
    return true;
  }

  public override void OnEnter(BaseUnit context)
  {
    int uid = context.UID;
    int excelId = context.ExcelID;
    string str = this.text?.GetValue(uid) ?? "";
    if (this.logError == null || !this.logError.GetValue(uid))
      return;
    LogManager.LogError(excelId.ToString() + str);
  }

  public override bool OnExit() => true;
}
