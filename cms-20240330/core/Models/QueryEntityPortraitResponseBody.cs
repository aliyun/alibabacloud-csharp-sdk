// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class QueryEntityPortraitResponseBody : TeaModel {
        /// <summary>
        /// <para>The evidence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;id&quot;:&quot;mem_01&quot;,&quot;text&quot;:&quot;The node pool uses pay-as-you-go elastic nodes.&quot;,&quot;factType&quot;:&quot;world&quot;,&quot;timestamp&quot;:&quot;2026-12-01T06:00:00Z&quot;,&quot;tags&quot;:[&quot;infrastructure&quot;],&quot;entities&quot;:[&quot;nodepool&quot;]}]</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<QueryEntityPortraitResponseBodyItems> Items { get; set; }
        public class QueryEntityPortraitResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The related entities.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;nodepool&quot;]</para>
            /// </summary>
            [NameInMap("entities")]
            [Validation(Required=false)]
            public List<string> Entities { get; set; }

            /// <summary>
            /// <para>The fact type. This value is null if the evidence has no type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>world</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("factType")]
            [Validation(Required=false)]
            public string FactType { get; set; }

            /// <summary>
            /// <para>The evidence ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mem_01</para>
            /// </summary>
            [NameInMap("id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The tags.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;infrastructure&quot;]</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public List<string> Tags { get; set; }

            /// <summary>
            /// <para>The evidence text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The node pool uses pay-as-you-go elastic nodes</para>
            /// </summary>
            [NameInMap("text")]
            [Validation(Required=false)]
            public string Text { get; set; }

            /// <summary>
            /// <para>The fact time in ISO 8601 UTC format (YYYY-MM-DDTHH:mm:ssZ). This value is null if the evidence has no time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T06:00:00Z</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("timestamp")]
            [Validation(Required=false)]
            public string Timestamp { get; set; }

        }

        /// <summary>
        /// <para>The raw evidence chunks. This field is empty if needRawEvidence is set to false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("rawChunks")]
        [Validation(Required=false)]
        public Dictionary<string, object> RawChunks { get; set; }

        /// <summary>
        /// <para>The source facts corresponding to the evidence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;mem_01&quot;:{&quot;text&quot;:&quot;The node pool uses pay-as-you-go elastic nodes.&quot;}}</para>
        /// </summary>
        [NameInMap("sourceFacts")]
        [Validation(Required=false)]
        public Dictionary<string, object> SourceFacts { get; set; }

        /// <summary>
        /// <para>The workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod-cn-beijing</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
