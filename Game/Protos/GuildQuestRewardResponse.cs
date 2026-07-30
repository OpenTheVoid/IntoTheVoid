// Decompiled with JetBrains decompiler
// Type: Protos.GuildQuestRewardResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class GuildQuestRewardResponse : 
  IMessage<GuildQuestRewardResponse>,
  IMessage,
  IEquatable<GuildQuestRewardResponse>,
  IDeepCloneable<GuildQuestRewardResponse>
{
  private static readonly MessageParser<GuildQuestRewardResponse> _parser = new MessageParser<GuildQuestRewardResponse>((Func<GuildQuestRewardResponse>) (() => new GuildQuestRewardResponse()));
  private UnknownFieldSet _unknownFields;
  public const int SelfPointFieldNumber = 1;
  private int selfPoint_;
  public const int GuildPointFieldNumber = 2;
  private int guildPoint_;
  public const int QuestDataFieldNumber = 3;
  private GuildQuestData questData_;
  public const int UpdateInfoFieldNumber = 4;
  private UpdateInfo updateInfo_;

  [DebuggerNonUserCode]
  public static MessageParser<GuildQuestRewardResponse> Parser => GuildQuestRewardResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GuildReflection.Descriptor.MessageTypes[45];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => GuildQuestRewardResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public GuildQuestRewardResponse()
  {
  }

  [DebuggerNonUserCode]
  public GuildQuestRewardResponse(GuildQuestRewardResponse other)
    : this()
  {
    this.selfPoint_ = other.selfPoint_;
    this.guildPoint_ = other.guildPoint_;
    this.questData_ = other.questData_ != null ? other.questData_.Clone() : (GuildQuestData) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public GuildQuestRewardResponse Clone() => new GuildQuestRewardResponse(this);

  [DebuggerNonUserCode]
  public int SelfPoint
  {
    get => this.selfPoint_;
    set => this.selfPoint_ = value;
  }

  [DebuggerNonUserCode]
  public int GuildPoint
  {
    get => this.guildPoint_;
    set => this.guildPoint_ = value;
  }

  [DebuggerNonUserCode]
  public GuildQuestData QuestData
  {
    get => this.questData_;
    set => this.questData_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as GuildQuestRewardResponse);

  [DebuggerNonUserCode]
  public bool Equals(GuildQuestRewardResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.SelfPoint == other.SelfPoint && this.GuildPoint == other.GuildPoint && object.Equals((object) this.QuestData, (object) other.QuestData) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.SelfPoint != 0)
    {
      int num2 = hashCode1;
      num1 = this.SelfPoint;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.GuildPoint != 0)
    {
      int num3 = hashCode1;
      num1 = this.GuildPoint;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.questData_ != null)
      hashCode1 ^= this.QuestData.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode1 ^= this.UpdateInfo.GetHashCode();
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SelfPoint != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.SelfPoint);
    }
    if (this.GuildPoint != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.GuildPoint);
    }
    if (this.questData_ != null)
    {
      output.WriteRawTag((byte) 26);
      output.WriteMessage((IMessage) this.QuestData);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 34);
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
    if (this.SelfPoint != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SelfPoint);
    if (this.GuildPoint != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.GuildPoint);
    if (this.questData_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.QuestData);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(GuildQuestRewardResponse other)
  {
    if (other == null)
      return;
    if (other.SelfPoint != 0)
      this.SelfPoint = other.SelfPoint;
    if (other.GuildPoint != 0)
      this.GuildPoint = other.GuildPoint;
    if (other.questData_ != null)
    {
      if (this.questData_ == null)
        this.QuestData = new GuildQuestData();
      this.QuestData.MergeFrom(other.QuestData);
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
        case 8:
          this.SelfPoint = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.GuildPoint = input.ReadInt32();
          continue;
        case 26:
          if (this.questData_ == null)
            this.QuestData = new GuildQuestData();
          input.ReadMessage((IMessage) this.QuestData);
          continue;
        case 34:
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
