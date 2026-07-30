// Decompiled with JetBrains decompiler
// Type: Protos.ActivationTagPushResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class ActivationTagPushResponse : 
  IMessage<ActivationTagPushResponse>,
  IMessage,
  IEquatable<ActivationTagPushResponse>,
  IDeepCloneable<ActivationTagPushResponse>
{
  private static readonly MessageParser<ActivationTagPushResponse> _parser = new MessageParser<ActivationTagPushResponse>((Func<ActivationTagPushResponse>) (() => new ActivationTagPushResponse()));
  private UnknownFieldSet _unknownFields;
  public const int TagKeyFieldNumber = 1;
  private string tagKey_ = "";
  public const int AmountFieldNumber = 2;
  private int amount_;

  [DebuggerNonUserCode]
  public static MessageParser<ActivationTagPushResponse> Parser
  {
    get => ActivationTagPushResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[165];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => ActivationTagPushResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public ActivationTagPushResponse()
  {
  }

  [DebuggerNonUserCode]
  public ActivationTagPushResponse(ActivationTagPushResponse other)
    : this()
  {
    this.tagKey_ = other.tagKey_;
    this.amount_ = other.amount_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public ActivationTagPushResponse Clone() => new ActivationTagPushResponse(this);

  [DebuggerNonUserCode]
  public string TagKey
  {
    get => this.tagKey_;
    set => this.tagKey_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Amount
  {
    get => this.amount_;
    set => this.amount_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as ActivationTagPushResponse);

  [DebuggerNonUserCode]
  public bool Equals(ActivationTagPushResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.TagKey != other.TagKey) && this.Amount == other.Amount && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.TagKey.Length != 0)
      hashCode ^= this.TagKey.GetHashCode();
    if (this.Amount != 0)
      hashCode ^= this.Amount.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.TagKey.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.TagKey);
    }
    if (this.Amount != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Amount);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.TagKey.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.TagKey);
    if (this.Amount != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Amount);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(ActivationTagPushResponse other)
  {
    if (other == null)
      return;
    if (other.TagKey.Length != 0)
      this.TagKey = other.TagKey;
    if (other.Amount != 0)
      this.Amount = other.Amount;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 10:
          this.TagKey = input.ReadString();
          continue;
        case 16 /*0x10*/:
          this.Amount = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
