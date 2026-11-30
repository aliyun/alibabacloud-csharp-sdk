// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class MultiModalAgentResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The result of the image content detection.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public MultiModalAgentResponseBodyData Data { get; set; }
        public class MultiModalAgentResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The data ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>26769ada6e264e7ba9aa048241e12be9</para>
            /// </summary>
            [NameInMap("DataId")]
            [Validation(Required=false)]
            public string DataId { get; set; }

            /// <summary>
            /// <para>The label item structure.</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public List<MultiModalAgentResponseBodyDataResult> Result { get; set; }
            public class MultiModalAgentResponseBodyDataResult : TeaModel {
                /// <summary>
                /// <para>The label description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>No risk detected</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The risk label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>violent_explosion</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The result description when the session is terminated. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>SESSION_KILLED</b>: The session is terminated successfully.</description></item>
                /// <item><description><b>SESSION_EXPIRED</b>: The session has expired.</description></item>
                /// <item><description><b>SESSION_NO_PERMISSION</b>: Operations account used to terminate the session has insufficient permissions.</description></item>
                /// <item><description><b>SESSION_ACCOUNT_ERROR</b>: Operations account or password used to terminate the session is incorrect.</description></item>
                /// <item><description><b>SESSION_IGNORED_USER</b>: The session of operations account does not need to be terminated.</description></item>
                /// <item><description><b>SESSION_INTERNAL_USER_OR_COMMAND</b>: The session or command belongs to an Alibaba Cloud O&amp;M account.</description></item>
                /// <item><description><b>SESSION_KILL_TASK_TIMEOUT</b>: The session termination timed out.</description></item>
                /// <item><description><b>SESSION_OTHER_ERROR</b>: Other errors occurred.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>TRACER_SLB_ALL_DEST_WEIGHT_0</para>
                /// </summary>
                [NameInMap("Reason")]
                [Validation(Required=false)]
                public string Reason { get; set; }

            }

            /// <summary>
            /// <para>The risk level, which is returned based on the configured high and low risk scores. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>high: high risk</para>
            /// </description></item>
            /// <item><description><para>medium: medium risk</para>
            /// </description></item>
            /// <item><description><para>low: low risk</para>
            /// </description></item>
            /// <item><description><para>none: no risk detected</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>high</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

            /// <summary>
            /// <para>The token usage.</para>
            /// </summary>
            [NameInMap("Usage")]
            [Validation(Required=false)]
            public MultiModalAgentResponseBodyDataUsage Usage { get; set; }
            public class MultiModalAgentResponseBodyDataUsage : TeaModel {
                /// <summary>
                /// <para>The agent details.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;Agent1&quot;:{&quot;promptLength&quot;:789,&quot;contentLength&quot;:1376},&quot;Agent2&quot;:{&quot;promptLength&quot;:587,&quot;contentLength&quot;:1376}}</para>
                /// </summary>
                [NameInMap("AgentDetail")]
                [Validation(Required=false)]
                public Dictionary<string, object> AgentDetail { get; set; }

                /// <summary>
                /// <para>The content length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("ContentLength")]
                [Validation(Required=false)]
                public long? ContentLength { get; set; }

                /// <summary>
                /// <para>The consumed credits.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.23</para>
                /// </summary>
                [NameInMap("Credits")]
                [Validation(Required=false)]
                public double? Credits { get; set; }

                /// <summary>
                /// <para>The prompt length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("PromptLength")]
                [Validation(Required=false)]
                public long? PromptLength { get; set; }

            }

        }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request. It is a unique identifier generated by Alibaba Cloud for the request and can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAA-BBBB-CCCCC-DDDD-EEEEEEEE****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
