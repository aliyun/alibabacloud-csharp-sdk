// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GetPipelineDraftResponseBody : TeaModel {
        /// <summary>
        /// <para>The creation time of the draft in UTC RFC 3339 format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-10T02:00:00Z</para>
        /// </summary>
        [NameInMap("createTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The unique identifier of the draft. For published snapshots, use published:<pipelineName>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>published:my-pipeline</para>
        /// </summary>
        [NameInMap("draftId")]
        [Validation(Required=false)]
        public string DraftId { get; set; }

        /// <summary>
        /// <para>The draft type. DRAFT indicates an unpublished draft, and PUBLISHED indicates a published snapshot.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLISHED</para>
        /// </summary>
        [NameInMap("draftType")]
        [Validation(Required=false)]
        public string DraftType { get; set; }

        /// <summary>
        /// <para>The full JSON content of the draft, which is used to restore the editing state.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;version&quot;:1,&quot;taskId&quot;:&quot;task-uuid-1&quot;,&quot;scope&quot;:{&quot;regionId&quot;:&quot;cn-hangzhou&quot;,&quot;agentSpaceName&quot;:&quot;my-agent-space&quot;,&quot;sourceProject&quot;:&quot;demo-project&quot;,&quot;sourceLogstore&quot;:&quot;demo-logstore&quot;,&quot;modeKey&quot;:&quot;create&quot;},&quot;rowModel&quot;:&quot;trace&quot;,&quot;fieldRecords&quot;:{},&quot;createdAt&quot;:1796868000000,&quot;updatedAt&quot;:1796868300000}</para>
        /// </summary>
        [NameInMap("payload")]
        [Validation(Required=false)]
        public object Payload { get; set; }

        /// <summary>
        /// <para>The name of the associated pipeline. An empty string is returned for newly created drafts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-pipeline</para>
        /// </summary>
        [NameInMap("pipelineName")]
        [Validation(Required=false)]
        public string PipelineName { get; set; }

        /// <summary>
        /// <para>The request ID used to trace the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9ACFB10A-1B2C-4D4E-8F60-0123456789AB</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The lightweight JSON summary used to display the draft, which includes information such as the source, number of fields, and time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;rowModel&quot;:&quot;trace&quot;,&quot;sourceProject&quot;:&quot;demo-project&quot;,&quot;sourceLogstore&quot;:&quot;demo-logstore&quot;,&quot;modeKey&quot;:&quot;create&quot;,&quot;totalFields&quot;:0,&quot;pickerRecordCount&quot;:0,&quot;previewNames&quot;:&quot;&quot;,&quot;hasEntryState&quot;:false,&quot;createdAt&quot;:1796868000000,&quot;updatedAt&quot;:1796868300000}</para>
        /// </summary>
        [NameInMap("summary")]
        [Validation(Required=false)]
        public object Summary { get; set; }

        /// <summary>
        /// <para>The time when the draft was last saved in UTC RFC 3339 format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-10T02:05:00Z</para>
        /// </summary>
        [NameInMap("updateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

    }

}
