// Decompiled with JetBrains decompiler
// Type: Protos.SceneRoomStatusPush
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

public sealed class SceneRoomStatusPush : 
  IMessage<SceneRoomStatusPush>,
  IMessage,
  IEquatable<SceneRoomStatusPush>,
  IDeepCloneable<SceneRoomStatusPush>
{
  private static readonly MessageParser<SceneRoomStatusPush> _parser = new MessageParser<SceneRoomStatusPush>((Func<SceneRoomStatusPush>) (() => new SceneRoomStatusPush()));
  private UnknownFieldSet _unknownFields;
  public const int SceneRoomIDFieldNumber = 1;
  private string sceneRoomID_ = "";
  public const int PlayersFieldNumber = 2;
  private static readonly FieldCodec<SceneRoomPlayerStatus> _repeated_players_codec = FieldCodec.ForMessage<SceneRoomPlayerStatus>(18U, SceneRoomPlayerStatus.Parser);
  private readonly RepeatedField<SceneRoomPlayerStatus> players_ = new RepeatedField<SceneRoomPlayerStatus>();

  [DebuggerNonUserCode]
  public static MessageParser<SceneRoomStatusPush> Parser => SceneRoomStatusPush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[80 /*0x50*/];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => SceneRoomStatusPush.Descriptor;
  }

  [DebuggerNonUserCode]
  public SceneRoomStatusPush()
  {
  }

  [DebuggerNonUserCode]
  public SceneRoomStatusPush(SceneRoomStatusPush other)
    : this()
  {
    this.sceneRoomID_ = other.sceneRoomID_;
    this.players_ = other.players_.Clone();
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public SceneRoomStatusPush Clone() => new SceneRoomStatusPush(this);

  [DebuggerNonUserCode]
  public string SceneRoomID
  {
    get => this.sceneRoomID_;
    set => this.sceneRoomID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public RepeatedField<SceneRoomPlayerStatus> Players => this.players_;

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as SceneRoomStatusPush);

  [DebuggerNonUserCode]
  public bool Equals(SceneRoomStatusPush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.SceneRoomID != other.SceneRoomID) && this.players_.Equals(other.players_) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.SceneRoomID.Length != 0)
      num ^= this.SceneRoomID.GetHashCode();
    int hashCode = num ^ this.players_.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.SceneRoomID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.SceneRoomID);
    }
    this.players_.WriteTo(output, SceneRoomStatusPush._repeated_players_codec);
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.SceneRoomID.Length != 0)
      num += 1 + CodedOutputStream.ComputeStringSize(this.SceneRoomID);
    int size = num + this.players_.CalculateSize(SceneRoomStatusPush._repeated_players_codec);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(SceneRoomStatusPush other)
  {
    if (other == null)
      return;
    if (other.SceneRoomID.Length != 0)
      this.SceneRoomID = other.SceneRoomID;
    this.players_.Add((IEnumerable<SceneRoomPlayerStatus>) other.players_);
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
          this.SceneRoomID = input.ReadString();
          continue;
        case 18:
          this.players_.AddEntriesFrom(input, SceneRoomStatusPush._repeated_players_codec);
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
