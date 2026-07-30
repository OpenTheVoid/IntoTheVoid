// Decompiled with JetBrains decompiler
// Type: CommonInterface.InputStringText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CommonInterface;

public class InputStringText : StringTextBase
{
  public SharedPString Text;

  public override void SafeSetReferenceID(int uid) => this.Text?.SafeSetReferenceID(uid);

  public override IStringText Copy()
  {
    InputStringText inputStringText = ReferencePool.Acquire<InputStringText>();
    inputStringText.Text = this.Text?.Copy();
    return (IStringText) inputStringText;
  }

  public override void Clear()
  {
    SharedPString text = this.Text;
    if (text == null)
      return;
    ((IReference) text).Release();
  }

  public override bool TryGet(out string text)
  {
    text = "";
    if (this.Text == null)
      return false;
    text = this.Text.GetValue();
    return true;
  }
}
