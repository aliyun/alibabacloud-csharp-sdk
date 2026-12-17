// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class PutPipelineDraftRequest : TeaModel {
        /// <summary>
        /// <para>The draft type. DRAFT indicates an unpublished draft, and PUBLISHED indicates a published snapshot. If omitted, the default value is DRAFT.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLISHED</para>
        /// </summary>
        [NameInMap("draftType")]
        [Validation(Required=false)]
        public string DraftType { get; set; }

        /// <summary>
        /// <para>The full JSON content of the draft used to restore the editing state. Maximum size: 2 MiB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;version&quot;:1,&quot;taskId&quot;:&quot;task-uuid-1&quot;,&quot;scope&quot;:{&quot;regionId&quot;:&quot;cn-hangzhou&quot;,&quot;agentSpaceName&quot;:&quot;my-agent-space&quot;,&quot;sourceProject&quot;:&quot;demo-project&quot;,&quot;sourceLogstore&quot;:&quot;demo-logstore&quot;,&quot;modeKey&quot;:&quot;create&quot;},&quot;rowModel&quot;:&quot;trace&quot;,&quot;fieldRecords&quot;:{},&quot;createdAt&quot;:1796868000000,&quot;updatedAt&quot;:1796868300000}</para>
        /// </summary>
        [NameInMap("payload")]
        [Validation(Required=false)]
        public object Payload { get; set; }

        /// <summary>
        /// <para>The associated pipeline name. This parameter is required for PUBLISHED and must be omitted or left as an empty string for DRAFT.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-pipeline</para>
        /// </summary>
        [NameInMap("pipelineName")]
        [Validation(Required=false)]
        public string PipelineName { get; set; }

        /// <summary>
        /// <para>The optional JSON summary used to display information such as the source and field count. Maximum size: 16 KiB. If omitted, the server extracts it from the full content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;rowModel&quot;:&quot;trace&quot;,&quot;sourceProject&quot;:&quot;demo-project&quot;,&quot;sourceLogstore&quot;:&quot;demo-logstore&quot;,&quot;modeKey&quot;:&quot;create&quot;,&quot;totalFields&quot;:0,&quot;pickerRecordCount&quot;:0,&quot;previewNames&quot;:&quot;&quot;,&quot;hasEntryState&quot;:false,&quot;createdAt&quot;:1796868000000,&quot;updatedAt&quot;:1796868300000}</para>
        /// </summary>
        [NameInMap("summary")]
        [Validation(Required=false)]
        public object Summary { get; set; }

    }

}
