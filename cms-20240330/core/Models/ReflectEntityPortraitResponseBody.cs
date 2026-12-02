// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ReflectEntityPortraitResponseBody : TeaModel {
        /// <summary>
        /// <para>The inference answer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The node pool uses pay-as-you-go elastic nodes</para>
        /// </summary>
        [NameInMap("answer")]
        [Validation(Required=false)]
        public string Answer { get; set; }

        /// <summary>
        /// <para>The evidence cited in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;memoryIds&quot;:[&quot;mem_01&quot;],&quot;mentalModelIds&quot;:[&quot;infrastructure&quot;],&quot;directiveNames&quot;:[]}</para>
        /// </summary>
        [NameInMap("citations")]
        [Validation(Required=false)]
        public ReflectEntityPortraitResponseBodyCitations Citations { get; set; }
        public class ReflectEntityPortraitResponseBodyCitations : TeaModel {
            /// <summary>
            /// <para>The instructions cited in the response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;prefer-spot&quot;]</para>
            /// </summary>
            [NameInMap("directiveNames")]
            [Validation(Required=false)]
            public List<string> DirectiveNames { get; set; }

            /// <summary>
            /// <para>The IDs of the cited facts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;mem_01&quot;]</para>
            /// </summary>
            [NameInMap("memoryIds")]
            [Validation(Required=false)]
            public List<string> MemoryIds { get; set; }

            /// <summary>
            /// <para>The IDs of the cited portraits.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;infrastructure&quot;]</para>
            /// </summary>
            [NameInMap("mentalModelIds")]
            [Validation(Required=false)]
            public List<string> MentalModelIds { get; set; }

        }

        /// <summary>
        /// <para>The structured output parsed according to the JSON Schema. This value is null if no structured output is available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;summary&quot;:&quot;节点池使用按量付费弹性节点。&quot;}</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("structuredOutput")]
        [Validation(Required=false)]
        public Dictionary<string, object> StructuredOutput { get; set; }

        /// <summary>
        /// <para>Indicates whether the response lacks supporting evidence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ungroundedWarning")]
        [Validation(Required=false)]
        public bool? UngroundedWarning { get; set; }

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
