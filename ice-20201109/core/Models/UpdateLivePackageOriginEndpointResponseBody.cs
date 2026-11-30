// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class UpdateLivePackageOriginEndpointResponseBody : TeaModel {
        /// <summary>
        /// <para>The origin endpoint type.</para>
        /// </summary>
        [NameInMap("LivePackageOriginEndpoint")]
        [Validation(Required=false)]
        public UpdateLivePackageOriginEndpointResponseBodyLivePackageOriginEndpoint LivePackageOriginEndpoint { get; set; }
        public class UpdateLivePackageOriginEndpointResponseBodyLivePackageOriginEndpoint : TeaModel {
            /// <summary>
            /// <para>The authorization code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Abc123Def456</para>
            /// </summary>
            [NameInMap("AuthorizationCode")]
            [Validation(Required=false)]
            public string AuthorizationCode { get; set; }

            /// <summary>
            /// <para>The channel name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>channel-1</para>
            /// </summary>
            [NameInMap("ChannelName")]
            [Validation(Required=false)]
            public string ChannelName { get; set; }

            /// <summary>
            /// <para>The creation time. The time is displayed in ISO 8601 format in UTC (ending with Z).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-04-01T12:00:00Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is an origin endpoint</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The endpoint name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>endpoint-1</para>
            /// </summary>
            [NameInMap("EndpointName")]
            [Validation(Required=false)]
            public string EndpointName { get; set; }

            /// <summary>
            /// <para>The endpoint URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://xxx.packagepull-abcxxx.ap-southeast-1.aliyuncsiceintl.com/v1/group01/1/ch01/manifest">https://xxx.packagepull-abcxxx.ap-southeast-1.aliyuncsiceintl.com/v1/group01/1/ch01/manifest</a></para>
            /// </summary>
            [NameInMap("EndpointUrl")]
            [Validation(Required=false)]
            public string EndpointUrl { get; set; }

            /// <summary>
            /// <para>The channel group name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>channel-group-1</para>
            /// </summary>
            [NameInMap("GroupName")]
            [Validation(Required=false)]
            public string GroupName { get; set; }

            /// <summary>
            /// <para>The IP blacklist. CIDR blocks are supported. Separate multiple IP addresses or CIDR blocks with commas (,).</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.21.222.1/32,192.168.100.0/24</para>
            /// </summary>
            [NameInMap("IpBlacklist")]
            [Validation(Required=false)]
            public string IpBlacklist { get; set; }

            /// <summary>
            /// <para>The IP whitelist. CIDR blocks are supported. Separate multiple IP addresses or CIDR blocks with commas (,).</para>
            /// 
            /// <b>Example:</b>
            /// <para>192.168.1.0/24,10.0.0.1/24</para>
            /// </summary>
            [NameInMap("IpWhitelist")]
            [Validation(Required=false)]
            public string IpWhitelist { get; set; }

            /// <summary>
            /// <para>The last modified time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-04-01T12:00:00Z</para>
            /// </summary>
            [NameInMap("LastModified")]
            [Validation(Required=false)]
            public string LastModified { get; set; }

            /// <summary>
            /// <para>The live packaging configuration.</para>
            /// </summary>
            [NameInMap("LivePackagingConfig")]
            [Validation(Required=false)]
            public LivePackagingConfig LivePackagingConfig { get; set; }

            /// <summary>
            /// <para>The name of the playlist. Default value: manifest.</para>
            /// 
            /// <b>Example:</b>
            /// <para>manifest</para>
            /// </summary>
            [NameInMap("ManifestName")]
            [Validation(Required=false)]
            public string ManifestName { get; set; }

            /// <summary>
            /// <para>The protocol. Only HTTP Live Streaming (HLS) is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>HLS</para>
            /// </summary>
            [NameInMap("Protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The number of time-shift days. Maximum value: 30.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("TimeshiftVision")]
            [Validation(Required=false)]
            public int? TimeshiftVision { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5D87B753-0250-5D9D-B248-D40C3271F864</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
