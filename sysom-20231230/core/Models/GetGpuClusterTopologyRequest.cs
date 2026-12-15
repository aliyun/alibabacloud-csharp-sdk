// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SysOM20231230.Models
{
    public class GetGpuClusterTopologyRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the channel. This parameter is used to view the collective communication topology for a specified channel ID under a communication group, such as the tree or ring communication topology among ranks within a communication group. This parameter must be used together with communication_id and topo_type. ⚠️ You can use the channel filter parameter in the GetGpuClusterArgsOptions operation to obtain the list of channel IDs under a specified communication ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>communicationId =0x412523235123
        /// channelId=1
        /// topoType=ring</para>
        /// </summary>
        [NameInMap("channelId")]
        [Validation(Required=false)]
        public string ChannelId { get; set; }

        /// <summary>
        /// <para>The name of the cluster. You can select a cluster from the cluster list obtained by calling the GetListGpuCluster operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;cluster1&quot;</para>
        /// </summary>
        [NameInMap("clusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The ID of the communication group. This parameter is used to view the collective communication topology, such as the tree or ring communication topology among ranks within a specific communication group. This parameter must be used together with channel_id and topo_type. ⚠️ You can call the GetGpuClusterArgsOptions operation with the communication filter type to obtain the list of communication IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>communicationId =0x412523235123
        /// channelId=1
        /// topoType=ring</para>
        /// </summary>
        [NameInMap("communicationId")]
        [Validation(Required=false)]
        public string CommunicationId { get; set; }

        /// <summary>
        /// <para>The list of instances for which to query GPU topology information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;instance1&quot;, &quot;instance2&quot;,&quot;instance3&quot;]</para>
        /// </summary>
        [NameInMap("instanceIdList")]
        [Validation(Required=false)]
        public object InstanceIdList { get; set; }

        /// <summary>
        /// <para>The list of pods for which to query GPU topology information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;pod1&quot;, &quot;pod2&quot;,&quot;pod3&quot;]</para>
        /// </summary>
        [NameInMap("podList")]
        [Validation(Required=false)]
        public object PodList { get; set; }

        /// <summary>
        /// <para>The timestamp for the query. Default value: the current time. The timestamp must be accurate to seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1709740800</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The list of tasks for which to query GPU topology information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;task1&quot;, &quot;task2&quot;]</para>
        /// </summary>
        [NameInMap("taskIdList")]
        [Validation(Required=false)]
        public object TaskIdList { get; set; }

        /// <summary>
        /// <para>The type of the topology. This parameter is used to view the collective communication topology for a specified topology type under a communication group and channel ID, such as the tree or ring communication topology among ranks within a communication group. This parameter must be used together with communication_id and channel_id. ⚠️ You can use the topoType filter parameter in the GetGpuClusterArgsOptions operation to obtain the list of topology types for a specified communication ID and channel ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>communicationId =0x412523235123
        /// channelId=1
        /// topoType=ring</para>
        /// </summary>
        [NameInMap("topoType")]
        [Validation(Required=false)]
        public string TopoType { get; set; }

    }

}
