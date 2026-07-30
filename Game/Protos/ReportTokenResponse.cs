// Decompiled with JetBrains decompiler
// Type: Protos.ReportTokenResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ReportTokenResponse : 
  IMessage<ReportTokenResponse>,
  IMessage,
  IEquatable<ReportTokenResponse>,
  IDeepCloneable<ReportTokenResponse>
{
  private static readonly MessageParser<ReportTokenResponse> _parser = new MessageParser<ReportTokenResponse>((Func<ReportTokenResponse>) (() => new ReportTokenResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TokenFieldNumber = 1;
  private string token_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<ReportTokenResponse> Parser => ReportTokenResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[230];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ReportTokenResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ReportTokenResponse()
  {
  }

  [DebuggerNonUserCode]
  public ReportTokenResponse(ReportTokenResponse other)
    : this()
  {
    this.token_ = other.token_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ReportTokenResponse Clone() => new ReportTokenResponse(this);

  [DebuggerNonUserCode]
  public string Token
  {
    get => this.token_;
    set => this.token_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ReportTokenResponse);

  [DebuggerNonUserCode]
  public bool Equals(ReportTokenResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.Token != other.Token) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.Token.Length != 0)
      hashCode ^= this.Token.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.Token.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.Token);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.Token.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Token);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ReportTokenResponse other)
  {
    if (other == null)
      return;
    if (other.Token.Length != 0)
      this.Token = other.Token;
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
        this.Token = input.ReadString();
    }
  }
}
