// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListAgentModelsResponseBody : TeaModel {
        /// <summary>
        /// <para>The recommended regular chat model available to the current caller in the current region. This recommendation is independent of the workspace&quot;s saved default model and the session&quot;s current model. The field is omitted if no regular chat model is available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen3.8-max</para>
        /// </summary>
        [NameInMap("DefaultModelId")]
        [Validation(Required=false)]
        public string DefaultModelId { get; set; }

        /// <summary>
        /// <para>The actual maximum page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The chat and Fast candidate models on this page that are enabled and authorized for use.</para>
        /// </summary>
        [NameInMap("Models")]
        [Validation(Required=false)]
        public List<ListAgentModelsResponseBodyModels> Models { get; set; }
        public class ListAgentModelsResponseBodyModels : TeaModel {
            /// <summary>
            /// <para>The display name of the model.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Qwen3.8 Max</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The model&quot;s <c>isDefaultFastModel</c> Boolean value, taken directly from the current governance directory. The API does not infer a separate Fast model. This flag alone does not determine whether the model can be used in regular sessions.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("IsDefaultFastModel")]
            [Validation(Required=false)]
            public bool? IsDefaultFastModel { get; set; }

            /// <summary>
            /// <para>The model identifier. You can specify a known valid model when creating a session without calling this operation first. The session API validates whether the model is available for use.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3.8-max</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public string ModelId { get; set; }

            /// <summary>
            /// <para>Reasoning capabilities for the current model, invocation protocol, and declared capabilities. When support is unknown, whether the model supports reasoning is unconfirmed.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Reasoning")]
            [Validation(Required=false)]
            public ListAgentModelsResponseBodyModelsReasoning Reasoning { get; set; }
            public class ListAgentModelsResponseBodyModelsReasoning : TeaModel {
                /// <summary>
                /// <para>This field is returned only when the capability is confirmed. A value of <c>true</c> means you can use <c>none</c> to disable reasoning. A value of <c>false</c> means reasoning cannot be disabled. If the field is omitted, the capability is undeclared.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("CanDisable")]
                [Validation(Required=false)]
                public bool? CanDisable { get; set; }

                /// <summary>
                /// <para>The default reasoning effort level. This field is returned only when an authoritative declaration specifies a default level, and its value is one of the entries in <c>Efforts</c>. If the field is omitted, you cannot infer whether reasoning is disabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>medium</para>
                /// </summary>
                [NameInMap("DefaultEffort")]
                [Validation(Required=false)]
                public string DefaultEffort { get; set; }

                /// <summary>
                /// <para>The reasoning effort levels supported by the current model. For models that support reasoning only as an on or off setting, the field may be omitted or returned as an empty array. The control values <c>none</c> and <c>default</c> are excluded from the effort levels.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;low&quot;,&quot;medium&quot;,&quot;xhigh&quot;]</para>
                /// </summary>
                [NameInMap("Efforts")]
                [Validation(Required=false)]
                public List<string> Efforts { get; set; }

                /// <summary>
                /// <para>The capability confirmation status. A value of <c>known</c> means the capability is confirmed. A value of <c>unknown</c> means no authoritative declaration is available. In that case, the response returns only <c>Status</c> for the reasoning capability, leaving support and effort levels undetermined.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>known</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>Indicates whether the model supports reasoning. This field is returned when <c>Status</c> is <c>known</c>. A value of <c>false</c> means the model is confirmed to lack reasoning support. The field is omitted when <c>Status</c> is <c>unknown</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Supported")]
                [Validation(Required=false)]
                public bool? Supported { get; set; }

            }

        }

        /// <summary>
        /// <para>The token for the next page. This field is omitted on the last page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cXdlbjMuOC1tYXg</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A0B455-286E-5169-8EEF-D81513AB28ED</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
