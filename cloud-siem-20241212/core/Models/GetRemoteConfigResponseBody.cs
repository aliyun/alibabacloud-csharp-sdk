// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class GetRemoteConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The resource type, query conditions, and query results.</para>
        /// </summary>
        [NameInMap("RemoteConfig")]
        [Validation(Required=false)]
        public GetRemoteConfigResponseBodyRemoteConfig RemoteConfig { get; set; }
        public class GetRemoteConfigResponseBodyRemoteConfig : TeaModel {
            /// <summary>
            /// <para>The resource query conditions specified in the request, in the format of a JSON object string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;regionId&quot;:&quot;cn-hangzhou&quot;}</para>
            /// </summary>
            [NameInMap("RemoteConfigParameter")]
            [Validation(Required=false)]
            public string RemoteConfigParameter { get; set; }

            /// <summary>
            /// <para>The JSON string of the query result. The content depends on the resource type. For example, when you query oss_buckets, an array of bucket names is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example-bucket-a&quot;,&quot;example-bucket-b&quot;]</para>
            /// </summary>
            [NameInMap("RemoteConfigResult")]
            [Validation(Required=false)]
            public string RemoteConfigResult { get; set; }

            /// <summary>
            /// <para>The type of resource queried in this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss_buckets</para>
            /// </summary>
            [NameInMap("RemoteConfigType")]
            [Validation(Required=false)]
            public string RemoteConfigType { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4A15D31E-B38B-5F7F-8DC0-1C74408875AA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
