// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ListMediaBasicInfosRequest : TeaModel {
        /// <summary>
        /// <para>The authentication expiration time. Unit: seconds.</para>
        /// <list type="bullet">
        /// <item><description>Minimum value: 1.</description></item>
        /// <item><description>Maximum value: 86400.</description></item>
        /// <item><description>Default value: 3600.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("AuthTimeout")]
        [Validation(Required=false)]
        public long? AuthTimeout { get; set; }

        /// <summary>
        /// <para>The business type of the media asset. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>&quot;subtitles&quot;: Subtitles.</para>
        /// </description></item>
        /// <item><description><para>&quot;watermark&quot;: Watermark.</para>
        /// </description></item>
        /// <item><description><para>&quot;opening&quot;: Opening.</para>
        /// </description></item>
        /// <item><description><para>&quot;ending&quot;: Ending.</para>
        /// </description></item>
        /// <item><description><para>&quot;general&quot;: General.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>opening</para>
        /// </summary>
        [NameInMap("BusinessType")]
        [Validation(Required=false)]
        public string BusinessType { get; set; }

        /// <summary>
        /// <para>The end time of the creation time (utcCreated).</para>
        /// <list type="bullet">
        /// <item><description><para>The interval is closed, which means the time must be earlier than or equal to the end time.</para>
        /// </description></item>
        /// <item><description><para>Specify the time in the ISO 8601 standard in the YYYY-MM-DDThh:mm:ssZ format. The time must be in UTC. For example, 2017-01-11T12:00:00Z indicates 20:00:00 on January 11, 2017 (UTC+8).</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2020-12-20T13:00:00Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>Specifies whether to include the basic information of the file in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeFileBasicInfo")]
        [Validation(Required=false)]
        public bool? IncludeFileBasicInfo { get; set; }

        /// <summary>
        /// <para>The maximum number of records to return for the current request.</para>
        /// <para>Maximum value: 100. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The ID of the media asset. A single media asset ID supports prefix matching.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>019b82e24b37a1c2958dec38</b></b></para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        /// <summary>
        /// <para>The media type of the media asset. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>&quot;image&quot;: Image.</para>
        /// </description></item>
        /// <item><description><para>&quot;video&quot;: Video.</para>
        /// </description></item>
        /// <item><description><para>&quot;audio&quot;: Audio.</para>
        /// </description></item>
        /// <item><description><para>&quot;text&quot;: Text.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>video</para>
        /// </summary>
        [NameInMap("MediaType")]
        [Validation(Required=false)]
        public string MediaType { get; set; }

        /// <summary>
        /// <para>The token that indicates the position from which the current call starts to read. An empty value indicates that all data has been read.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pSa1SQ0wCe5pzVrQ6mWZEw==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The sort order based on utcCreated. Default value: desc. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>&quot;desc&quot;: Descending order.</para>
        /// </description></item>
        /// <item><description><para>&quot;asc&quot;: Ascending order.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>desc</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>The source. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>&quot;oss&quot;: OSS storage.</para>
        /// </description></item>
        /// <item><description><para>&quot;vod&quot;: VOD.</para>
        /// </description></item>
        /// <item><description><para>&quot;live&quot;: ApsaraVideo Live.</para>
        /// </description></item>
        /// <item><description><para>&quot;general&quot;: Other sources (default).</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>oss</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The start time of the creation time (utcCreated).</para>
        /// <list type="bullet">
        /// <item><description><para>The interval is open, which means the time must be later than the start time.</para>
        /// </description></item>
        /// <item><description><para>Specify the time in the ISO 8601 standard in the YYYY-MM-DDThh:mm:ssZ format. The time must be in UTC. For example, 2017-01-11T12:00:00Z indicates 20:00:00 on January 11, 2017 (UTC+8).</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2020-12-20T12:00:00Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The resource status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Init: Initial state. The source file is not ready.</para>
        /// </description></item>
        /// <item><description><para>Preparing: The source file is being prepared, such as being uploaded or edited and produced.</para>
        /// </description></item>
        /// <item><description><para>PrepareFail: The source file fails to be prepared, such as failing to obtain the source file information.</para>
        /// </description></item>
        /// <item><description><para>Normal: Normal. The source file is ready.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Normal</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
