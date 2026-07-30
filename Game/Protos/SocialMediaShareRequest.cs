// Decompiled with JetBrains decompiler
// Type: Protos.SocialMediaShareRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SocialMediaShareRequest : 
  IMessage<SocialMediaShareRequest>,
  IMessage,
  IEquatable<SocialMediaShareRequest>,
  IDeepCloneable<SocialMediaShareRequest>
{
  private static readonly MessageParser<SocialMediaShareRequest> _parser = new MessageParser<SocialMediaShareRequest>((Func<SocialMediaShareRequest>) (() => new SocialMediaShareRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SocialMediaIDFieldNumber = 1;
  private int socialMediaID_;

  [DebuggerNonUserCode]
  public static MessageParser<SocialMediaShareRequest> Parser => SocialMediaShareRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[18];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SocialMediaShareRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SocialMediaShareRequest()
  {
  }

  [DebuggerNonUserCode]
  public SocialMediaShareRequest(SocialMediaShareRequest other)
    : this()
  {
    this.socialMediaID_ = other.socialMediaID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SocialMediaShareRequest Clone() => new SocialMediaShareRequest(this);

  [DebuggerNonUserCode]
  public int SocialMediaID
  {
    get => this.socialMediaID_;
    set => this.socialMediaID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SocialMediaShareRequest);

  [DebuggerNonUserCode]
  public bool Equals(SocialMediaShareRequest other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SocialMediaID == other.SocialMediaID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SocialMediaID != 0)
      hashCode ^= this.SocialMediaID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SocialMediaID != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SocialMediaID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.SocialMediaID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SocialMediaID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SocialMediaShareRequest other)
  {
    if (other == null)
      return;
    if (other.SocialMediaID != 0)
      this.SocialMediaID = other.SocialMediaID;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 8U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.SocialMediaID = input.ReadInt32();
    }
  }
}
