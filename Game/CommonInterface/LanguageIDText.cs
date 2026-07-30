// Decompiled with JetBrains decompiler
// Type: CommonInterface.LanguageIDText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
namespace CommonInterface;

public class LanguageIDText : StringTextBase
{
  public SharedPInt LanguageID;

  public override void SafeSetReferenceID(int uid) => this.LanguageID?.SafeSetReferenceID(uid);

  public override IStringText Copy()
  {
    LanguageIDText languageIdText = ReferencePool.Acquire<LanguageIDText>();
    languageIdText.LanguageID = this.LanguageID?.Copy();
    return (IStringText) languageIdText;
  }

  public override void Clear()
  {
    SharedPInt languageId = this.LanguageID;
    if (languageId == null)
      return;
    ((IReference) languageId).Release();
  }

  public override bool TryGet(out string text)
  {
    text = "";
    SharedPInt languageId = this.LanguageID;
    int languageID = languageId != null ? languageId.GetValue() : 0;
    if (languageID == 0)
      return false;
    text = LanguageManager.GetText(languageID);
    return true;
  }
}
