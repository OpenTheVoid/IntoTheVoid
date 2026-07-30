// Decompiled with JetBrains decompiler
// Type: Protos.SocialMediaRewardResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class SocialMediaRewardResponse : 
  IMessage<SocialMediaRewardResponse>,
  IMessage,
  IEquatable<SocialMediaRewardResponse>,
  IDeepCloneable<SocialMediaRewardResponse>
{
  private static readonly MessageParser<SocialMediaRewardResponse> _parser = new MessageParser<SocialMediaRewardResponse>((Func<SocialMediaRewardResponse>) (() => new SocialMediaRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SharedSocialMediaFieldNumber = 1;
  private SocialMediaItem sharedSocialMedia_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<SocialMediaRewardResponse> Parser
  {
    get => SocialMediaRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => EventReflection.Descriptor.MessageTypes[21];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SocialMediaRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public SocialMediaRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public SocialMediaRewardResponse(SocialMediaRewardResponse other)
    : this()
  {
    this.sharedSocialMedia_ = other.sharedSocialMedia_ != null ? other.sharedSocialMedia_.Clone() : (SocialMediaItem) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SocialMediaRewardResponse Clone() => new SocialMediaRewardResponse(this);

  [DebuggerNonUserCode]
  public SocialMediaItem SharedSocialMedia
  {
    get => this.sharedSocialMedia_;
    set => this.sharedSocialMedia_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SocialMediaRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(SocialMediaRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.SharedSocialMedia, (object) other.SharedSocialMedia) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.sharedSocialMedia_ != null)
      hashCode ^= this.SharedSocialMedia.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.sharedSocialMedia_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.SharedSocialMedia);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.sharedSocialMedia_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.SharedSocialMedia);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SocialMediaRewardResponse other)
  {
    if (other == null)
      return;
    if (other.sharedSocialMedia_ != null)
    {
      if (this.sharedSocialMedia_ == null)
        this.SharedSocialMedia = new SocialMediaItem();
      this.SharedSocialMedia.MergeFrom(other.SharedSocialMedia);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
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
          if (this.sharedSocialMedia_ == null)
            this.SharedSocialMedia = new SocialMediaItem();
          input.ReadMessage((IMessage) this.SharedSocialMedia);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
