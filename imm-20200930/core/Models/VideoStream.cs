// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class VideoStream : TeaModel {
        /// <summary>
        /// <para>AverageFrameRate</para>
        /// 
        /// <b>Example:</b>
        /// <para>25/1</para>
        /// </summary>
        [NameInMap("AverageFrameRate")]
        [Validation(Required=false)]
        public string AverageFrameRate { get; set; }

        /// <summary>
        /// <para>BitDepth</para>
        /// 
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("BitDepth")]
        [Validation(Required=false)]
        public long? BitDepth { get; set; }

        /// <summary>
        /// <para>Bitrate</para>
        /// 
        /// <b>Example:</b>
        /// <para>5407765</para>
        /// </summary>
        [NameInMap("Bitrate")]
        [Validation(Required=false)]
        public long? Bitrate { get; set; }

        /// <summary>
        /// <para>CodecLongName</para>
        /// 
        /// <b>Example:</b>
        /// <para>H.264 / AVC / MPEG-4 AVC / MPEG-4 part 10</para>
        /// </summary>
        [NameInMap("CodecLongName")]
        [Validation(Required=false)]
        public string CodecLongName { get; set; }

        /// <summary>
        /// <para>CodecName</para>
        /// 
        /// <b>Example:</b>
        /// <para>h264</para>
        /// </summary>
        [NameInMap("CodecName")]
        [Validation(Required=false)]
        public string CodecName { get; set; }

        /// <summary>
        /// <para>CodecTag</para>
        /// 
        /// <b>Example:</b>
        /// <para>0x31637661</para>
        /// </summary>
        [NameInMap("CodecTag")]
        [Validation(Required=false)]
        public string CodecTag { get; set; }

        /// <summary>
        /// <para>CodecTagString</para>
        /// 
        /// <b>Example:</b>
        /// <para>avc1</para>
        /// </summary>
        [NameInMap("CodecTagString")]
        [Validation(Required=false)]
        public string CodecTagString { get; set; }

        /// <summary>
        /// <para>CodecTimeBase</para>
        /// 
        /// <b>Example:</b>
        /// <para>1373627/83160000</para>
        /// </summary>
        [NameInMap("CodecTimeBase")]
        [Validation(Required=false)]
        public string CodecTimeBase { get; set; }

        /// <summary>
        /// <para>ColorPrimaries</para>
        /// 
        /// <b>Example:</b>
        /// <para>bt709</para>
        /// </summary>
        [NameInMap("ColorPrimaries")]
        [Validation(Required=false)]
        public string ColorPrimaries { get; set; }

        /// <summary>
        /// <para>ColorRange</para>
        /// 
        /// <b>Example:</b>
        /// <para>tv</para>
        /// </summary>
        [NameInMap("ColorRange")]
        [Validation(Required=false)]
        public string ColorRange { get; set; }

        /// <summary>
        /// <para>ColorSpace</para>
        /// 
        /// <b>Example:</b>
        /// <para>bt709</para>
        /// </summary>
        [NameInMap("ColorSpace")]
        [Validation(Required=false)]
        public string ColorSpace { get; set; }

        /// <summary>
        /// <para>ColorTransfer</para>
        /// 
        /// <b>Example:</b>
        /// <para>bt709</para>
        /// </summary>
        [NameInMap("ColorTransfer")]
        [Validation(Required=false)]
        public string ColorTransfer { get; set; }

        /// <summary>
        /// <para>DisplayAspectRatio</para>
        /// 
        /// <b>Example:</b>
        /// <para>16:9</para>
        /// </summary>
        [NameInMap("DisplayAspectRatio")]
        [Validation(Required=false)]
        public string DisplayAspectRatio { get; set; }

        /// <summary>
        /// <para>Duration</para>
        /// 
        /// <b>Example:</b>
        /// <para>22.88</para>
        /// </summary>
        [NameInMap("Duration")]
        [Validation(Required=false)]
        public double? Duration { get; set; }

        /// <summary>
        /// <para>FrameCount</para>
        /// 
        /// <b>Example:</b>
        /// <para>572</para>
        /// </summary>
        [NameInMap("FrameCount")]
        [Validation(Required=false)]
        public long? FrameCount { get; set; }

        /// <summary>
        /// <para>FrameRate</para>
        /// 
        /// <b>Example:</b>
        /// <para>25/1</para>
        /// </summary>
        [NameInMap("FrameRate")]
        [Validation(Required=false)]
        public string FrameRate { get; set; }

        /// <summary>
        /// <para>HasBFrames</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("HasBFrames")]
        [Validation(Required=false)]
        public long? HasBFrames { get; set; }

        /// <summary>
        /// <para>Height</para>
        /// 
        /// <b>Example:</b>
        /// <para>720</para>
        /// </summary>
        [NameInMap("Height")]
        [Validation(Required=false)]
        public long? Height { get; set; }

        /// <summary>
        /// <para>Index</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Index")]
        [Validation(Required=false)]
        public long? Index { get; set; }

        /// <summary>
        /// <para>Language</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Language")]
        [Validation(Required=false)]
        public string Language { get; set; }

        /// <summary>
        /// <para>Level</para>
        /// 
        /// <b>Example:</b>
        /// <para>40</para>
        /// </summary>
        [NameInMap("Level")]
        [Validation(Required=false)]
        public long? Level { get; set; }

        /// <summary>
        /// <para>PixelFormat</para>
        /// 
        /// <b>Example:</b>
        /// <para>yuv420p</para>
        /// </summary>
        [NameInMap("PixelFormat")]
        [Validation(Required=false)]
        public string PixelFormat { get; set; }

        /// <summary>
        /// <para>Profile</para>
        /// 
        /// <b>Example:</b>
        /// <para>High</para>
        /// </summary>
        [NameInMap("Profile")]
        [Validation(Required=false)]
        public string Profile { get; set; }

        /// <summary>
        /// <para>Rotate</para>
        /// 
        /// <b>Example:</b>
        /// <para>90</para>
        /// </summary>
        [NameInMap("Rotate")]
        [Validation(Required=false)]
        public string Rotate { get; set; }

        /// <summary>
        /// <para>SampleAspectRatio</para>
        /// 
        /// <b>Example:</b>
        /// <para>1:1</para>
        /// </summary>
        [NameInMap("SampleAspectRatio")]
        [Validation(Required=false)]
        public string SampleAspectRatio { get; set; }

        /// <summary>
        /// <para>StartTime</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.000000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public double? StartTime { get; set; }

        /// <summary>
        /// <para>TimeBase</para>
        /// 
        /// <b>Example:</b>
        /// <para>1/12800</para>
        /// </summary>
        [NameInMap("TimeBase")]
        [Validation(Required=false)]
        public string TimeBase { get; set; }

        /// <summary>
        /// <para>Width</para>
        /// 
        /// <b>Example:</b>
        /// <para>1280</para>
        /// </summary>
        [NameInMap("Width")]
        [Validation(Required=false)]
        public long? Width { get; set; }

    }

}
