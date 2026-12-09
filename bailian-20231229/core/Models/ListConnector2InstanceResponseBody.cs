// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Bailian20231229.Models
{
    public class ListConnector2InstanceResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;instanceList&quot;: [
        ///     {
        ///       &quot;instanceId&quot;: &quot;inst_7127ac2ea3b3xxxxxxxxadfdd9_13673xxx&quot;,
        ///       &quot;instanceName&quot;: &quot;test-instance-1772219375&quot;,
        ///       &quot;description&quot;: &quot;123&quot;,
        ///       &quot;toolkitName&quot;: &quot;yuque&quot;,
        ///       &quot;toolkitCode&quot;: &quot;YUQUE&quot;,
        ///       &quot;toolkitDescription&quot;: &quot;123&quot;
        ///     }
        ///   ],
        ///   &quot;hasNext&quot;: true,
        ///   &quot;maxResults&quot;: 20,
        ///   &quot;nextToken&quot;: &quot;4a05405025964b51bf6686230332dc30&quot;
        /// }</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListConnector2InstanceResponseBodyData Data { get; set; }
        public class ListConnector2InstanceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether a next page is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>True</para>
            /// </summary>
            [NameInMap("hasNext")]
            [Validation(Required=false)]
            public bool? HasNext { get; set; }

            /// <summary>
            /// <para>The list of instances.</para>
            /// </summary>
            [NameInMap("instanceList")]
            [Validation(Required=false)]
            public List<ListConnector2InstanceResponseBodyDataInstanceList> InstanceList { get; set; }
            public class ListConnector2InstanceResponseBodyDataInstanceList : TeaModel {
                /// <summary>
                /// <para>The description of the connector connection instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The instance ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>inst_7127ac2ea3b3xxxxxxxxadfdd9_13673xxx</para>
                /// </summary>
                [NameInMap("instanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The name of the connection instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test-instance-1772219375</para>
                /// </summary>
                [NameInMap("instanceName")]
                [Validation(Required=false)]
                public string InstanceName { get; set; }

                /// <summary>
                /// <para>app code</para>
                /// 
                /// <b>Example:</b>
                /// <para>YUQUE</para>
                /// </summary>
                [NameInMap("toolkitCode")]
                [Validation(Required=false)]
                public string ToolkitCode { get; set; }

                /// <summary>
                /// <para>The description of the application.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123</para>
                /// </summary>
                [NameInMap("toolkitDescription")]
                [Validation(Required=false)]
                public string ToolkitDescription { get; set; }

                /// <summary>
                /// <para>The name of the application.</para>
                /// 
                /// <b>Example:</b>
                /// <para>yuque</para>
                /// </summary>
                [NameInMap("toolkitName")]
                [Validation(Required=false)]
                public string ToolkitName { get; set; }

            }

            /// <summary>
            /// <para>The maximum number of entries to return.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("maxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>The token used for token-based pagination. Pass this token in a subsequent request to retrieve the next page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4a05405025964b51bf6686230332dc30</para>
            /// </summary>
            [NameInMap("nextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

        }

        /// <summary>
        /// <para>The message about the request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Requests throttling triggered.</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>38F6F720-17DE-58B2-8AA0-B318A3ED8A85</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The status code returned by the API operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
