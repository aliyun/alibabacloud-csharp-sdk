// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class ModifyInstanceAttributeRequest : TeaModel {
        [NameInMap("CpuOptions")]
        [Validation(Required=false)]
        public ModifyInstanceAttributeRequestCpuOptions CpuOptions { get; set; }
        public class ModifyInstanceAttributeRequestCpuOptions : TeaModel {
            /// <summary>
            /// <para>The number of CPU cores. This parameter does not support custom settings and can only use the default value.</para>
            /// <para>&lt;props=&quot;china&quot;&gt;Default value: See <a href="https://help.aliyun.com/document_detail/145895.html">Customize CPU options</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Core")]
            [Validation(Required=false)]
            public int? Core { get; set; }

            /// <summary>
            /// <para>The number of threads per core. The number of vCPUs of the ECS instance is calculated by using the following formula: Number of vCPUs = Value of CpuOptions.Core × Value of CpuOptions.ThreadsPerCore.</para>
            /// <list type="bullet">
            /// <item><description><para>A value of 1 for CpuOptions.ThreadsPerCore indicates that CPU hyper-threading is disabled.</para>
            /// </description></item>
            /// <item><description><para>Only specific instance types support the configuration of the number of threads per core.</para>
            /// </description></item>
            /// </list>
            /// <para>&lt;props=&quot;china&quot;&gt;Valid values and default value: See <a href="https://help.aliyun.com/document_detail/145895.html">Customize CPU options</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ThreadsPerCore")]
            [Validation(Required=false)]
            public int? ThreadsPerCore { get; set; }

            /// <summary>
            /// <para>The CPU topology type of the instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ContinuousCoreToHTMapping: In the CPU topology of the instance, the hyper-threads (HTs) of the same core are continuous.</description></item>
            /// <item><description>DiscreteCoreToHTMapping: The HTs of the same core are discrete.</description></item>
            /// </list>
            /// <para>Default value: none.</para>
            /// <para>Take note of the following item when you use this parameter:</para>
            /// <list type="bullet">
            /// <item><description>The instance must be in the Stopped state.</description></item>
            /// </list>
            /// <remarks>
            /// <para>Only specific instance types support this parameter. For more information about the supported instance types, see <a href="https://help.aliyun.com/document_detail/2636059.html">View and modify the CPU topology structure</a>.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>DiscreteCoreToHTMapping</para>
            /// </summary>
            [NameInMap("TopologyType")]
            [Validation(Required=false)]
            public string TopologyType { get; set; }

            /// <summary>
            /// <para>The list of allowed CPU platforms. This field is valid only for cross-platform instance types, which currently include only e instances.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;intel&quot;]</para>
            /// </summary>
            [NameInMap("AllowedCpuPlatforms")]
            [Validation(Required=false)]
            public List<string> AllowedCpuPlatforms { get; set; }

            /// <summary>
            /// <remarks>
            /// <para>This parameter is in invitational preview and is not available.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>enabled</para>
            /// </summary>
            [NameInMap("NestedVirtualization")]
            [Validation(Required=false)]
            public string NestedVirtualization { get; set; }

        }

        /// <summary>
        /// <para>The performance mode of the burstable instance. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Standard: standard mode.</description></item>
        /// <item><description>Unlimited: unlimited mode.</description></item>
        /// </list>
        /// <para>For more information about the performance modes of burstable instances, see <a href="https://help.aliyun.com/document_detail/59977.html">Overview of burstable instances</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Standard</para>
        /// </summary>
        [NameInMap("CreditSpecification")]
        [Validation(Required=false)]
        public string CreditSpecification { get; set; }

        /// <summary>
        /// <para>The release protection attribute of the instance. Specifies whether the instance can be released from the ECS console or by calling the <a href="https://help.aliyun.com/document_detail/25507.html">DeleteInstance</a> operation.</para>
        /// <remarks>
        /// <para>This attribute applies only to pay-as-you-go instances and restricts only manual release operations. It does not take effect on system release operations.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DeletionProtection")]
        [Validation(Required=false)]
        public bool? DeletionProtection { get; set; }

        /// <summary>
        /// <para>The instance description. The description must be 2 to 256 characters in length and can contain letters and Chinese characters. It cannot start with http:// or https://.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testInstanceDescription</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the Jumbo Frame communication mode for the instance MTU. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: enables the Jumbo Frame communication mode.</description></item>
        /// <item><description>false: disables the Jumbo Frame communication mode.</description></item>
        /// </list>
        /// <para>Take note of the following items when you use this parameter:</para>
        /// <list type="bullet">
        /// <item><description>The instance must be in the Running or Stopped state.</description></item>
        /// <item><description>The instance must be an ECS instance in a virtual private cloud (VPC).</description></item>
        /// <item><description>After you enable the Jumbo Frame feature, the MTU value of the instance is changed to 8500. After you disable the feature, the MTU value is rolled back to 1500.
        /// Only specific instance types support the Jumbo Frame feature. For more information, see <a href="https://help.aliyun.com/document_detail/200512.html">ECS instance MTU</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableJumboFrame")]
        [Validation(Required=false)]
        public bool? EnableJumboFrame { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable VPC network traffic encryption. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: enables VPC network traffic encryption.</description></item>
        /// <item><description>false: disables VPC network traffic encryption.<remarks>
        /// <para>This parameter is in invitational preview and is not available.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableNetworkEncryption")]
        [Validation(Required=false)]
        public bool? EnableNetworkEncryption { get; set; }

        /// <summary>
        /// <para>The hostname of the operating system. Take note of the following items when you use this parameter:</para>
        /// <list type="bullet">
        /// <item><description><para>The instance cannot be in the Pending or Starting state. Otherwise, the hostname and the /etc/hosts configuration may become invalid. You can call the <a href="https://help.aliyun.com/document_detail/25506.html">DescribeInstances</a> operation to query the current state of the instance.</para>
        /// </description></item>
        /// <item><description><para>The new hostname takes effect after you restart the instance. You can restart the instance in the ECS console (for more information, see <a href="https://help.aliyun.com/document_detail/25440.html">Restart an instance</a>) or by calling the <a href="https://help.aliyun.com/document_detail/25502.html">RebootInstance</a> operation. Restarting the instance from within the operating system does not take effect.</para>
        /// </description></item>
        /// </list>
        /// <para>The hostname is subject to the following limits based on the operating system:</para>
        /// <list type="bullet">
        /// <item><description><para>Windows Server: The hostname must be 2 to 15 characters in length and can contain uppercase letters, lowercase letters, digits, and hyphens (-). It cannot start or end with a hyphen (-), contain consecutive hyphens (-), or contain only digits.</para>
        /// </description></item>
        /// <item><description><para>Other operating systems such as Linux: The hostname must be 2 to 64 characters in length. You can use periods (.) to separate the hostname into multiple segments. Each segment can contain uppercase letters, lowercase letters, digits, and hyphens (-). Consecutive periods (.) or hyphens (-) are not allowed. The hostname cannot start or end with a period (.) or a hyphen (-).</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>testHostName</para>
        /// </summary>
        [NameInMap("HostName")]
        [Validation(Required=false)]
        public string HostName { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp67acfmxazb4ph****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The instance name. The name must be 2 to 128 characters in length and can contain letters and Chinese characters. It must start with a letter or a Chinese character and cannot start with http:// or https://. It can contain digits, colons (:), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>testInstanceName</para>
        /// </summary>
        [NameInMap("InstanceName")]
        [Validation(Required=false)]
        public string InstanceName { get; set; }

        /// <summary>
        /// <para>The number of queues for the primary network interface controller (NIC). Take note of the following items when you use this parameter:</para>
        /// <list type="bullet">
        /// <item><description>The instance must be in the Stopped state.</description></item>
        /// <item><description>The value cannot exceed the maximum number of queues per NIC allowed for the instance type. The total number of queues for all NICs of the instance cannot exceed the total queue quota allowed for the instance type. You can call the <a href="https://help.aliyun.com/document_detail/25620.html">DescribeInstanceTypes</a> operation to query the maximum number of queues per NIC and the total queue quota for the instance type.</description></item>
        /// <item><description>If you set this parameter to -1, the number of queues for the primary NIC is reset to the default value for the instance type. You can call the <a href="https://help.aliyun.com/document_detail/25620.html">DescribeInstanceTypes</a> operation to query the default number of queues for the Elastic Network Interface (ENI) of the instance type.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("NetworkInterfaceQueueNumber")]
        [Validation(Required=false)]
        public int? NetworkInterfaceQueueNumber { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The password of the instance. The password must be 8 to 30 characters in length and must contain at least three of the following character types: uppercase letters, lowercase letters, digits, and special characters. Special characters include: <b>()`~!@#$%^&amp;*-_+=|{}[]:;&quot;&lt;&gt;,.?/</b>. For Windows instances, the password cannot start with a forward slash (/). Take note of the following items when you use this parameter:</para>
        /// <list type="bullet">
        /// <item><description>The instance cannot be in the Starting state.</description></item>
        /// <item><description>The new password takes effect after you restart the instance. You can restart the instance in the ECS console (for more information, see <a href="https://help.aliyun.com/document_detail/25440.html">Restart an instance</a>) or by calling the <a href="https://help.aliyun.com/document_detail/25502.html">RebootInstance</a> operation. Restarting the instance from within the operating system does not take effect.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If you specify the Password parameter, use HTTPS to send the request to prevent password leaks.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Test123456&amp;$</para>
        /// </summary>
        [NameInMap("Password")]
        [Validation(Required=false)]
        public string Password { get; set; }

        /// <summary>
        /// <para>The private domain name configuration set of the instance.</para>
        /// <para>For more information about private private domain resolution, see <a href="https://help.aliyun.com/document_detail/2844797.html">Private private domain resolution for ECS</a>.</para>
        /// </summary>
        [NameInMap("PrivateDnsNameOptions")]
        [Validation(Required=false)]
        public ModifyInstanceAttributeRequestPrivateDnsNameOptions PrivateDnsNameOptions { get; set; }
        public class ModifyInstanceAttributeRequestPrivateDnsNameOptions : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable the resolution of instance ID-based domain names to IPv6 addresses. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: enables the resolution.</description></item>
            /// <item><description>false: disables the resolution.</description></item>
            /// </list>
            /// <para>Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("EnableInstanceIdDnsAAAARecord")]
            [Validation(Required=false)]
            public bool? EnableInstanceIdDnsAAAARecord { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the resolution of instance ID-based domain names to IPv4 addresses. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: enables the resolution.</description></item>
            /// <item><description>false: disables the resolution.</description></item>
            /// </list>
            /// <para>Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("EnableInstanceIdDnsARecord")]
            [Validation(Required=false)]
            public bool? EnableInstanceIdDnsARecord { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the resolution of IP-based domain names to IPv4 addresses. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: enables the resolution.</description></item>
            /// <item><description>false: disables the resolution.</description></item>
            /// </list>
            /// <para>Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("EnableIpDnsARecord")]
            [Validation(Required=false)]
            public bool? EnableIpDnsARecord { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the reverse resolution of IPv4 addresses to IP-based domain names. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: enables the resolution.</description></item>
            /// <item><description>false: disables the resolution.</description></item>
            /// </list>
            /// <para>Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("EnableIpDnsPtrRecord")]
            [Validation(Required=false)]
            public bool? EnableIpDnsPtrRecord { get; set; }

            /// <summary>
            /// <para>The hostname type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Custom: custom hostname.</description></item>
            /// <item><description>IpBased: IP-based hostname.</description></item>
            /// <item><description>InstanceIdBased: instance ID-based hostname.</description></item>
            /// </list>
            /// <para>Default value: Custom.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Custom</para>
            /// </summary>
            [NameInMap("HostnameType")]
            [Validation(Required=false)]
            public string HostnameType { get; set; }

        }

        /// <summary>
        /// <remarks>
        /// <para>This parameter is in invitational preview and is not available.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Recyclable")]
        [Validation(Required=false)]
        public bool? Recyclable { get; set; }

        /// <summary>
        /// <remarks>
        /// <para>This parameter is in invitational preview and is not available.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("RemoteConnectionOptions")]
        [Validation(Required=false)]
        public ModifyInstanceAttributeRequestRemoteConnectionOptions RemoteConnectionOptions { get; set; }
        public class ModifyInstanceAttributeRequestRemoteConnectionOptions : TeaModel {
            /// <summary>
            /// <remarks>
            /// <para>This parameter is in invitational preview and is not available.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>hide</para>
            /// </summary>
            [NameInMap("Password")]
            [Validation(Required=false)]
            public string Password { get; set; }

            /// <summary>
            /// <remarks>
            /// <para>This parameter is in invitational preview and is not available.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>hide</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The IDs of the security groups to which the instance is to be added. Take note of the following items when you use this parameter:</para>
        /// <list type="bullet">
        /// <item><description>The security group IDs in the array must be unique. The length of the array is subject to the quota of security groups to which an instance can be added. For more information, see <a href="~~25412#SecurityGroupQuota1~~">Limits</a>.</description></item>
        /// <item><description>The instance is removed from its current security groups. To retain the current settings, add the IDs of the current security groups to the array.</description></item>
        /// <item><description>You can change the security group type, but the specified security group list cannot contain both basic security groups and advanced security groups.</description></item>
        /// <item><description>The security groups and the instance must belong to the same VPC.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Changes to security groups take effect on the instance shortly, but a slight delay may occur.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sg-bp15ed6xe1yxeycg7o****&quot;]</para>
        /// </summary>
        [NameInMap("SecurityGroupIds")]
        [Validation(Required=false)]
        public List<string> SecurityGroupIds { get; set; }

        /// <summary>
        /// <para>The user data of the instance. Encode the user data in Base64 before passing it in. Take note of the following items when you use this parameter:</para>
        /// <list type="bullet">
        /// <item><description>The instance must meet the limits on user data. For more information, see <a href="https://help.aliyun.com/document_detail/49121.html">Generate instance user data</a>.</description></item>
        /// <item><description>After you restart the instance, the new user data is displayed on the instance but is not executed.</description></item>
        /// </list>
        /// <remarks>
        /// <para>The size of the raw data cannot exceed 32 KB before encoding. Do not pass sensitive information such as passwords and private keys in plaintext. If you must pass sensitive information, encrypt the information, encode it in Base64, and then pass it in. Decrypt the information in the same way within the instance.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ZWNobyBoZWxsbyBlY3Mh</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
