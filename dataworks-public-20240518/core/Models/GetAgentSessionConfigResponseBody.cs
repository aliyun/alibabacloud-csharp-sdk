// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetAgentSessionConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The JSON-RPC response.</para>
        /// </summary>
        [NameInMap("JsonRpcResponse")]
        [Validation(Required=false)]
        public GetAgentSessionConfigResponseBodyJsonRpcResponse JsonRpcResponse { get; set; }
        public class GetAgentSessionConfigResponseBodyJsonRpcResponse : TeaModel {
            /// <summary>
            /// <para>The request ID of the caller.</para>
            /// 
            /// <b>Example:</b>
            /// <para>session-config-001</para>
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
            /// <para>The current configuration of the session.</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public GetAgentSessionConfigResponseBodyJsonRpcResponseResult Result { get; set; }
            public class GetAgentSessionConfigResponseBodyJsonRpcResponseResult : TeaModel {
                /// <summary>
                /// <para>The execution modes and reasoning effort levels that the current runtime reports and the API supports. The options vary by model. The response omits any option without a complete set of values and omits this field if no options remain. Use the latest response to refresh the options. To list available models, call <c>ListAgentModels</c>.</para>
                /// </summary>
                [NameInMap("ConfigOptions")]
                [Validation(Required=false)]
                public List<GetAgentSessionConfigResponseBodyJsonRpcResponseResultConfigOptions> ConfigOptions { get; set; }
                public class GetAgentSessionConfigResponseBodyJsonRpcResponseResultConfigOptions : TeaModel {
                    /// <summary>
                    /// <para>mode indicates the execution mode, and thought_level indicates the reasoning effort. Used only for display grouping.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mode</para>
                    /// </summary>
                    [NameInMap("Category")]
                    [Validation(Required=false)]
                    public string Category { get; set; }

                    /// <summary>
                    /// <para>Consistent with the corresponding active field in the same response.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>plan</para>
                    /// </summary>
                    [NameInMap("CurrentValue")]
                    [Validation(Required=false)]
                    public string CurrentValue { get; set; }

                    /// <summary>
                    /// <para>mode corresponds to Mode, and reasoningEffort corresponds to ReasoningEffort. Unrecognized IDs are ignored.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mode</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>Returned in runtime order. The server still validates the values during actual configuration.</para>
                    /// </summary>
                    [NameInMap("Options")]
                    [Validation(Required=false)]
                    public List<GetAgentSessionConfigResponseBodyJsonRpcResponseResultConfigOptionsOptions> Options { get; set; }
                    public class GetAgentSessionConfigResponseBodyJsonRpcResponseResultConfigOptionsOptions : TeaModel {
                        /// <summary>
                        /// <para>Used only for display. The candidate value is used when the runtime does not provide a name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Plan</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>Pass this value to the corresponding Mode or ReasoningEffort field when configuring.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>plan</para>
                        /// </summary>
                        [NameInMap("Value")]
                        [Validation(Required=false)]
                        public string Value { get; set; }

                    }

                    /// <summary>
                    /// <para>select indicates a single selection from candidate values.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>select</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>Omitted when the runtime does not provide this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>plan</para>
                /// </summary>
                [NameInMap("Mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>Corresponds to the ModelId returned by ListAgentModels. When specifying a model in InitialConfigOptions, set the Model field to this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qwen3.8-max</para>
                /// </summary>
                [NameInMap("ModelId")]
                [Validation(Required=false)]
                public string ModelId { get; set; }

                /// <summary>
                /// <para>Omitted when the runtime does not provide this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>medium</para>
                /// </summary>
                [NameInMap("ReasoningEffort")]
                [Validation(Required=false)]
                public string ReasoningEffort { get; set; }

            }

            /// <summary>
            /// <para>The UNIX timestamp in milliseconds.</para>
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
