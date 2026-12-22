// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class Cluster : TeaModel {
        /// <summary>
        /// <para>The cluster ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-b933c5aac8fe****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The cluster name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>emrtest</para>
        /// </summary>
        [NameInMap("ClusterName")]
        [Validation(Required=false)]
        public string ClusterName { get; set; }

        /// <summary>
        /// <para>The cluster status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>STARTING: Starting.</description></item>
        /// <item><description>START_FAILED: Start failed.</description></item>
        /// <item><description>BOOTSTRAPPING: Bootstrap action initialization.</description></item>
        /// <item><description>RUNNING: Running.</description></item>
        /// <item><description>TERMINATING: Terminating.</description></item>
        /// <item><description>TERMINATED: Terminated.</description></item>
        /// <item><description>TERMINATED_WITH_ERRORS: Terminated due to exceptions.</description></item>
        /// <item><description>TERMINATE_FAILED: Termination failed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>RUNNING</para>
        /// </summary>
        [NameInMap("ClusterState")]
        [Validation(Required=false)]
        public string ClusterState { get; set; }

        /// <summary>
        /// <para>The cluster type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>DATALAKE: New-version data lake.</description></item>
        /// <item><description>OLAP: Data analytics.</description></item>
        /// <item><description>DATAFLOW: Real-time data stream.</description></item>
        /// <item><description>DATASERVING: Data serving.</description></item>
        /// <item><description>CUSTOM: Custom hybrid cluster.</description></item>
        /// <item><description>HADOOP: Legacy data lake.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DATALAKE</para>
        /// </summary>
        [NameInMap("ClusterType")]
        [Validation(Required=false)]
        public string ClusterType { get; set; }

        /// <summary>
        /// <para>The timestamp when the cluster was created. The value is the total number of milliseconds from January 1, 1970 (00:00:00 GMT) to the time when the cluster was created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1592837465784</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public long? CreateTime { get; set; }

        /// <summary>
        /// <para>The deletion protection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DeletionProtection")]
        [Validation(Required=false)]
        public bool? DeletionProtection { get; set; }

        /// <summary>
        /// <para>The application deployment mode of the cluster. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NORMAL: Non-high-availability deployment.</description></item>
        /// <item><description>HA: High-availability deployment.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>HA</para>
        /// </summary>
        [NameInMap("DeployMode")]
        [Validation(Required=false)]
        public string DeployMode { get; set; }

        /// <summary>
        /// <para>The cluster description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EMR cluster</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The EMR default role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AliyunEMRDefaultRole</para>
        /// </summary>
        [NameInMap("EmrDefaultRole")]
        [Validation(Required=false)]
        public string EmrDefaultRole { get; set; }

        /// <summary>
        /// <para>The timestamp when the cluster was deleted. The value is the total number of milliseconds from January 1, 1970 (00:00:00 GMT) to the time when the cluster was deleted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1592837465784</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The timestamp when the cluster expires. The value is the total number of milliseconds from January 1, 1970 (00:00:00 GMT) to the time when the cluster expires.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1592837465784</para>
        /// </summary>
        [NameInMap("ExpireTime")]
        [Validation(Required=false)]
        public long? ExpireTime { get; set; }

        /// <summary>
        /// <para>The node attributes.</para>
        /// </summary>
        [NameInMap("NodeAttributes")]
        [Validation(Required=false)]
        public NodeAttributes NodeAttributes { get; set; }

        /// <summary>
        /// <para>The payment type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PayAsYouGo: Pay-as-you-go.</description></item>
        /// <item><description>Subscription: Subscription.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PayAsYouGo</para>
        /// </summary>
        [NameInMap("PaymentType")]
        [Validation(Required=false)]
        public string PaymentType { get; set; }

        /// <summary>
        /// <para>The UNIX timestamp when the cluster became active. The value is the total number of milliseconds from January 1, 1970 (00:00:00 GMT) to the available time of the cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1592837465784</para>
        /// </summary>
        [NameInMap("ReadyTime")]
        [Validation(Required=false)]
        public long? ReadyTime { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The EMR release version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EMR-5.8.0</para>
        /// </summary>
        [NameInMap("ReleaseVersion")]
        [Validation(Required=false)]
        public string ReleaseVersion { get; set; }

        /// <summary>
        /// <para>The resource group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmzabjyop****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The Kerberos safe mode pattern of the cluster. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NORMAL: Normal pattern. Kerberos is not enabled.</description></item>
        /// <item><description>KERBEROS: Kerberos pattern is enabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NORMAL</para>
        /// </summary>
        [NameInMap("SecurityMode")]
        [Validation(Required=false)]
        public string SecurityMode { get; set; }

        /// <summary>
        /// <para>The reason for the cluster status change.</para>
        /// </summary>
        [NameInMap("StateChangeReason")]
        [Validation(Required=false)]
        public ClusterStateChangeReason StateChangeReason { get; set; }

        /// <summary>
        /// <para>The subscription configuration.</para>
        /// </summary>
        [NameInMap("SubscriptionConfig")]
        [Validation(Required=false)]
        public SubscriptionConfig SubscriptionConfig { get; set; }

        /// <summary>
        /// <para>The cluster tags.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<Tag> Tags { get; set; }

    }

}
