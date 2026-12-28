// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeAssetsSecurityEventSummaryRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the container cluster to query.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~DescribeGroupedContainerInstances~~">DescribeGroupedContainerInstances</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cc58f827d893f4d7fb3e34b5d4395****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The container search field. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>instanceId</b>: the container instance ID</description></item>
        /// <item><description><b>clusterId</b>: the cluster ID</description></item>
        /// <item><description><b>regionId</b>: the container region</description></item>
        /// <item><description><b>clusterName</b>: the cluster name</description></item>
        /// <item><description><b>image</b>: the image name</description></item>
        /// <item><description><b>imageRepoName</b>: the image repository name</description></item>
        /// <item><description><b>imageRepoNamespace</b>: the image repository namespace</description></item>
        /// <item><description><b>imageRepoTag</b>: the image repository tag</description></item>
        /// <item><description><b>imageDigest</b>: the image digest</description></item>
        /// <item><description><b>clusterType</b>: the cluster type</description></item>
        /// <item><description><b>hostIp</b>: the public IP address</description></item>
        /// <item><description><b>pod</b>: the pod</description></item>
        /// <item><description><b>podIp</b>: the pod IP address</description></item>
        /// <item><description><b>containerId</b>: the container ID</description></item>
        /// <item><description><b>vulStatus</b>: whether the container has vulnerabilities</description></item>
        /// <item><description><b>alarmStatus</b>: whether the container has security alerts</description></item>
        /// <item><description><b>riskStatus</b>: whether the container has risks</description></item>
        /// <item><description><b>riskLevel</b>: the risk level of the container</description></item>
        /// <item><description><b>containerScope</b>: the container type</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>clusterName</para>
        /// </summary>
        [NameInMap("ContainerFieldName")]
        [Validation(Required=false)]
        public string ContainerFieldName { get; set; }

        /// <summary>
        /// <para>The value of the container search field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>arms-prom-operator</para>
        /// </summary>
        [NameInMap("ContainerFieldValue")]
        [Validation(Required=false)]
        public string ContainerFieldValue { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The source IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>113.108.XX.XX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

    }

}
