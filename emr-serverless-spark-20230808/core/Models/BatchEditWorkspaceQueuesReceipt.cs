// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr_serverless_spark20230808.Models
{
    public class BatchEditWorkspaceQueuesReceipt : TeaModel {
        /// <summary>
        /// <para>这些队列的目标形态会在工作流里被逐步写下去。</para>
        /// </summary>
        [NameInMap("acceptedQueues")]
        [Validation(Required=false)]
        public List<string> AcceptedQueues { get; set; }

        /// <summary>
        /// <para>现值已经等于目标值，无需任何写入。</para>
        /// </summary>
        [NameInMap("skippedQueues")]
        [Validation(Required=false)]
        public List<string> SkippedQueues { get; set; }

        /// <summary>
        /// <para>为 null 表示本次请求的全部队列都已经是目标形态，没有起工作流（幂等 no-op）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>9527</para>
        /// </summary>
        [NameInMap("workflowInstanceId")]
        [Validation(Required=false)]
        public long? WorkflowInstanceId { get; set; }

        /// <summary>
        /// <para>工作空间id。</para>
        /// 
        /// <b>Example:</b>
        /// <para>w-1234abcd</para>
        /// </summary>
        [NameInMap("workspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
