// Decompiled with JetBrains decompiler
// Type: Protos.SocialMediaItem
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SocialMediaItem : 
  IMessage<SocialMediaItem>,
  IMessage,
  IEquatable<SocialMediaItem>,
  IDeepCloneable<SocialMediaItem>
{
  private static readonly MessageParser<SocialMediaItem> _parser = new MessageParser<SocialMediaItem>((Func<SocialMediaItem>) (() => new SocialMediaItem()));
  private UnknownFieldSet _unknownFields;
  public const int SocialMediaIDFieldNumber = 1;
  private int socialMediaID_;
  public const int StateFieldNumber = 2;
  private RewardStateType state_;

  [DebuggerNonUserCode]
  public static MessageParser<SocialMediaItem> Parser => SocialMediaItem._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[15];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SocialMediaItem.Descriptor;
  }

  [DebuggerNonUserCode]
  public SocialMediaItem()
  {
  }

  [DebuggerNonUserCode]
  public SocialMediaItem(SocialMediaItem other)
    : this()
  {
    this.socialMediaID_ = other.socialMediaID_;
    this.state_ = other.state_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SocialMediaItem Clone() => new SocialMediaItem(this);

  [DebuggerNonUserCode]
  public int SocialMediaID
  {
    get => this.socialMediaID_;
    set => this.socialMediaID_ = value;
  }

  [DebuggerNonUserCode]
  public RewardStateType State
  {
    get => this.state_;
    set => this.state_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SocialMediaItem);

  [DebuggerNonUserCode]
  public bool Equals(SocialMediaItem other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SocialMediaID == other.SocialMediaID && this.State == other.State && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.SocialMediaID != 0)
      hashCode ^= this.SocialMediaID.GetHashCode();
    if (this.State != RewardStateType.QuestStateInvalid)
      hashCode ^= this.State.GetHashCode();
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
    if (this.State != RewardStateType.QuestStateInvalid)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteEnum((int) this.State);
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
    if (this.State != RewardStateType.QuestStateInvalid)
      size += 1 + CodedOutputStream.ComputeEnumSize((int) this.State);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SocialMediaItem other)
  {
    if (other == null)
      return;
    if (other.SocialMediaID != 0)
      this.SocialMediaID = other.SocialMediaID;
    if (other.State != RewardStateType.QuestStateInvalid)
      this.State = other.State;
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
        case 8:
          this.SocialMediaID = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.State = (RewardStateType) input.ReadEnum();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
