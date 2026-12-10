// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class ModifyDBClusterAccessWhitelistRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the token, but you must make sure that the token is unique among different requests. The token can contain only ASCII characters and cannot exceed 64 characters in length. The token is case-sensitive.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426655440000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The attribute of the IP address whitelist group. If you set this parameter to <b>hidden</b>, the group is not visible in the console.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You cannot hide an IP address whitelist group that is already visible in the console.</description></item>
        /// <item><description>This parameter is supported only when <b>WhiteListType</b> is set to <b>IP</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>hidden</para>
        /// </summary>
        [NameInMap("DBClusterIPArrayAttribute")]
        [Validation(Required=false)]
        public string DBClusterIPArrayAttribute { get; set; }

        /// <summary>
        /// <para>The name of the IP address whitelist group. The name must be 2 to 120 characters in length and can contain lowercase letters and digits. It must start with a letter and end with a letter or a digit.</para>
        /// <list type="bullet">
        /// <item><description>If the specified whitelist group does not exist, the system creates the group.</description></item>
        /// <item><description>If the specified whitelist group already exists, the system modifies the group.</description></item>
        /// <item><description>If this parameter is not specified, the system modifies the default group.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>A cluster supports a maximum of 50 IP address whitelist groups.</description></item>
        /// <item><description>This parameter is supported only when <b>WhiteListType</b> is set to <b>IP</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("DBClusterIPArrayName")]
        [Validation(Required=false)]
        public string DBClusterIPArrayName { get; set; }

        /// <summary>
        /// <para>The cluster ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pc-*************</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only a dry run. Valid values: true and false. Default value: false. If you set this parameter to true, the system checks your identity and permissions, and validates the request parameters, destination cluster, and whitelist type. If the dry run succeeds, the system returns the DryRunOperation error code and does not perform actual resource changes or tasks. If the dry run fails, the system returns a corresponding error code, such as InvalidSecurityIPList.Format. For example, if DryRun is set to true and the checks succeed, the system returns Code=DryRunOperation. If the checks fail, the system returns Code=InvalidSecurityIPList.Format. A dry run does not cover all quota, dependency, or conflict checks in the actual execution phase. Passing a dry run does not guarantee that the subsequent actual execution will succeed. If you set this parameter to false, the system performs the actual execution.</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The modification mode of the IP address whitelist. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Cover</b>: overwrites the original IP address whitelist (default value).</description></item>
        /// <item><description><b>Append</b>: appends IP addresses to the whitelist.</description></item>
        /// <item><description><b>Delete</b>: deletes IP addresses from the whitelist.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is supported only when <b>WhiteListType</b> is set to <b>IP</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Cover</para>
        /// </summary>
        [NameInMap("ModifyMode")]
        [Validation(Required=false)]
        public string ModifyMode { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The file system instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pfs-xxx</para>
        /// </summary>
        [NameInMap("PfsInstanceId")]
        [Validation(Required=false)]
        public string PfsInstanceId { get; set; }

        /// <summary>
        /// <para>The unique identifier of the project.</para>
        /// 
        /// <b>Example:</b>
        /// <para>proj-xxxxxxxxxxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The IDs of the security groups. Separate multiple security group IDs with commas (,).</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>A cluster supports a maximum of three security groups.</description></item>
        /// <item><description>This parameter is supported only when <b>WhiteListType</b> is set to <b>SecurityGroup</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>sg-*********</para>
        /// </summary>
        [NameInMap("SecurityGroupIds")]
        [Validation(Required=false)]
        public string SecurityGroupIds { get; set; }

        /// <summary>
        /// <para>The IP addresses or CIDR blocks in the IP address whitelist group. A maximum of 1,000 IP addresses or CIDR blocks can be added across all IP address whitelist groups. Separate multiple IP addresses or CIDR blocks with commas (,). The following formats are supported: </para>
        /// <list type="bullet">
        /// <item><description>IP address format, such as 10.23.12.24.</description></item>
        /// <item><description>CIDR format, such as 10.23.12.24/24. 24 indicates the length of the prefix in the CIDR block. The prefix length ranges from 1 to 32.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is supported only when <b>WhiteListType</b> is set to <b>IP</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>10.23.12.24</para>
        /// </summary>
        [NameInMap("SecurityIps")]
        [Validation(Required=false)]
        public string SecurityIps { get; set; }

        /// <summary>
        /// <para>The whitelist type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>IP</b>: IP address whitelist group.</description></item>
        /// <item><description><b>SecurityGroup</b>: security group.</description></item>
        /// <item><description><b>ProjectIP</b>: ProjectIP whitelist group.</description></item>
        /// </list>
        /// <para>Default value: <b>IP</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IP</para>
        /// </summary>
        [NameInMap("WhiteListType")]
        [Validation(Required=false)]
        public string WhiteListType { get; set; }

    }

}
