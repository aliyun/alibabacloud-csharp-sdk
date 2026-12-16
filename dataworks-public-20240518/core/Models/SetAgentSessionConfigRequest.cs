// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class SetAgentSessionConfigRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the caller request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>session-config-set-001</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The JSON-RPC version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2.0</para>
        /// </summary>
        [NameInMap("Jsonrpc")]
        [Validation(Required=false)]
        public string Jsonrpc { get; set; }

        /// <summary>
        /// <para>The session configuration update request.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public SetAgentSessionConfigRequestParams Params { get; set; }
        public class SetAgentSessionConfigRequestParams : TeaModel {
            /// <summary>
            /// <para>Optional. The target execution mode. Valid values: plan, default, auto-edit, auto, and yolo. The actual valid values depend on the modes allowed for the current session.</para>
            /// 
            /// <b>Example:</b>
            /// <para>plan</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The ID of the target model. Specify a model ID supported by the current session.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3.8-max</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public string ModelId { get; set; }

            /// <summary>
            /// <para>Optional. The target reasoning effort. You can call ListAgentModels to query the reasoning effort levels supported by the target model. If you set this parameter to default, the default value of the model is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>medium</para>
            /// </summary>
            [NameInMap("ReasoningEffort")]
            [Validation(Required=false)]
            public string ReasoningEffort { get; set; }

            /// <summary>
            /// <para>The session ID returned by CreateAgentSession.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4a2b5e2f-1385-4b0b-84bc-79c8f20c9ba3</para>
            /// </summary>
            [NameInMap("SessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

        }

    }

}
