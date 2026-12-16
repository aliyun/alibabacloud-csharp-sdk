// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alikafka20190916.Models
{
    public class UpgradePrePayOrderRequest : TeaModel {
        /// <summary>
        /// <para>The configurations of Confluent components.</para>
        /// </summary>
        [NameInMap("ConfluentConfig")]
        [Validation(Required=false)]
        public UpgradePrePayOrderRequestConfluentConfig ConfluentConfig { get; set; }
        public class UpgradePrePayOrderRequestConfluentConfig : TeaModel {
            /// <summary>
            /// <para>The number of CPU cores for the Connect component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("ConnectCU")]
            [Validation(Required=false)]
            public int? ConnectCU { get; set; }

            /// <summary>
            /// <para>The number of replicas for the Connect component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ConnectReplica")]
            [Validation(Required=false)]
            public int? ConnectReplica { get; set; }

            /// <summary>
            /// <para>The number of CPU cores for the Control Center component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("ControlCenterCU")]
            [Validation(Required=false)]
            public int? ControlCenterCU { get; set; }

            /// <summary>
            /// <para>The number of replicas for the Control Center component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ControlCenterReplica")]
            [Validation(Required=false)]
            public int? ControlCenterReplica { get; set; }

            /// <summary>
            /// <para>The disk capacity of the Control Center component. Unit: GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>300</para>
            /// </summary>
            [NameInMap("ControlCenterStorage")]
            [Validation(Required=false)]
            public int? ControlCenterStorage { get; set; }

            /// <summary>
            /// <para>The number of CPU cores for Kafka brokers.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("KafkaCU")]
            [Validation(Required=false)]
            public int? KafkaCU { get; set; }

            /// <summary>
            /// <para>The number of replicas for Kafka brokers.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("KafkaReplica")]
            [Validation(Required=false)]
            public int? KafkaReplica { get; set; }

            /// <summary>
            /// <para>The number of CPU cores for the Kafka REST Proxy component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("KafkaRestProxyCU")]
            [Validation(Required=false)]
            public int? KafkaRestProxyCU { get; set; }

            /// <summary>
            /// <para>The number of replicas for the Kafka REST Proxy component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("KafkaRestProxyReplica")]
            [Validation(Required=false)]
            public int? KafkaRestProxyReplica { get; set; }

            /// <summary>
            /// <para>The disk capacity of Kafka brokers. Unit: GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>800</para>
            /// </summary>
            [NameInMap("KafkaStorage")]
            [Validation(Required=false)]
            public int? KafkaStorage { get; set; }

            /// <summary>
            /// <para>The target number of CPU cores for each KRaft controller node in an existing KRaft mode instance. The value cannot be less than the current configuration and can be up to 20. When you change the specifications, you must retain the current metadata component mode of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("KraftControllerCU")]
            [Validation(Required=false)]
            public int? KraftControllerCU { get; set; }

            /// <summary>
            /// <para>The number of replicas for the KRaft controller component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("KraftControllerReplica")]
            [Validation(Required=false)]
            public int? KraftControllerReplica { get; set; }

            /// <summary>
            /// <para>The disk capacity of the KRaft controller component. Unit: GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("KraftControllerStorage")]
            [Validation(Required=false)]
            public int? KraftControllerStorage { get; set; }

            /// <summary>
            /// <para>The number of CPU cores for the ksqlDB component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("KsqlCU")]
            [Validation(Required=false)]
            public int? KsqlCU { get; set; }

            /// <summary>
            /// <para>The resource configuration list for the ksqlDB component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;Cu&quot;:2,&quot;InternalId&quot;:&quot;0&quot;,&quot;Replica&quot;:2,&quot;Storage&quot;:20,&quot;Type&quot;:&quot;byTopic&quot;}]</para>
            /// </summary>
            [NameInMap("KsqlList")]
            [Validation(Required=false)]
            public List<UpgradePrePayOrderRequestConfluentConfigKsqlList> KsqlList { get; set; }
            public class UpgradePrePayOrderRequestConfluentConfigKsqlList : TeaModel {
                /// <summary>
                /// <para>The number of CPU cores for the ksqlDB component.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Cu")]
                [Validation(Required=false)]
                public int? Cu { get; set; }

                /// <summary>
                /// <para>The internal ID of the ksqlDB component.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("InternalId")]
                [Validation(Required=false)]
                public string InternalId { get; set; }

                /// <summary>
                /// <para>The number of replicas for the ksqlDB component.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Replica")]
                [Validation(Required=false)]
                public int? Replica { get; set; }

                /// <summary>
                /// <para>The disk capacity of the ksqlDB component. Unit: GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("Storage")]
                [Validation(Required=false)]
                public int? Storage { get; set; }

                /// <summary>
                /// <para>The type of the ksqlDB component.</para>
                /// 
                /// <b>Example:</b>
                /// <para>byTopic</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The number of replicas for the ksqlDB component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("KsqlReplica")]
            [Validation(Required=false)]
            public int? KsqlReplica { get; set; }

            /// <summary>
            /// <para>The disk capacity of the ksqlDB component. Unit: GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("KsqlStorage")]
            [Validation(Required=false)]
            public int? KsqlStorage { get; set; }

            /// <summary>
            /// <para>The number of CPU cores for the Schema Registry component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SchemaRegistryCU")]
            [Validation(Required=false)]
            public int? SchemaRegistryCU { get; set; }

            /// <summary>
            /// <para>The number of replicas for the Schema Registry component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("SchemaRegistryReplica")]
            [Validation(Required=false)]
            public int? SchemaRegistryReplica { get; set; }

            /// <summary>
            /// <para>The number of CPU cores for the ZooKeeper component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ZooKeeperCU")]
            [Validation(Required=false)]
            public int? ZooKeeperCU { get; set; }

            /// <summary>
            /// <para>The number of replicas for the ZooKeeper component.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("ZooKeeperReplica")]
            [Validation(Required=false)]
            public int? ZooKeeperReplica { get; set; }

            /// <summary>
            /// <para>The disk capacity of the ZooKeeper component. Unit: GB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("ZooKeeperStorage")]
            [Validation(Required=false)]
            public int? ZooKeeperStorage { get; set; }

        }

        /// <summary>
        /// <para>The disk capacity.</para>
        /// <list type="bullet">
        /// <item><description><para>The specified disk capacity must be greater than or equal to the current disk capacity of the instance.</para>
        /// </description></item>
        /// <item><description><para>For the valid values, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing</a>.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If you upgrade a Confluent series instance, you do not need to specify this parameter. You must specify this parameter for subscription instances.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>900</para>
        /// </summary>
        [NameInMap("DiskSize")]
        [Validation(Required=false)]
        public int? DiskSize { get; set; }

        /// <summary>
        /// <para>The Internet traffic.</para>
        /// <list type="bullet">
        /// <item><description><para>The specified Internet traffic must be greater than or equal to the current Internet traffic of the instance.</para>
        /// </description></item>
        /// <item><description><para>For the valid values, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing</a>.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If <b>EipModel</b> is set to <b>true</b>, <b>EipMax</b> must be greater than 0.</description></item>
        /// <item><description>If <b>EipModel</b> is set to <b>false</b>, <b>EipMax</b> must be set to <b>0</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("EipMax")]
        [Validation(Required=false)]
        public int? EipMax { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable Internet access. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: Enable Internet access.</para>
        /// </description></item>
        /// <item><description><para>false: Disable Internet access.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If you upgrade a Confluent series instance, you do not need to specify this parameter. You must specify this parameter for subscription instances.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EipModel")]
        [Validation(Required=false)]
        public bool? EipModel { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alikafka_post-cn-mp919o4v****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The peak traffic (not recommended).</para>
        /// <list type="bullet">
        /// <item><description><para>The specified peak traffic must be greater than or equal to the current peak traffic of the instance.</para>
        /// </description></item>
        /// <item><description><para>You must specify either the peak traffic or the traffic specification. If you specify both, the traffic specification takes precedence. We recommend that you specify only the traffic specification.</para>
        /// </description></item>
        /// <item><description><para>For the valid values, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing</a>.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>40</para>
        /// </summary>
        [NameInMap("IoMax")]
        [Validation(Required=false)]
        public int? IoMax { get; set; }

        /// <summary>
        /// <para>The traffic specification (recommended).</para>
        /// <list type="bullet">
        /// <item><description><para>The specified traffic specification must be greater than or equal to the current traffic specification of the instance.</para>
        /// </description></item>
        /// <item><description><para>You must specify either the peak traffic or the traffic specification. If you specify both, the traffic specification takes precedence. We recommend that you specify only the traffic specification.</para>
        /// </description></item>
        /// <item><description><para>For the valid values, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing</a>.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If you upgrade a Confluent series instance, you do not need to specify this parameter. You must specify this parameter for subscription instances.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>alikafka.hw.2xlarge</para>
        /// </summary>
        [NameInMap("IoMaxSpec")]
        [Validation(Required=false)]
        public string IoMaxSpec { get; set; }

        /// <summary>
        /// <para>The billing method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>0</b>: Subscription</para>
        /// </description></item>
        /// <item><description><para><b>4</b>: Subscription for Confluent series</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("PaidType")]
        [Validation(Required=false)]
        public int? PaidType { get; set; }

        /// <summary>
        /// <para>The number of partitions (recommended).</para>
        /// <list type="bullet">
        /// <item><description><para>You must specify either the number of partitions or the topic specification. We recommend that you specify only the number of partitions.</para>
        /// </description></item>
        /// <item><description><para>If you specify both the number of partitions and the topic specification, the system verifies whether they are equivalent based on the legacy topic sales model. If they are not equivalent, the request fails. If they are equivalent, the purchase is based on the number of partitions.</para>
        /// </description></item>
        /// <item><description><para>For the valid values, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing</a>.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If you upgrade a Confluent series instance, you do not need to specify this parameter. You must specify this parameter for subscription instances.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("PartitionNum")]
        [Validation(Required=false)]
        public int? PartitionNum { get; set; }

        /// <summary>
        /// <para>The region ID of the instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The edition type.</para>
        /// <para>Valid values for ApsaraMQ for Kafka instances:</para>
        /// <list type="bullet">
        /// <item><description><para><b>normal</b>: Standard Edition (High Write)</para>
        /// </description></item>
        /// <item><description><para><b>professional</b>: Professional Edition (High Write)</para>
        /// </description></item>
        /// <item><description><para><b>professionalForHighRead</b>: Professional Edition (High Read)</para>
        /// </description></item>
        /// </list>
        /// <para>Valid values for Confluent instances:</para>
        /// <list type="bullet">
        /// <item><description><para><b>professional</b>: Professional Edition</para>
        /// </description></item>
        /// <item><description><para><b>enterprise</b>: Enterprise Edition</para>
        /// </description></item>
        /// </list>
        /// <para>You cannot downgrade an instance from Professional Edition to Standard Edition. For more information about the preceding edition types, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>professional</para>
        /// </summary>
        [NameInMap("SpecType")]
        [Validation(Required=false)]
        public string SpecType { get; set; }

        /// <summary>
        /// <para>The number of topics (not recommended).</para>
        /// <list type="bullet">
        /// <item><description><para>You must specify either the number of partitions or the topic specification. We recommend that you specify only the number of partitions.</para>
        /// </description></item>
        /// <item><description><para>If you specify both the number of partitions and the topic specification, the system verifies whether they are equivalent based on the legacy topic sales model. If they are not equivalent, the request fails. If they are equivalent, the purchase is based on the number of partitions.</para>
        /// </description></item>
        /// <item><description><para>The default value varies based on the traffic specification. If the number of topics exceeds the default value, you are charged extra fees.</para>
        /// </description></item>
        /// <item><description><para>For the valid values, see <a href="https://help.aliyun.com/document_detail/84737.html">Billing</a>.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("TopicQuota")]
        [Validation(Required=false)]
        public int? TopicQuota { get; set; }

    }

}
