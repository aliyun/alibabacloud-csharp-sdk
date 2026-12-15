// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SysOM20231230.Models
{
    public class GetGpuClusterArgsOptionsRequest : TeaModel {
        /// <summary>
        /// <ol>
        /// <item><description><para>Cluster machine list query scenario:
        /// Specify the retrieval type as comm_instance_id_list or instance_id_list.
        /// comm_instance_id_list: retrieves only the list of machines in the specified cluster that participate in collective communication.
        /// instance_id_list: retrieves the list of all machines in the specified cluster.</para>
        /// </description></item>
        /// <item><description><para>Cluster AI task list query scenario:
        /// Specify the retrieval type as comm_task_id_list or task_id_list.
        /// comm_task_id_list: retrieves only the list of tasks in the specified cluster that involve collective communication.
        /// task_id_list: retrieves the list of all tasks in the specified cluster.</para>
        /// </description></item>
        /// <item><description><para>Cluster AI job pod list query scenario:
        /// Specify the retrieval type as comm_pod_list or pod_list.
        /// comm_pod_list: retrieves only the list of pods in the specified cluster that participate in collective communication.
        /// pod_list: retrieves the list of all pods in the specified cluster.</para>
        /// </description></item>
        /// <item><description><para>Collective communication topology query scenario:
        /// communication: retrieves all communication group IDs.
        /// channel: retrieves the list of channels under the specified communication group ID.
        /// topoType: retrieves the topology types under the specified channel of the specified communication group ID.</para>
        /// </description></item>
        /// </ol>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance_id_list</para>
        /// </summary>
        [NameInMap("filterType")]
        [Validation(Required=false)]
        public string FilterType { get; set; }

        /// <summary>
        /// <para>The filter conditions in JSON format. The cluster_id field is required. Other supported filter conditions include:</para>
        /// <list type="bullet">
        /// <item><description>instance_id_list</description></item>
        /// <item><description>comm_instance_id_list</description></item>
        /// <item><description>pod_list</description></item>
        /// <item><description>comm_pod_list</description></item>
        /// <item><description>communication</description></item>
        /// <item><description>task_id_list</description></item>
        /// <item><description>comm_task_id_list</description></item>
        /// <item><description>channel</description></item>
        /// <item><description>topoType</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{
        /// &quot;cluster_id&quot;: &quot;cluster1&quot;
        /// }</para>
        /// </summary>
        [NameInMap("filterValues")]
        [Validation(Required=false)]
        public object FilterValues { get; set; }

    }

}
