// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetCreateWorkflowInstancesResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID. You can use this ID to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22C97E95-F023-56B5-8852-B1A77A17XXXX</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The workflow instance creation results.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public GetCreateWorkflowInstancesResultResponseBodyResult Result { get; set; }
        public class GetCreateWorkflowInstancesResultResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The reason for the creation failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Invalid Param xxx</para>
            /// </summary>
            [NameInMap("FailureMessage")]
            [Validation(Required=false)]
            public string FailureMessage { get; set; }

            /// <summary>
            /// <para>The creation status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Creating: The creation is in progress.</description></item>
            /// <item><description>Created: The creation succeeded.</description></item>
            /// <item><description>CreateFailure: The creation failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Created</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The unified workflow instance IDs. The value of this field is the same for all task instances within a specific business date for a single trigger. This field is returned after the creation succeeds.</para>
            /// </summary>
            [NameInMap("UnifiedWorkflowInstanceIds")]
            [Validation(Required=false)]
            public List<long?> UnifiedWorkflowInstanceIds { get; set; }

            /// <summary>
            /// <para>The IDs of the successfully created workflow instances. You can pass an ID to <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/GetWorkflowInstance">GetWorkflowInstance</a> to query the instance details.</para>
            /// </summary>
            [NameInMap("WorkflowInstanceIds")]
            [Validation(Required=false)]
            public List<long?> WorkflowInstanceIds { get; set; }

            /// <summary>
            /// <para>The IDs of the task instances associated with the workflows. The IDs correspond to the values in <c>WorkflowInstanceIds</c> in sequence. This parameter is returned when the creation succeeds.</para>
            /// </summary>
            [NameInMap("WorkflowTaskInstanceIds")]
            [Validation(Required=false)]
            public List<long?> WorkflowTaskInstanceIds { get; set; }

        }

    }

}
