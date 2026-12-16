// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class SetAgentSessionConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The JSON-RPC response.</para>
        /// </summary>
        [NameInMap("JsonRpcResponse")]
        [Validation(Required=false)]
        public SetAgentSessionConfigResponseBodyJsonRpcResponse JsonRpcResponse { get; set; }
        public class SetAgentSessionConfigResponseBodyJsonRpcResponse : TeaModel {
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
            /// <para>The current session configuration.</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public SetAgentSessionConfigResponseBodyJsonRpcResponseResult Result { get; set; }
            public class SetAgentSessionConfigResponseBodyJsonRpcResponseResult : TeaModel {
                /// <summary>
                /// <para>The modes and reasoning effort levels reported by the current runtime and supported by the operation. These options vary with the model. If no complete candidates are available, the corresponding items are omitted. If all items are missing, this field is omitted. Refresh the options based on the latest response each time. To query model candidates, call ListAgentModels.</para>
                /// </summary>
                [NameInMap("ConfigOptions")]
                [Validation(Required=false)]
                public List<SetAgentSessionConfigResponseBodyJsonRpcResponseResultConfigOptions> ConfigOptions { get; set; }
                public class SetAgentSessionConfigResponseBodyJsonRpcResponseResultConfigOptions : TeaModel {
                    /// <summary>
                    /// <para>The UI category. mode indicates the execution mode, and thought_level indicates the reasoning effort. This field is used only for display grouping.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mode</para>
                    /// </summary>
                    [NameInMap("Category")]
                    [Validation(Required=false)]
                    public string Category { get; set; }

                    /// <summary>
                    /// <para>The current selected value. This value is consistent with the corresponding effective field in the same response.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>plan</para>
                    /// </summary>
                    [NameInMap("CurrentValue")]
                    [Validation(Required=false)]
                    public string CurrentValue { get; set; }

                    /// <summary>
                    /// <para>The configuration ID. mode corresponds to Mode, and reasoningEffort corresponds to ReasoningEffort. Unrecognized IDs are ignored.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mode</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The candidate options for the current session. The options are returned in the runtime order and are still verified by the server during actual configuration.</para>
                    /// </summary>
                    [NameInMap("Options")]
                    [Validation(Required=false)]
                    public List<SetAgentSessionConfigResponseBodyJsonRpcResponseResultConfigOptionsOptions> Options { get; set; }
                    public class SetAgentSessionConfigResponseBodyJsonRpcResponseResultConfigOptionsOptions : TeaModel {
                        /// <summary>
                        /// <para>The display name. This field is used only for display purposes. If no name is provided at runtime, the candidate value is used.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Plan</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The candidate value. Pass this value to the corresponding Mode or ReasoningEffort field during configuration.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>plan</para>
                        /// </summary>
                        [NameInMap("Value")]
                        [Validation(Required=false)]
                        public string Value { get; set; }

                    }

                    /// <summary>
                    /// <para>The configuration type. A value of select indicates single selection from candidate values.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>select</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The current execution mode. This field is omitted if the value is not provided at runtime.</para>
                /// 
                /// <b>Example:</b>
                /// <para>plan</para>
                /// </summary>
                [NameInMap("Mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>The ID of the effective model. This value corresponds to the ModelId returned by ListAgentModels. When specifying a model in InitialConfigOptions, set the Model field to this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qwen3.8-max</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public string ModelId { get; set; }

                /// <summary>
                /// <para>The effective reasoning effort. This field is omitted if the value is not provided at runtime. After a model switch, the actual value returned in this response prevails.</para>
                /// 
                /// <b>Example:</b>
                /// <para>medium</para>
                /// </summary>
                [NameInMap("ReasoningEffort")]
                [Validation(Required=false)]
                public string ReasoningEffort { get; set; }

            }

            /// <summary>
            /// <para>The UNIX timestamp. Unit: milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1789549200000</para>
            /// </summary>
            [NameInMap("Timestamp")]
            [Validation(Required=false)]
            public long? Timestamp { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A0B6E0-E005-1465-B5DE-5CD17677426F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
