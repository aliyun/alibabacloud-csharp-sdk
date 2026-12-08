// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssAgent20260622.Models
{
    public class ConfirmRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether the tool execution is approved.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("confirmed")]
        [Validation(Required=false)]
        public bool? Confirmed { get; set; }

        /// <summary>
        /// <para>The current execution phase.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PARAM_INPUT</para>
        /// </summary>
        [NameInMap("phase")]
        [Validation(Required=false)]
        public string Phase { get; set; }

        /// <summary>
        /// <para>The reason for the tool call decision.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>The ID of the Q&amp;A session.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UUID</para>
        /// </summary>
        [NameInMap("sessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>The tool invocations.</para>
        /// </summary>
        [NameInMap("toolCalls")]
        [Validation(Required=false)]
        public List<ConfirmRequestToolCalls> ToolCalls { get; set; }
        public class ConfirmRequestToolCalls : TeaModel {
            /// <summary>
            /// <para>The tool ID returned by the Chat operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>call_662cc029b3444d8d923a7ea6</para>
            /// </summary>
            [NameInMap("id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The parameters for the tool invocation, returned by the Chat operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;region&quot;: &quot;cn-beijing&quot;,
            ///      &quot;command&quot;: &quot;api put-bucket-acl --bucket xxx --acl private&quot;
            /// }</para>
            /// </summary>
            [NameInMap("input")]
            [Validation(Required=false)]
            public Dictionary<string, object> Input { get; set; }

            /// <summary>
            /// <para>The type of the tool invocation, returned by the Chat operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>create_bucket</para>
            /// </summary>
            [NameInMap("inputType")]
            [Validation(Required=false)]
            public string InputType { get; set; }

            /// <summary>
            /// <para>The command executed during the tool invocation, returned by the Chat operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;command&quot;: &quot;api put-bucket-acl --bucket xxx --acl private&quot;,
            ///     &quot;region&quot;: &quot;cn-hangzhou&quot;
            /// }</para>
            /// </summary>
            [NameInMap("modifiedInput")]
            [Validation(Required=false)]
            public Dictionary<string, object> ModifiedInput { get; set; }

            /// <summary>
            /// <para>The consumer name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ossutil_safe</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>Specifies whether the user needs to provide the confirmed field. This value is returned by the Chat operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("requiresConfirmation")]
            [Validation(Required=false)]
            public bool? RequiresConfirmation { get; set; }

            /// <summary>
            /// <para>Specifies whether the user needs to provide modified parameters. This value is returned by the Chat operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("requiresParamInput")]
            [Validation(Required=false)]
            public bool? RequiresParamInput { get; set; }

        }

        /// <summary>
        /// <para>The dedicated environment name of the agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>poc</para>
        /// </summary>
        [NameInMap("env")]
        [Validation(Required=false)]
        public string Env { get; set; }

    }

}
