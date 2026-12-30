// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr_serverless_spark20230808.Models
{
    public class BatchEditQueueSpec : TeaModel {
        /// <summary>
        /// <para>队列描述。不传表示不修改。</para>
        /// 
        /// <b>Example:</b>
        /// <para>开发调试队列</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>运行环境。不传表示不修改。</para>
        /// </summary>
        [NameInMap("environments")]
        [Validation(Required=false)]
        public List<string> Environments { get; set; }

        /// <summary>
        /// <para>GPU 机型列表。不传表示不修改。</para>
        /// </summary>
        [NameInMap("gpuSpec")]
        [Validation(Required=false)]
        public List<string> GpuSpec { get; set; }

        /// <summary>
        /// <para>资源规格（绝对目标值）。不传表示只修改描述 / 环境 / gpuSpec，不重算配额。</para>
        /// </summary>
        [NameInMap("resourceSpec")]
        [Validation(Required=false)]
        public ResourceSpec ResourceSpec { get; set; }

        /// <summary>
        /// <para>队列名称。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dev_queue</para>
        /// </summary>
        [NameInMap("workspaceQueueName")]
        [Validation(Required=false)]
        public string WorkspaceQueueName { get; set; }

    }

}
