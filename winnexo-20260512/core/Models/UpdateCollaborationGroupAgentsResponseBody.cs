// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class UpdateCollaborationGroupAgentsResponseBody : TeaModel {
        /// <summary>
        /// <para>The complete list of technical names of the digital employees after the update.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sales_assistant&quot;]</para>
        /// </summary>
        [NameInMap("agentNames")]
        [Validation(Required=false)]
        public List<string> AgentNames { get; set; }

        /// <summary>
        /// <para>The business status code. A string value of 200 is returned for success. For failures, use the error code to identify the cause.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The ID of the collaboration workspace, such as cg_123456.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cg_123456</para>
        /// </summary>
        [NameInMap("collaborationGroupId")]
        [Validation(Required=false)]
        public string CollaborationGroupId { get; set; }

        /// <summary>
        /// <para>The description of the business execution result. For failures, this field contains a description to help the caller locate the cause.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The tracking ID of the request, which is used to troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01900000-0000-7000-8000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The optimistic lock version of the workspace main table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public long? Version { get; set; }

    }

}
