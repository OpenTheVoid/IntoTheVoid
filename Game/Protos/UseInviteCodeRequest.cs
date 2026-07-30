// Decompiled with JetBrains decompiler
// Type: Protos.UseInviteCodeRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class UseInviteCodeRequest : 
  IMessage<UseInviteCodeRequest>,
  IMessage,
  IEquatable<UseInviteCodeRequest>,
  IDeepCloneable<UseInviteCodeRequest>
{
  private static readonly MessageParser<UseInviteCodeRequest> _parser = new MessageParser<UseInviteCodeRequest>((Func<UseInviteCodeRequest>) (() => new UseInviteCodeRequest()));
  private UnknownFieldSet _unknownFields;
  public const int InviteCodeFieldNumber = 1;
  private string inviteCode_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<UseInviteCodeRequest> Parser => UseInviteCodeRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ConveneReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => UseInviteCodeRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public UseInviteCodeRequest()
  {
  }

  [DebuggerNonUserCode]
  public UseInviteCodeRequest(UseInviteCodeRequest other)
    : this()
  {
    this.inviteCode_ = other.inviteCode_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public UseInviteCodeRequest Clone() => new UseInviteCodeRequest(this);

  [DebuggerNonUserCode]
  public string InviteCode
  {
    get => this.inviteCode_;
    set => this.inviteCode_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as UseInviteCodeRequest);

  [DebuggerNonUserCode]
  public bool Equals(UseInviteCodeRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.InviteCode != other.InviteCode) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.InviteCode.Length != 0)
      hashCode ^= this.InviteCode.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.InviteCode.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.InviteCode);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.InviteCode.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.InviteCode);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(UseInviteCodeRequest other)
  {
    if (other == null)
      return;
    if (other.InviteCode.Length != 0)
      this.InviteCode = other.InviteCode;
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
        this.InviteCode = input.ReadString();
    }
  }
}
