// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.SharedTokenType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace BehaviorDesigner.Runtime;

public class SharedTokenType : SharedVariable<TokenType>
{
  public static implicit operator SharedTokenType(TokenType value)
  {
    SharedTokenType sharedTokenType = new SharedTokenType();
    sharedTokenType.mValue = value;
    return sharedTokenType;
  }
}
