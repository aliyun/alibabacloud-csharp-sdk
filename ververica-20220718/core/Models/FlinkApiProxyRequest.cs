// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class FlinkApiProxyRequest : TeaModel {
        /// <summary>
        /// <para>The path of the Flink REST API. For example, you can use /jobs/jobid/config to obtain the configuration information of the job corresponding to the job ID. For more information, see the <a href="https://nightlies.apache.org/flink/flink-docs-release-1.19/zh/docs/ops/rest_api/">Flink community REST API documentation</a>.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("flinkApiPath")]
        [Validation(Required=false)]
        public string FlinkApiPath { get; set; }

        /// <summary>
        /// <para>The name of the namespace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-namespace</para>
        /// </summary>
        [NameInMap("namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The ID of the resource. If the resource type is jobs, use the job ID. If the resource type is sessionclusters, use the name of the session cluster.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5a27a3aa-c5b9-4dc1-8c86-be57d2d6****</para>
        /// </summary>
        [NameInMap("resourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        /// <summary>
        /// <para>The type of the resource. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>
        /// jobs
        /// </description></item>
        /// <item><description>
        /// sessionclusters
        /// </description></item>
        /// </list>
        /// 
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>jobs</para>
        /// </summary>
        [NameInMap("resourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

    }

}
