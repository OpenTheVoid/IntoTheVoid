// Decompiled with JetBrains decompiler
// Type: Protos.SceneCreateGameRoomPush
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

public sealed class SceneCreateGameRoomPush : 
  IMessage<SceneCreateGameRoomPush>,
  IMessage,
  IEquatable<SceneCreateGameRoomPush>,
  IDeepCloneable<SceneCreateGameRoomPush>
{
  private static readonly MessageParser<SceneCreateGameRoomPush> _parser = new MessageParser<SceneCreateGameRoomPush>((Func<SceneCreateGameRoomPush>) (() => new SceneCreateGameRoomPush()));
  private UnknownFieldSet _unknownFields;
  public const int SceneRoomIdFieldNumber = 1;
  private string sceneRoomId_ = "";
  public const int ErrFieldNumber = 2;
  private string err_ = "";
  public const int LevelIdFieldNumber = 3;
  private int levelId_;
  public const int PlayerDatasFieldNumber = 4;
  private static readonly FieldCodec<SceneCreateGameRoomPush.Types.PlayerData> _repeated_playerDatas_codec = FieldCodec.ForMessage<SceneCreateGameRoomPush.Types.PlayerData>(34U, SceneCreateGameRoomPush.Types.PlayerData.Parser);
  private readonly RepeatedField<SceneCreateGameRoomPush.Types.PlayerData> playerDatas_ = new RepeatedField<SceneCreateGameRoomPush.Types.PlayerData>();
  public const int AlertLevelBuffIdsFieldNumber = 5;
  private static readonly FieldCodec<int> _repeated_alertLevelBuffIds_codec = FieldCodec.ForInt32(42U);
  private readonly RepeatedField<int> alertLevelBuffIds_ = new RepeatedField<int>();

  [DebuggerNonUserCode]
  public static MessageParser<SceneCreateGameRoomPush> Parser => SceneCreateGameRoomPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[107];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneCreateGameRoomPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneCreateGameRoomPush()
  {
  }

  [DebuggerNonUserCode]
  public SceneCreateGameRoomPush(SceneCreateGameRoomPush other)
    : this()
  {
    this.sceneRoomId_ = other.sceneRoomId_;
    this.err_ = other.err_;
    this.levelId_ = other.levelId_;
    this.playerDatas_ = other.playerDatas_.Clone();
    this.alertLevelBuffIds_ = other.alertLevelBuffIds_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneCreateGameRoomPush Clone() => new SceneCreateGameRoomPush(this);

  [DebuggerNonUserCode]
  public string SceneRoomId
  {
    get => this.sceneRoomId_;
    set => this.sceneRoomId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Err
  {
    get => this.err_;
    set => this.err_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int LevelId
  {
    get => this.levelId_;
    set => this.levelId_ = value;
  }

  [DebuggerNonUserCode]
  public RepeatedField<SceneCreateGameRoomPush.Types.PlayerData> PlayerDatas => this.playerDatas_;

  [DebuggerNonUserCode]
  public RepeatedField<int> AlertLevelBuffIds => this.alertLevelBuffIds_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SceneCreateGameRoomPush);

  [DebuggerNonUserCode]
  public bool Equals(SceneCreateGameRoomPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.SceneRoomId != other.SceneRoomId) && !(this.Err != other.Err) && this.LevelId == other.LevelId && this.playerDatas_.Equals(other.playerDatas_) && this.alertLevelBuffIds_.Equals(other.alertLevelBuffIds_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.SceneRoomId.Length != 0)
      num ^= this.SceneRoomId.GetHashCode();
    if (this.Err.Length != 0)
      num ^= this.Err.GetHashCode();
    if (this.LevelId != 0)
      num ^= this.LevelId.GetHashCode();
    int hashCode = num ^ this.playerDatas_.GetHashCode() ^ this.alertLevelBuffIds_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SceneRoomId.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.SceneRoomId);
    }
    if (this.Err.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.Err);
    }
    if (this.LevelId != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.LevelId);
    }
    this.playerDatas_.WriteTo(output, SceneCreateGameRoomPush._repeated_playerDatas_codec);
    this.alertLevelBuffIds_.WriteTo(output, SceneCreateGameRoomPush._repeated_alertLevelBuffIds_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SceneRoomId.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.SceneRoomId);
    if (this.Err.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.Err);
    if (this.LevelId != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.LevelId);
    int size = num + this.playerDatas_.CalculateSize(SceneCreateGameRoomPush._repeated_playerDatas_codec) + this.alertLevelBuffIds_.CalculateSize(SceneCreateGameRoomPush._repeated_alertLevelBuffIds_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneCreateGameRoomPush other)
  {
    if (other == null)
      return;
    if (other.SceneRoomId.Length != 0)
      this.SceneRoomId = other.SceneRoomId;
    if (other.Err.Length != 0)
      this.Err = other.Err;
    if (other.LevelId != 0)
      this.LevelId = other.LevelId;
    this.playerDatas_.Add((IEnumerable<SceneCreateGameRoomPush.Types.PlayerData>) other.playerDatas_);
    this.alertLevelBuffIds_.Add((IEnumerable<int>) other.alertLevelBuffIds_);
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
          this.SceneRoomId = input.ReadString();
          continue;
        case 18:
          this.Err = input.ReadString();
          continue;
        case 24:
          this.LevelId = input.ReadInt32();
          continue;
        case 34:
          this.playerDatas_.AddEntriesFrom(input, SceneCreateGameRoomPush._repeated_playerDatas_codec);
          continue;
        case 40:
        case 42:
          this.alertLevelBuffIds_.AddEntriesFrom(input, SceneCreateGameRoomPush._repeated_alertLevelBuffIds_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }

  [DebuggerNonUserCode]
  public static class Types
  {
    public sealed class PlayerData : 
      IMessage<SceneCreateGameRoomPush.Types.PlayerData>,
      IMessage,
      IEquatable<SceneCreateGameRoomPush.Types.PlayerData>,
      IDeepCloneable<SceneCreateGameRoomPush.Types.PlayerData>
    {
      private static readonly MessageParser<SceneCreateGameRoomPush.Types.PlayerData> _parser = new MessageParser<SceneCreateGameRoomPush.Types.PlayerData>((Func<SceneCreateGameRoomPush.Types.PlayerData>) (() => new SceneCreateGameRoomPush.Types.PlayerData()));
      private UnknownFieldSet _unknownFields;
      public const int UIDFieldNumber = 1;
      private string uID_ = "";
      public const int FrameSeqIdFieldNumber = 2;
      private int frameSeqId_;

      [DebuggerNonUserCode]
      public static MessageParser<SceneCreateGameRoomPush.Types.PlayerData> Parser
      {
        get => SceneCreateGameRoomPush.Types.PlayerData._parser;
      }

      [DebuggerNonUserCode]
      public static MessageDescriptor Descriptor
      {
        get => SceneCreateGameRoomPush.Descriptor.NestedTypes[0];
      }

      [DebuggerNonUserCode]
      MessageDescriptor IMessage.Descriptor
      {
        get => SceneCreateGameRoomPush.Types.PlayerData.Descriptor;
      }

      [DebuggerNonUserCode]
      public PlayerData()
      {
      }

      [DebuggerNonUserCode]
      public PlayerData(SceneCreateGameRoomPush.Types.PlayerData other)
        : this()
      {
        this.uID_ = other.uID_;
        this.frameSeqId_ = other.frameSeqId_;
        this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
      }

      [DebuggerNonUserCode]
      public SceneCreateGameRoomPush.Types.PlayerData Clone()
      {
        return new SceneCreateGameRoomPush.Types.PlayerData(this);
      }

      [DebuggerNonUserCode]
      public string UID
      {
        get => this.uID_;
        set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
      }

      [DebuggerNonUserCode]
      public int FrameSeqId
      {
        get => this.frameSeqId_;
        set => this.frameSeqId_ = value;
      }

      [DebuggerNonUserCode]
      public override bool Equals(object other)
      {
        return this.Equals(other as SceneCreateGameRoomPush.Types.PlayerData);
      }

      [DebuggerNonUserCode]
      public bool Equals(SceneCreateGameRoomPush.Types.PlayerData other)
      {
        if (other == null)
          return false;
        if (other == this)
          return true;
        return !(this.UID != other.UID) && this.FrameSeqId == other.FrameSeqId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
      }

      [DebuggerNonUserCode]
      public override int GetHashCode()
      {
        int hashCode = 1;
        if (this.UID.Length != 0)
          hashCode ^= this.UID.GetHashCode();
        if (this.FrameSeqId != 0)
          hashCode ^= this.FrameSeqId.GetHashCode();
        if (this._unknownFields != null)
          hashCode ^= this._unknownFields.GetHashCode();
        return hashCode;
      }

      [DebuggerNonUserCode]
      public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

      [DebuggerNonUserCode]
      public void WriteTo(CodedOutputStream output)
      {
        if (this.UID.Length != 0)
        {
          output.WriteRawTag((byte) 10);
          output.WriteString(this.UID);
        }
        if (this.FrameSeqId != 0)
        {
          output.WriteRawTag((byte) 16 /*0x10*/);
          output.WriteInt32(this.FrameSeqId);
        }
        if (this._unknownFields == null)
          return;
        this._unknownFields.WriteTo(output);
      }

      [DebuggerNonUserCode]
      public int CalculateSize()
      {
        int size = 0;
        if (this.UID.Length != 0)
          size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
        if (this.FrameSeqId != 0)
          size += 1 + CodedOutputStream.ComputeInt32Size(this.FrameSeqId);
        if (this._unknownFields != null)
          size += this._unknownFields.CalculateSize();
        return size;
      }

      [DebuggerNonUserCode]
      public void MergeFrom(SceneCreateGameRoomPush.Types.PlayerData other)
      {
        if (other == null)
          return;
        if (other.UID.Length != 0)
          this.UID = other.UID;
        if (other.FrameSeqId != 0)
          this.FrameSeqId = other.FrameSeqId;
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
              this.UID = input.ReadString();
              continue;
            case 16 /*0x10*/:
              this.FrameSeqId = input.ReadInt32();
              continue;
            default:
              this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
              continue;
          }
        }
      }
    }
  }
}
