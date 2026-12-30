// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr_serverless_spark20230808.Models
{
    public class BatchEditWorkspaceQueuesBody : TeaModel {
        /// <summary>
        /// <para>待编辑的队列列表。每个条目独立表达一个队列的绝对目标形态；同一次请求内队列名不允许重复。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("queues")]
        [Validation(Required=false)]
        public List<BatchEditQueueSpec> Queues { get; set; }

        /// <summary>
        /// <para>工作空间id。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>w-1234abcd</para>
        /// </summary>
        [NameInMap("workspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
