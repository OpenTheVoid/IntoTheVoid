// Decompiled with JetBrains decompiler
// Type: Protos.SocialMediaRewardRequest
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SocialMediaRewardRequest : 
  IMessage<SocialMediaRewardRequest>,
  IMessage,
  IEquatable<SocialMediaRewardRequest>,
  IDeepCloneable<SocialMediaRewardRequest>
{
  private static readonly MessageParser<SocialMediaRewardRequest> _parser = new MessageParser<SocialMediaRewardRequest>((Func<SocialMediaRewardRequest>) (() => new SocialMediaRewardRequest()));
  private UnknownFieldSet _unknownFields;
  public const int SocialMediaIDFieldNumber = 1;
  private int socialMediaID_;

  [DebuggerNonUserCode]
  public static MessageParser<SocialMediaRewardRequest> Parser => SocialMediaRewardRequest._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[20];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SocialMediaRewardRequest.Descriptor;
  }

  [DebuggerNonUserCode]
  public SocialMediaRewardRequest()
  {
  }

  [DebuggerNonUserCode]
  public SocialMediaRewardRequest(SocialMediaRewardRequest other)
    : this()
  {
    this.socialMediaID_ = other.socialMediaID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SocialMediaRewardRequest Clone() => new SocialMediaRewardRequest(this);

  [DebuggerNonUserCode]
  public int SocialMediaID
  {
    get => this.socialMediaID_;
    set => this.socialMediaID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SocialMediaRewardRequest);

  [DebuggerNonUserCode]
  public bool Equals(SocialMediaRewardRequest other)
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
  public void MergeFrom(SocialMediaRewardRequest other)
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
