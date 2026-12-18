// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class SwitchSynchronizationEndpointRequest : TeaModel {
        [NameInMap("Endpoint")]
        [Validation(Required=false)]
        public SwitchSynchronizationEndpointRequestEndpoint Endpoint { get; set; }
        public class SwitchSynchronizationEndpointRequestEndpoint : TeaModel {
            /// <summary>
            /// <para>The IP address of the new database.</para>
            /// <remarks>
            /// <para>This parameter is required and available only when <b>Endpoint.InstanceType</b> is set to <b>Express</b>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>172.15.185.***</para>
            /// </summary>
            [NameInMap("IP")]
            [Validation(Required=false)]
            public string IP { get; set; }

            /// <summary>
            /// <para>The ID of the ECS instance or virtual private cloud (VPC).</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>If <b>Endpoint.InstanceType</b> is set to <b>ECS</b>, specify the ID of the ECS instance.</description></item>
            /// </list>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>If <b>Endpoint.InstanceType</b> is set to <b>Express</b>, specify the ID of the VPC.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-bp11haem1kpkhoup****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The type of the instance on which the new database is deployed. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>LocalInstance</b>: a self-managed database with a public IP address.</description></item>
            /// <item><description><b>ECS</b>: a self-managed database hosted on an ECS instance.</description></item>
            /// <item><description><b>Express</b>: a self-managed database connected over an Express Connect circuit.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ECS</para>
            /// </summary>
            [NameInMap("InstanceType")]
            [Validation(Required=false)]
            public string InstanceType { get; set; }

            /// <summary>
            /// <para>The port that is used to access the new database.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3306</para>
            /// </summary>
            [NameInMap("Port")]
            [Validation(Required=false)]
            public string Port { get; set; }

            /// <summary>
            /// <para>The instance whose connection information is to be changed. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Source</b>: the source instance.</description></item>
            /// <item><description><b>Destination</b>: the destination instance.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Destination</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        [NameInMap("SourceEndpoint")]
        [Validation(Required=false)]
        public SwitchSynchronizationEndpointRequestSourceEndpoint SourceEndpoint { get; set; }
        public class SwitchSynchronizationEndpointRequestSourceEndpoint : TeaModel {
            /// <summary>
            /// <para>If the source and destination instances belong to different Alibaba Cloud accounts, you must specify this parameter to indicate the ID of the Alibaba Cloud account to which the source instance belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>14069264****</para>
            /// </summary>
            [NameInMap("OwnerID")]
            [Validation(Required=false)]
            public string OwnerID { get; set; }

            /// <summary>
            /// <para>If the source and destination instances belong to different Alibaba Cloud accounts, you must specify this parameter to specify the authorization role of the source instance. This way, the Alibaba Cloud account to which the destination instance belongs can access the information about the source instance.</para>
            /// <remarks>
            /// <para>For more information about the permissions required by the role and how to grant the permissions, see <a href="https://help.aliyun.com/document_detail/48468.html">How to configure RAM authorization for data migration or synchronization across Alibaba Cloud accounts</a>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>ram-for-dts</para>
            /// </summary>
            [NameInMap("Role")]
            [Validation(Required=false)]
            public string Role { get; set; }

        }

        /// <summary>
        /// <para>The Alibaba Cloud account ID. You do not need to specify this parameter because it will be deprecated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12323344****</para>
        /// </summary>
        [NameInMap("AccountId")]
        [Validation(Required=false)]
        public string AccountId { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public string OwnerId { get; set; }

        /// <summary>
        /// <para>The region ID. Specify this parameter to indicate the region where the instance resides. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The resource group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmzawhxxc****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The synchronization direction. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Forward</b>: forward.</description></item>
        /// <item><description><b>Reverse</b>: reverse.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Default value: <b>Forward</b>. The value <b>Reverse</b> takes effect only when the synchronization topology of the data synchronization instance is two-way synchronization.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Forward</para>
        /// </summary>
        [NameInMap("SynchronizationDirection")]
        [Validation(Required=false)]
        public string SynchronizationDirection { get; set; }

        /// <summary>
        /// <para>Instance ID of the data synchronization instance. You can call the DescribeSynchronizationJobs operation to query instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dtsexjk1alb116****</para>
        /// </summary>
        [NameInMap("SynchronizationJobId")]
        [Validation(Required=false)]
        public string SynchronizationJobId { get; set; }

    }

}
