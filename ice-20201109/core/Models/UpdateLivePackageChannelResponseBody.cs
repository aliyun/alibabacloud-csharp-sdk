// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class UpdateLivePackageChannelResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed information about the live packaging channel.</para>
        /// </summary>
        [NameInMap("LivePackageChannel")]
        [Validation(Required=false)]
        public UpdateLivePackageChannelResponseBodyLivePackageChannel LivePackageChannel { get; set; }
        public class UpdateLivePackageChannelResponseBodyLivePackageChannel : TeaModel {
            /// <summary>
            /// <para>The name of the channel.</para>
            /// 
            /// <b>Example:</b>
            /// <para>channel-1</para>
            /// </summary>
            [NameInMap("ChannelName")]
            [Validation(Required=false)]
            public string ChannelName { get; set; }

            /// <summary>
            /// <para>The time when the channel was created. The time follows the ISO 8601 standard in UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-07-16T02:24:42Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the channel. The description can be up to 1,000 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is a test channel</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The name of the channel group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>channel-group-1</para>
            /// </summary>
            [NameInMap("GroupName")]
            [Validation(Required=false)]
            public string GroupName { get; set; }

            /// <summary>
            /// <para>The array of ingest endpoints.</para>
            /// </summary>
            [NameInMap("IngestEndpoints")]
            [Validation(Required=false)]
            public List<UpdateLivePackageChannelResponseBodyLivePackageChannelIngestEndpoints> IngestEndpoints { get; set; }
            public class UpdateLivePackageChannelResponseBodyLivePackageChannelIngestEndpoints : TeaModel {
                /// <summary>
                /// <para>The ID of the ingest endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ingest1</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The password.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2F9e******b569c8</para>
                /// </summary>
                [NameInMap("Password")]
                [Validation(Required=false)]
                public string Password { get; set; }

                /// <summary>
                /// <para>The URL of the ingest endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://xxx-1.packagepush-abcxxx.ap-southeast-1.aliyuncsiceintl.com/v1/group01/1/ch01/manifest">http://xxx-1.packagepush-abcxxx.ap-southeast-1.aliyuncsiceintl.com/v1/group01/1/ch01/manifest</a></para>
                /// </summary>
                [NameInMap("Url")]
                [Validation(Required=false)]
                public string Url { get; set; }

                /// <summary>
                /// <para>The username.</para>
                /// 
                /// <b>Example:</b>
                /// <para>us12******das</para>
                /// </summary>
                [NameInMap("Username")]
                [Validation(Required=false)]
                public string Username { get; set; }

            }

            /// <summary>
            /// <para>The time when the channel was last modified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-07-16T02:24:42Z</para>
            /// </summary>
            [NameInMap("LastModified")]
            [Validation(Required=false)]
            public string LastModified { get; set; }

            /// <summary>
            /// <para>The input stream protocol. Valid values: HLS, HLS_CMAF, and SRT_RTMP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HLS</para>
            /// </summary>
            [NameInMap("Protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The number of segments in the input stream.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("SegmentCount")]
            [Validation(Required=false)]
            public int? SegmentCount { get; set; }

            /// <summary>
            /// <para>The duration of each segment in the input stream.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("SegmentDuration")]
            [Validation(Required=false)]
            public int? SegmentDuration { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>771A1414-27BF-53E6-AB73-EFCB*****ACF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
