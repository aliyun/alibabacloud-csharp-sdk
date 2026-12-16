// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alikafka20190916.Models
{
    public class StartInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The initial configuration of the ApsaraMQ for Kafka MSMQ instance for the deployment. The configuration information must be a valid JSON character string. If you do not specify this parameter, it is left empty by default.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Confluent instances do not support specifying the Config parameter during deployment.</description></item>
        /// <item><description>The enable.acl configuration is not supported for instance versions earlier than 2.2.0. Only Professional Edition and Serverless instances support enabling access control lists (ACLs).</description></item>
        /// </list>
        /// </remarks>
        /// <para>The <b>Config</b> parameter currently supports the following parameter settings for reserved instances:</para>
        /// <list type="bullet">
        /// <item><description><b>enable.vpc_sasl_ssl</b></description></item>
        /// <item><description><b>enable.acl</b></description></item>
        /// <item><description><b>kafka.log.retention.hours</b></description></item>
        /// <item><description><b>kafka.message.max.bytes</b></description></item>
        /// <item><description><b>kafka.offsets.retention.minutes</b></description></item>
        /// </list>
        /// <para>The <b>Config</b> parameter currently supports the following parameter settings for serverless instances:</para>
        /// <list type="bullet">
        /// <item><description><b>enable.vpc_sasl_ssl</b></description></item>
        /// <item><description><b>enable.acl</b></description></item>
        /// <item><description><b>log.retention.hours</b></description></item>
        /// <item><description><b>offsets.retention.minutes</b></description></item>
        /// <item><description><b>message.max.bytes</b></description></item>
        /// <item><description><b>auto.create.topics.enable</b></description></item>
        /// <item><description><b>num.partitions</b></description></item>
        /// </list>
        /// <para>&lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/apsaramq-for-kafka/cloud-message-queue-for-kafka/developer-reference/api-alikafka-2019-09-16-updateinstanceconfig">For the metric description, see</a></para>
        /// <para>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/apsaramq-for-kafka/cloud-message-queue-for-kafka/developer-reference/api-alikafka-2019-09-16-updateinstanceconfig?spm=a2c63.p38356.0.i1">For the metric description, see</a></para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;kafka.log.retention.hours&quot;:&quot;33&quot;}</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string Config { get; set; }

        /// <summary>
        /// <para>Specifies whether to deploy the instance across active zones. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: Deployment across active zones is required.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: Deployment across active zones is not required.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("CrossZone")]
        [Validation(Required=false)]
        public bool? CrossZone { get; set; }

        /// <summary>
        /// <para>The deployment mode. This parameter is required for reserved instances and optional for serverless instances and Confluent instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>vpc</b>: VPC-connected instance</para>
        /// </description></item>
        /// <item><description><para><b>eip</b>: Internet- and VPC-connected instance</para>
        /// </description></item>
        /// </list>
        /// <para>The deployment mode of the instance must match its type. For a VPC-connected instance, set this parameter to <b>vpc</b>. For an Internet- and VPC-connected instance, set this parameter to <b>eip</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc</para>
        /// </summary>
        [NameInMap("DeployModule")]
        [Validation(Required=false)]
        public string DeployModule { get; set; }

        /// <summary>
        /// <para>The ID of the instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alikafka_post-cn-v0h1fgs2****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>Specifies whether the instance supports elastic IP addresses (EIPs). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: The instance is an Internet- and VPC-connected instance.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: The instance is a VPC-connected instance.</para>
        /// </description></item>
        /// </list>
        /// <para>The value of this parameter must match the instance type. For example, if the instance is a VPC-connected instance, you must set this parameter to <b>false</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsEipInner")]
        [Validation(Required=false)]
        public bool? IsEipInner { get; set; }

        /// <summary>
        /// <para>Specifies whether to forcibly deploy the instance in the selected zones.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsForceSelectedZones")]
        [Validation(Required=false)]
        public bool? IsForceSelectedZones { get; set; }

        /// <summary>
        /// <para>Specifies whether to set a new username and password. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: Sets a new username and password.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: Does not set a new username and password.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is supported only for Internet- and VPC-connected instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsSetUserAndPassword")]
        [Validation(Required=false)]
        public bool? IsSetUserAndPassword { get; set; }

        /// <summary>
        /// <para>The ID of the key used for cloud disk encryption in the same region. You can view the key ID in the <a href="https://kms.console.aliyun.com/?spm=a2c4g.11186623.2.5.336745b8hfiU21">Key Management Service (KMS) console</a> or create a new key. For more information, see <a href="https://help.aliyun.com/document_detail/181610.html">Manage keys</a>.</para>
        /// <para>Specifying this parameter enables instance encryption, which cannot be shutdown after it is enabled. When you invoke this operation, the system checks whether the service-linked associate role AliyunServiceRoleForAlikafkaInstanceEncryption is created. If not, the system performs automatic creation of the service-linked associate role. For more information, see <a href="https://help.aliyun.com/document_detail/190460.html">Service-linked roles</a>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Serverless instances do not support specifying the KMSKeyId parameter during deployment.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0d24xxxx-da7b-4786-b981-9a164dxxxxxx</para>
        /// </summary>
        [NameInMap("KMSKeyId")]
        [Validation(Required=false)]
        public string KMSKeyId { get; set; }

        /// <summary>
        /// <para>The name of the instance.</para>
        /// <para>This parameter is not supported for serverless instances and Confluent instances.</para>
        /// <remarks>
        /// <para>If you specify this parameter, make sure that the name is unique within the region.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>newInstanceName</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The alert contact.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Mr. Wang</para>
        /// </summary>
        [NameInMap("Notifier")]
        [Validation(Required=false)]
        public string Notifier { get; set; }

        /// <summary>
        /// <para>The password.</para>
        /// <list type="bullet">
        /// <item><description><para>For reserved instances and serverless instances, this parameter is supported only for Internet- and VPC-connected instances.</para>
        /// </description></item>
        /// <item><description><para>For Confluent instances, this parameter is required. The password must be 8 to 32 characters in length and contain at least three of the following character types: uppercase letters, lowercase letters, digits, and special characters. The supported special characters are !@#$%^&amp;*()_+-=.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>password</para>
        /// </summary>
        [NameInMap("Password")]
        [Validation(Required=false)]
        public string Password { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The security group of the instance.</para>
        /// <para>If you do not specify this parameter, the ApsaraMQ for Kafka message queue (MSMQ) automatically configures a security group for your instance. If you want to specify this parameter, you must first create a security group for the instance. For more information, see <a href="https://help.aliyun.com/document_detail/25468.html">Create a security group</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bp13wfx7kz9pko****</para>
        /// </summary>
        [NameInMap("SecurityGroup")]
        [Validation(Required=false)]
        public string SecurityGroup { get; set; }

        /// <summary>
        /// <para>The two-dimensional array of candidate primary zones and secondary zones for deployment. Custom codes (<c>zone{zone}</c>) and standard codes (<c>cn-RegionID-{zone}</c>) are supported.</para>
        /// <list type="bullet">
        /// <item><description><para>If you want cross-zone deployment (isCrossZone=true) and the candidate primary zones are active zone H or active zone F, and the candidate secondary zone is active zone K, you can pass <c>[[\&quot;zoneh\&quot;,\&quot;zonef\&quot;],[\&quot;zonek\&quot;]]</c> as the parameter by using custom codes in the Settings.</para>
        /// <remarks>
        /// <para>If you specify multiple active zones for the primary or secondary zone, the system randomly selects one zone from the specified zones without priority. For example, if you pass <c>[[\&quot;zoneh\&quot;,\&quot;zonef\&quot;],[\&quot;zonek\&quot;]]</c>, the final primary zone is active zone H or active zone F, and the secondary zone is active zone K.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description><para>If you do not want cross-zone deployment (isCrossZone=false) and want to deploy the instance in active zone K, you can pass <c>[[\&quot;zonek\&quot;],[]]</c> as the parameter by using custom codes. Note that you must still pass two arrays, and the second array for the candidate secondary zones is left empty as <c>[]</c>.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>Relationship between the SelectedZones and VSwitchIds parameters for reserved instances</para>
        /// <list type="bullet">
        /// <item><description>If you only configure Settings for VSwitchIds and do not specify SelectedZones, the system preferentially selects the zones corresponding to the vSwitches specified by VSwitchIds.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[[&quot;zonel&quot;],[&quot;zonek&quot;]]</para>
        /// </summary>
        [NameInMap("SelectedZones")]
        [Validation(Required=false)]
        public string SelectedZones { get; set; }

        /// <summary>
        /// <para>The version of the ApsaraMQ for Kafka MSMQ message service to be deployed.</para>
        /// <list type="bullet">
        /// <item><description><para>For reserved instances, valid values are 2.2.0 and 2.6.2.</para>
        /// </description></item>
        /// <item><description><para>For serverless instances, the valid value is 3.3.1.</para>
        /// </description></item>
        /// <item><description><para>For Confluent instances, the valid value is 7.4.0.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value:</para>
        /// <list type="bullet">
        /// <item><description><para>Reserved instance edition: 2.2.0</para>
        /// </description></item>
        /// <item><description><para>Serverless instance edition: 3.3.1</para>
        /// </description></item>
        /// <item><description><para>Confluent instance edition: 7.4.0</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Reserved Instance Series: 2.2.0
        /// Serverless Instance Series: 3.3.1
        /// Confluent Series: 7.4.0</para>
        /// </summary>
        [NameInMap("ServiceVersion")]
        [Validation(Required=false)]
        public string ServiceVersion { get; set; }

        /// <summary>
        /// <para>The mobile phone number of the alert contact.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1581234****</para>
        /// </summary>
        [NameInMap("UserPhoneNum")]
        [Validation(Required=false)]
        public string UserPhoneNum { get; set; }

        /// <summary>
        /// <para>The username.</para>
        /// <list type="bullet">
        /// <item><description><para>For reserved instances and serverless instances, this parameter is supported only for Internet- and VPC-connected instances.</para>
        /// </description></item>
        /// <item><description><para>For Confluent instances, you can only specify root or leave this parameter empty.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: username for reserved instances and serverless instances, and root for Confluent instances.</para>
        /// 
        /// <b>Example:</b>
        /// <para>username</para>
        /// </summary>
        [NameInMap("Username")]
        [Validation(Required=false)]
        public string Username { get; set; }

        /// <summary>
        /// <para>The ID of the vSwitch in which the instance is deployed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1j3sg5979fstnpl****</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <para>The list of vSwitch IDs for the instance deployment. This parameter is required for reserved instances and serverless instances. Confluent instances support this parameter. You must specify at least one of VSwitchIds and VSwitchId. If both are specified, VSwitchIds takes precedence.</para>
        /// </summary>
        [NameInMap("VSwitchIds")]
        [Validation(Required=false)]
        public List<string> VSwitchIds { get; set; }

        /// <summary>
        /// <para>The ID of the VPC in which the instance is deployed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1r4eg3yrxmygv****</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

        /// <summary>
        /// <para>The ID of the zone in which the instance is deployed.</para>
        /// <list type="bullet">
        /// <item><description><para>The value must be the zone ID of the vSwitch.</para>
        /// </description></item>
        /// <item><description><para>The format can be zoneX or RegionId-X. For example, you can set this parameter to zonea or cn-hangzhou-k.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If the specified zone does not have sufficient resources, the instance may be deployed in another zone.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-k</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

    }

}
