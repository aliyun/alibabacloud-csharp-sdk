// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class LiveManifestConfig : TeaModel {
        /// <summary>
        /// <para>The ad markers supported in the playlist. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NONE: removes ad markers.</description></item>
        /// <item><description>DATE_RANGE: uses the EXT-X-DATERANGE marker in the HLS specification. Available when the endpoint protocol is HLS or HLS_CMAF.</description></item>
        /// <item><description>XML: uses XML ad markers in the DASH specification. Available when the endpoint protocol is DASH.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NONE</para>
        /// </summary>
        [NameInMap("AdMarkers")]
        [Validation(Required=false)]
        public string AdMarkers { get; set; }

        /// <summary>
        /// <para>The interval at which the EXT-X-PROGRAM-DATE-TIME time tag is inserted, in seconds. By default, no tag is inserted. Valid values: 1 to 3600. Applicable to the HLS and HLS_CMAF protocols.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("DateTimeInterval")]
        [Validation(Required=false)]
        public int? DateTimeInterval { get; set; }

        /// <summary>
        /// <para>The maximum time-shift duration during live streaming, in seconds. Valid values: 1 to 3600. Default value: 60. Applicable to DASH.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("ManifestDuration")]
        [Validation(Required=false)]
        public int? ManifestDuration { get; set; }

        /// <summary>
        /// <para>The maximum input bitrate threshold, in bit/s. The video track must have a bitrate less than or equal to this threshold to be played from this endpoint. Valid values: integers greater than 0. Default value: empty, which indicates that no maximum bitrate is set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8000000</para>
        /// </summary>
        [NameInMap("MaxVideoBitrate")]
        [Validation(Required=false)]
        public int? MaxVideoBitrate { get; set; }

        /// <summary>
        /// <para>The minimum buffer time, in seconds. Valid values: 1 to 30. Default value: the duration of two segments. Applicable only to DASH. Note: A small minimum buffer time may cause stuttering during playback. Set this value to no less than the duration of two segments.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("MinBufferTime")]
        [Validation(Required=false)]
        public int? MinBufferTime { get; set; }

        /// <summary>
        /// <para>The minimum update interval, in seconds. Valid values: 1 to 3600. Default value: the duration of two segments. Applicable to DASH. Note: Set this parameter to a value less than the minimum buffer time. A large value may cause stuttering during DASH playback.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("MinUpdatePeriod")]
        [Validation(Required=false)]
        public int? MinUpdatePeriod { get; set; }

        /// <summary>
        /// <para>The minimum input bitrate threshold, in bit/s. The video track must have a bitrate greater than or equal to this threshold to be played from this endpoint. Valid values: integers greater than 0. Default value: empty, which indicates that no minimum bitrate is set.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000000</para>
        /// </summary>
        [NameInMap("MinVideoBitrate")]
        [Validation(Required=false)]
        public int? MinVideoBitrate { get; set; }

        /// <summary>
        /// <para>The part segment cache duration, in milliseconds. The minimum value is twice the PartDurationMs, and the maximum value is three times the SegmentDuration. Applicable only to LL_HLS_CMAF.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1100</para>
        /// </summary>
        [NameInMap("PartHoldBackMs")]
        [Validation(Required=false)]
        public int? PartHoldBackMs { get; set; }

        /// <summary>
        /// <para>The recommended playback start delay, in seconds. Valid values: 1 to 60. Default value: the duration of three segments.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("PresentationDelay")]
        [Validation(Required=false)]
        public int? PresentationDelay { get; set; }

        /// <summary>
        /// <para>The number of segments. Applicable to the HLS and HLS_CMAF protocols. By default, the configuration of the channel is used. Valid values: 2 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("SegmentCount")]
        [Validation(Required=false)]
        public int? SegmentCount { get; set; }

        /// <summary>
        /// <para>The segment template. Currently, only NUMBER_TIMELINE is supported. Default value: NUMBER_TIMELINE. Applicable to DASH.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NUMBER_TIMELINE</para>
        /// </summary>
        [NameInMap("SegmentTemplateFormat")]
        [Validation(Required=false)]
        public string SegmentTemplateFormat { get; set; }

        /// <summary>
        /// <para>The stream sorting rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ORIGINAL: keeps the sorting of the input sub-playlists.</description></item>
        /// <item><description>VIDEO_BITRATE_ASCENDING: sorts video streams in ascending order of bitrate.</description></item>
        /// <item><description>VIDEO_BITRATE_DESCENDING: sorts video streams in descending order of bitrate.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ORIGINAL</para>
        /// </summary>
        [NameInMap("StreamOrder")]
        [Validation(Required=false)]
        public string StreamOrder { get; set; }

    }

}
