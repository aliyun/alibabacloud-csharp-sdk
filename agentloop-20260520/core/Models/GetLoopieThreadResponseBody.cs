// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GetLoopieThreadResponseBody : TeaModel {
        /// <summary>
        /// <para>The thread attributes. For a global assistant thread, the entry_type is global_assistant. The agentspace and business_region fields represent the business workspace and region, respectively.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;agentspace&quot;:&quot;demo-space&quot;,&quot;entry_type&quot;:&quot;global_assistant&quot;,&quot;business_region&quot;:&quot;cn-beijing&quot;}</para>
        /// </summary>
        [NameInMap("attributes")]
        [Validation(Required=false)]
        public Dictionary<string, string> Attributes { get; set; }

        /// <summary>
        /// <para>The time when the thread was created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T08:00:00Z</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7B6B5D4C-3F28-4AE2-9BCF-98B4A7A3C211</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The thread status, such as active or archived. The status of a thread with completed conversations may be archived. If the status is not set, this field may be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>active</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The thread ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>thread-abc123</para>
        /// </summary>
        [NameInMap("threadId")]
        [Validation(Required=false)]
        public string ThreadId { get; set; }

        /// <summary>
        /// <para>The thread title.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Query dataset</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The time when the thread was last updated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01T08:05:00Z</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

        /// <summary>
        /// <para>The project and workspace information associated with the thread.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;project&quot;:&quot;demo-project&quot;,&quot;workspace&quot;:&quot;demo-workspace&quot;}</para>
        /// </summary>
        [NameInMap("variables")]
        [Validation(Required=false)]
        public GetLoopieThreadResponseBodyVariables Variables { get; set; }
        public class GetLoopieThreadResponseBodyVariables : TeaModel {
            /// <summary>
            /// <para>The project name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-project</para>
            /// </summary>
            [NameInMap("project")]
            [Validation(Required=false)]
            public string Project { get; set; }

            /// <summary>
            /// <para>The workspace name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-workspace</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The thread version number. The server generates this value when a thread is created or updated. The value may be a 19-digit integer. Read this value as a 64-bit signed integer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796112300000000000</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public long? Version { get; set; }

    }

}
