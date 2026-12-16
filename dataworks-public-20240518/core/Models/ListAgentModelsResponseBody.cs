// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListAgentModelsResponseBody : TeaModel {
        /// <summary>
        /// <para>The recommended value for regular chat models available to the current caller and region. This is not the saved default model for the workspace, nor the current model for the session. This field is not returned when no regular models are available.</para>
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
        /// <para>The authorized and enabled chat and Fast candidates on the current page.</para>
        /// </summary>
        [NameInMap("Models")]
        [Validation(Required=false)]
        public List<ListAgentModelsResponseBodyModels> Models { get; set; }
        public class ListAgentModelsResponseBodyModels : TeaModel {
            /// <summary>
            /// <para>The model display name.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Qwen3.8 Max</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Returns the isDefaultFastModel Boolean value of the model in the current governance directory as is, without additionally inferring independent Fast models. This flag does not indicate that the model is exclusively for Fast use, nor does it indicate that it cannot be used for regular sessions.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("IsDefaultFastModel")]
            [Validation(Required=false)]
            public bool? IsDefaultFastModel { get; set; }

            /// <summary>
            /// <para>The model identifier. You can directly specify a known valid model to create a session without calling this list first. The actual availability is subject to validation by the session API.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3.8-max</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public string ModelId { get; set; }

            /// <summary>
            /// <para>Returned based on the current model, invocation protocol, and capability declaration. Unknown does not mean unsupported.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Reasoning")]
            [Validation(Required=false)]
            public ListAgentModelsResponseBodyModelsReasoning Reasoning { get; set; }
            public class ListAgentModelsResponseBodyModelsReasoning : TeaModel {
                /// <summary>
                /// <para>Specifies whether thinking can be disabled. Returned only when this capability is confirmed. A value of true allows using none to disable thinking, and a value of false indicates that thinking cannot be disabled. Absence of this field indicates that it is undeclared and cannot be inferred as false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("CanDisable")]
                [Validation(Required=false)]
                public bool? CanDisable { get; set; }

                /// <summary>
                /// <para>Returned only when an authoritative default tier is declared, and the value must be one of the values in Efforts. Absence of this field does not mean that thinking is disabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>medium</para>
                /// </summary>
                [NameInMap("DefaultEffort")]
                [Validation(Required=false)]
                public string DefaultEffort { get; set; }

                /// <summary>
                /// <para>Returns only the tiers actually supported by the current model. For models that are known to support thinking but can only toggle it on or off, this field can be omitted or return an empty array. none and default are control values, not depth tiers.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;low&quot;,&quot;medium&quot;,&quot;xhigh&quot;]</para>
                /// </summary>
                [NameInMap("Efforts")]
                [Validation(Required=false)]
                public List<string> Efforts { get; set; }

                /// <summary>
                /// <para>A value of known indicates that the capability is confirmed. A value of unknown indicates that an authoritative declaration is currently missing. In this case, only Status is returned, and no inference is made about support or tiers.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>known</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>Specifies whether thinking is supported. Returned when the status is known. A value of false indicates that thinking is confirmed to be unsupported. This field is not returned when the status is unknown.</para>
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
        /// <para>This field is omitted on the last page.</para>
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
