// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eflo_controller20221215.Models
{
    public class CreateNodeGroupRequest : TeaModel {
        /// <summary>
        /// <para>The cluster ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i118191731740041623425</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The node ID.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("NodeGroup")]
        [Validation(Required=false)]
        public CreateNodeGroupRequestNodeGroup NodeGroup { get; set; }
        public class CreateNodeGroupRequestNodeGroup : TeaModel {
            /// <summary>
            /// <para>The zone.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-wulanchabu-b</para>
            /// </summary>
            [NameInMap("Az")]
            [Validation(Required=false)]
            public string Az { get; set; }

            /// <summary>
            /// <para>Specifies whether file system mounting is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("FileSystemMountEnabled")]
            [Validation(Required=false)]
            public bool? FileSystemMountEnabled { get; set; }

            /// <summary>
            /// <para>The image ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i191887641687336652616</para>
            /// </summary>
            [NameInMap("ImageId")]
            [Validation(Required=false)]
            public string ImageId { get; set; }

            /// <summary>
            /// <para>The name of the key pair. This parameter is optional. You can also set this parameter by calling UpdateNodeAttribute after the scale-out is complete. You must specify at least one of LoginPassword and KeyPairName. If neither is specified, the API returns InvalidParameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-keypair</para>
            /// </summary>
            [NameInMap("KeyPairName")]
            [Validation(Required=false)]
            public string KeyPairName { get; set; }

            /// <summary>
            /// <para>The logon password. This parameter is optional. You can also set this parameter by calling UpdateNodeAttribute after the scale-out is complete. You must specify at least one of LoginPassword and KeyPairName. If neither is specified, the API returns InvalidParameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-LoginPassword</para>
            /// </summary>
            [NameInMap("LoginPassword")]
            [Validation(Required=false)]
            public string LoginPassword { get; set; }

            /// <summary>
            /// <para>The machine type.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mock-machine-type3</para>
            /// </summary>
            [NameInMap("MachineType")]
            [Validation(Required=false)]
            public string MachineType { get; set; }

            /// <summary>
            /// <para>The network interface parameters.</para>
            /// </summary>
            [NameInMap("NetworkInterface")]
            [Validation(Required=false)]
            public List<CreateNodeGroupRequestNodeGroupNetworkInterface> NetworkInterface { get; set; }
            public class CreateNodeGroupRequestNodeGroupNetworkInterface : TeaModel {
                /// <summary>
                /// <para>The traffic mode of the network interface. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Standard: Uses the TCP traffic mode. This is the default value.</description></item>
                /// <item><description>HighPerformance: Enables the Elastic RDMA Interface (ERI) and uses the RDMA traffic mode.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Standard</para>
                /// </summary>
                [NameInMap("NetworkInterfaceTrafficMode")]
                [Validation(Required=false)]
                public string NetworkInterfaceTrafficMode { get; set; }

                /// <summary>
                /// <para>The type of elastic network interfaces (ENIs). Valid value:</para>
                /// <list type="bullet">
                /// <item><description>Primary: Primary network interface controller (NIC).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Primary</para>
                /// </summary>
                [NameInMap("NetworkInterfaceType")]
                [Validation(Required=false)]
                public string NetworkInterfaceType { get; set; }

                /// <summary>
                /// <para>The number of queue pairs for the RDMA network interface. If you want to attach multiple RDMA network interfaces to the instance, we recommend that you manually specify the QueuePairNumber for each network interface based on the maximum QueuePairNumber supported by the instance type and the planned number of network interfaces. Ensure that the total number of queue pairs for all network interfaces does not exceed the maximum value allowed for the instance type. You can call DescribeNodeType to view the upper limit of the instance type. Note: This parameter takes effect only when NetworkInterfaceTrafficMode is set to HighPerformance. If you do not specify this parameter, the primary network interface occupies the maximum number of queue pairs allowed for the instance type, which is 120.</para>
                /// 
                /// <b>Example:</b>
                /// <para>80</para>
                /// </summary>
                [NameInMap("QueuePairNumber")]
                [Validation(Required=false)]
                public int? QueuePairNumber { get; set; }

            }

            /// <summary>
            /// <para>The network attribute settings.</para>
            /// </summary>
            [NameInMap("NetworkOptions")]
            [Validation(Required=false)]
            public CreateNodeGroupRequestNodeGroupNetworkOptions NetworkOptions { get; set; }
            public class CreateNodeGroupRequestNodeGroupNetworkOptions : TeaModel {
                /// <summary>
                /// <para>The jumbo frame setting at the node group level. If the machine type supports jumbo frames, you can choose to enable or disable them. Nodes are scaled out based on the group-level jumbo frame setting. If this setting is not configured for the group, the cluster-level jumbo frame configuration is used for scale-out. If the machine type does not support jumbo frames, explicitly passing true or false is rejected, and a 400 InvalidParameter error is returned. You can call ListMachineNetworkInfo to check whether the machine type supports jumbo frames.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("EnableJumboFrame")]
                [Validation(Required=false)]
                public bool? EnableJumboFrame { get; set; }

            }

            /// <summary>
            /// <para>The description of the node group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Node group description</para>
            /// </summary>
            [NameInMap("NodeGroupDescription")]
            [Validation(Required=false)]
            public string NodeGroupDescription { get; set; }

            /// <summary>
            /// <para>The name of the node group.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PAI-LINGJUN</para>
            /// </summary>
            [NameInMap("NodeGroupName")]
            [Validation(Required=false)]
            public string NodeGroupName { get; set; }

            /// <summary>
            /// <para>The name of the Resource Access Management (RAM) role for the node. You can call the ListRoles API operation to query the RAM roles that you have created. The trusted entity of the role must be Lingjun AI Computing Service.
            /// Note: You cannot clear an existing role.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xianwen-test-ram-role</para>
            /// </summary>
            [NameInMap("RamRoleName")]
            [Validation(Required=false)]
            public string RamRoleName { get; set; }

            /// <summary>
            /// <para>The system cloud disk configuration details.</para>
            /// </summary>
            [NameInMap("SystemDisk")]
            [Validation(Required=false)]
            public CreateNodeGroupRequestNodeGroupSystemDisk SystemDisk { get; set; }
            public class CreateNodeGroupRequestNodeGroupSystemDisk : TeaModel {
                /// <summary>
                /// <para>The cloud disk type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>cloud_essd: ESSD (which provides higher performance than standard SSD).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>clou_essd</para>
                /// </summary>
                [NameInMap("Category")]
                [Validation(Required=false)]
                public string Category { get; set; }

                /// <summary>
                /// <para>Specifies whether to encrypt the system cloud disk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Encrypts the cloud disk.</description></item>
                /// <item><description>false: Does not encrypt the cloud disk.</description></item>
                /// </list>
                /// <para>Default value: false.</para>
                /// <remarks>
                /// <para>Notice: When you create a cloud disk from an encrypted snapshot that is shared with you, you must set the Encrypted request parameter to true to ensure that the created cloud disk is encrypted by using your own key.</notice></para>
                /// </remarks>
                /// <remarks>
                /// <para>System cloud disk encryption during instance creation is not supported in Hong Kong (China) Zone D and Singapore Zone A (when the zone is active).</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Encrypted")]
                [Validation(Required=false)]
                public bool? Encrypted { get; set; }

                /// <summary>
                /// <para>The KMS key ID for the system cloud disk.</para>
                /// <para>If the Encrypted Settings are set to true but you do not specify KMSKeyId, the default key is used for encryption, and the KMSKeyId value is returned after the instance is created.</para>
                /// <list type="bullet">
                /// <item><description>If the cloud disk is created from an unshared encrypted snapshot, the encryption key used for the snapshot is used by default.</description></item>
                /// <item><description>If the cloud disk is created from a shared encrypted snapshot, the service key is used by default.</description></item>
                /// <item><description>If the cloud disk is created in a region where account-level default encryption for Elastic Block Storage (EBS) is enabled, the specified account-level key is used by default.</description></item>
                /// <item><description>In other cases, the service key is used by default.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2ae0a815-a877-4bce-b5ec-4becb8ab4d89</para>
                /// </summary>
                [NameInMap("KMSKeyId")]
                [Validation(Required=false)]
                public string KMSKeyId { get; set; }

                /// <summary>
                /// <para>The performance level Settings of the ESSD (which provides higher performance than standard SSD) used as the system cloud disk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>PL0: A single disk can deliver up to 10,000 random read/write IOPS.</description></item>
                /// <item><description>PL1: A single disk can deliver up to 50,000 random read/write IOPS.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PL1</para>
                /// </summary>
                [NameInMap("PerformanceLevel")]
                [Validation(Required=false)]
                public string PerformanceLevel { get; set; }

                /// <summary>
                /// <para>The size of the cloud disk. Unit: GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000</para>
                /// </summary>
                [NameInMap("Size")]
                [Validation(Required=false)]
                public int? Size { get; set; }

            }

            /// <summary>
            /// <para>The custom executable shell script. The script must be Base64-encoded. The maximum size of the raw data is 16 KB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ZWNobyBoZWxsbyBlY3Mh</para>
            /// </summary>
            [NameInMap("UserData")]
            [Validation(Required=false)]
            public string UserData { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable GPU virtualization.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("VirtualGpuEnabled")]
            [Validation(Required=false)]
            public bool? VirtualGpuEnabled { get; set; }

        }

        /// <summary>
        /// <para>The node information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;NodeUnitId&quot;:&quot;3c2999a8-2b95-4409-93c5-ad3985fc5c9f&quot;,&quot;ResourceGroupId&quot;:&quot;&quot;,&quot;MaxNodes&quot;:0,&quot;NodeUnitName&quot;:&quot;asi_cn-serverless-sale_e01-lingjun-psale&quot;}</para>
        /// </summary>
        [NameInMap("NodeUnit")]
        [Validation(Required=false)]
        public Dictionary<string, object> NodeUnit { get; set; }

    }

}
