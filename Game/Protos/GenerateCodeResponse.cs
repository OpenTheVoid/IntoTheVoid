// Decompiled with JetBrains decompiler
// Type: Protos.GenerateCodeResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GenerateCodeResponse : 
  IMessage<GenerateCodeResponse>,
  IMessage,
  IEquatable<GenerateCodeResponse>,
  IDeepCloneable<GenerateCodeResponse>
{
  private static readonly MessageParser<GenerateCodeResponse> _parser = new MessageParser<GenerateCodeResponse>((Func<GenerateCodeResponse>) (() => new GenerateCodeResponse()));
  private UnknownFieldSet _unknownFields;
  public const int MyInviteCodeFieldNumber = 1;
  private string myInviteCode_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<GenerateCodeResponse> Parser => GenerateCodeResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ConveneReflection.Descriptor.MessageTypes[4];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GenerateCodeResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GenerateCodeResponse()
  {
  }

  [DebuggerNonUserCode]
  public GenerateCodeResponse(GenerateCodeResponse other)
    : this()
  {
    this.myInviteCode_ = other.myInviteCode_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GenerateCodeResponse Clone() => new GenerateCodeResponse(this);

  [DebuggerNonUserCode]
  public string MyInviteCode
  {
    get => this.myInviteCode_;
    set => this.myInviteCode_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GenerateCodeResponse);

  [DebuggerNonUserCode]
  public bool Equals(GenerateCodeResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.MyInviteCode != other.MyInviteCode) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.MyInviteCode.Length != 0)
      hashCode ^= this.MyInviteCode.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.MyInviteCode.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.MyInviteCode);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.MyInviteCode.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.MyInviteCode);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GenerateCodeResponse other)
  {
    if (other == null)
      return;
    if (other.MyInviteCode.Length != 0)
      this.MyInviteCode = other.MyInviteCode;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.MyInviteCode = input.ReadString();
    }
  }
}
