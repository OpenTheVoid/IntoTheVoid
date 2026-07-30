// Decompiled with JetBrains decompiler
// Type: Protos.AchievementRewardResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class AchievementRewardResponse : 
  IMessage<AchievementRewardResponse>,
  IMessage,
  IEquatable<AchievementRewardResponse>,
  IDeepCloneable<AchievementRewardResponse>
{
  private static readonly MessageParser<AchievementRewardResponse> _parser = new MessageParser<AchievementRewardResponse>((Func<AchievementRewardResponse>) (() => new AchievementRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int AchievementIDsFieldNumber = 1;
  private static readonly FieldCodec<int> _repeated_achievementIDs_codec = FieldCodec.ForInt32(10U);
  private readonly RepeatedField<int> achievementIDs_ = new RepeatedField<int>();
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<AchievementRewardResponse> Parser
  {
    get => AchievementRewardResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => AchievementReflection.Descriptor.MessageTypes[5];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => AchievementRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public AchievementRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public AchievementRewardResponse(AchievementRewardResponse other)
    : this()
  {
    this.achievementIDs_ = other.achievementIDs_.Clone();
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public AchievementRewardResponse Clone() => new AchievementRewardResponse(this);

  [DebuggerNonUserCode]
  public RepeatedField<int> AchievementIDs => this.achievementIDs_;

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as AchievementRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(AchievementRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.achievementIDs_.Equals(other.achievementIDs_) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1 ^ this.achievementIDs_.GetHashCode();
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
    this.achievementIDs_.WriteTo(output, AchievementRewardResponse._repeated_achievementIDs_codec);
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
    int size = 0 + this.achievementIDs_.CalculateSize(AchievementRewardResponse._repeated_achievementIDs_codec);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(AchievementRewardResponse other)
  {
    if (other == null)
      return;
    this.achievementIDs_.Add((IEnumerable<int>) other.achievementIDs_);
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
        case 8:
        case 10:
          this.achievementIDs_.AddEntriesFrom(input, AchievementRewardResponse._repeated_achievementIDs_codec);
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
