// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Selectdb20230522.Models
{
    public class DescribeAIResourceResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public DescribeAIResourceResponseBodyData Data { get; set; }
        public class DescribeAIResourceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether the built-in AI resource is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableAIResource")]
            [Validation(Required=false)]
            public bool? EnableAIResource { get; set; }

            /// <summary>
            /// <para>The list of resources.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<DescribeAIResourceResponseBodyDataItems> Items { get; set; }
            public class DescribeAIResourceResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>Indicates whether the resource is the built-in default resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsDefault")]
                [Validation(Required=false)]
                public bool? IsDefault { get; set; }

                /// <summary>
                /// <para>The list of model names.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;deepseek-v4.1-flash&quot;]</para>
                /// </summary>
                [NameInMap("Models")]
                [Validation(Required=false)]
                public List<string> Models { get; set; }

                /// <summary>
                /// <para>The name of the AI resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default_ai_resource</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The properties of the AI resource, which include multiple key-value pairs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{
                ///   &quot;ai.endpoint&quot;: &quot;<a href="http://sdb-***test.selectdbaiapp.pre.apsaradb.com:8000/v1/chat">http://sdb-***test.selectdbaiapp.pre.apsaradb.com:8000/v1/chat</a>&quot;,
                ///   &quot;ai.apiKey&quot;: &quot;******&quot;,
                ///   &quot;ai.maxRetries&quot;: &quot;3&quot;,
                ///   &quot;type&quot;: &quot;ai&quot;,
                ///   &quot;version&quot;: &quot;1&quot;,
                ///   &quot;ai.retryDelaySecond&quot;: &quot;0&quot;,
                ///   &quot;ai.temperature&quot;: &quot;-1&quot;,
                ///   &quot;ai.maxToken&quot;: &quot;-1&quot;,
                ///   &quot;ai.anthropicVersion&quot;: &quot;2023-06-01&quot;,
                ///   &quot;ai.providerType&quot;: &quot;OPENAI&quot;,
                ///   &quot;ai.modelName&quot;: &quot;deepseek-v4.1-flash&quot;,
                ///   &quot;id&quot;: &quot;1795751636523&quot;,
                ///   &quot;ai.dimensions&quot;: &quot;-1&quot;
                /// }</para>
                /// </summary>
                [NameInMap("Properties")]
                [Validation(Required=false)]
                public Dictionary<string, object> Properties { get; set; }

            }

            /// <summary>
            /// <para>The total number of records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>06758CAB-1204-5852-A471-29C87D5C1D0F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
