// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class StartTerminalSessionRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the token, but you must ensure that it is unique among different requests. The <b>ClientToken</b> parameter can contain only ASCII characters and cannot exceed 64 characters in length. For more information, see <a href="https://help.aliyun.com/document_detail/25693.html">Ensure idempotence</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426655440000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The command to execute after the session is initiated. The command cannot exceed 512 characters in length.</para>
        /// <remarks>
        /// <para>If you specify <c>CommandLine</c>, you cannot specify <c>PortNumber</c> or <c>TargetServer</c>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ssh <a href="mailto:root@192.168.0.246">root@192.168.0.246</a></para>
        /// </summary>
        [NameInMap("CommandLine")]
        [Validation(Required=false)]
        public string CommandLine { get; set; }

        /// <summary>
        /// <para>The network type of the WebSocket URL required for a remote connection to the instance.</para>
        /// <list type="bullet">
        /// <item><description>Internet: the Internet (default).</description></item>
        /// <item><description>Intranet: the internal network.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Intranet</para>
        /// </summary>
        [NameInMap("ConnectionType")]
        [Validation(Required=false)]
        public string ConnectionType { get; set; }

        /// <summary>
        /// <para>The session encryption configurations.</para>
        /// </summary>
        [NameInMap("EncryptionOptions")]
        [Validation(Required=false)]
        public StartTerminalSessionRequestEncryptionOptions EncryptionOptions { get; set; }
        public class StartTerminalSessionRequestEncryptionOptions : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable end-to-end encryption for the session connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The KMS key ID.
            /// Precautions:</para>
            /// <list type="bullet">
            /// <item><description>Only KMS symmetric keys are supported.</description></item>
            /// <item><description>You can specify this parameter only when the encryption mode is set to Kms.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0e478b7a-4262-4802-b8cb-00d3fb40****</para>
            /// </summary>
            [NameInMap("KMSKeyId")]
            [Validation(Required=false)]
            public string KMSKeyId { get; set; }

            /// <summary>
            /// <para>The encryption pattern. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Auto: uses automatically negotiated secret key encryption for the session.</description></item>
            /// <item><description>Kms: uses KMS secret key encryption for the session.</description></item>
            /// <item><description>Default value: Auto.</description></item>
            /// </list>
            /// <para>Precautions:</para>
            /// <list type="bullet">
            /// <item><description>You can specify this parameter only when session encryption is enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Auto</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

        }

        /// <summary>
        /// <para>The instance IDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public List<string> InstanceId { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The name of the user password when you use Session Manager on a Windows instance. The name cannot exceed 255 characters in length.
        /// If you want to use Session Manager on a Windows instance as a user other than the default user (System), you must specify both Username and this parameter. To reduce the risk of password leakage, you must store the plaintext password in the parameter repository of the operations management system and specify only the password name here. For more information, see <a href="https://help.aliyun.com/document_detail/186828.html">Encrypted parameters</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>axtSecretPassword</para>
        /// </summary>
        [NameInMap("PasswordName")]
        [Validation(Required=false)]
        public string PasswordName { get; set; }

        /// <summary>
        /// <para>The port number of the ECS instance for port forwarding. If you specify this parameter, the Cloud Assistant agent forwards data to the specified port. For example, SSH uses port 22.</para>
        /// <para>This parameter is empty by default, which indicates that the port number for port forwarding is not specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22</para>
        /// </summary>
        [NameInMap("PortNumber")]
        [Validation(Required=false)]
        public int? PortNumber { get; set; }

        /// <summary>
        /// <para>The region ID of the instance. You can call <a href="https://help.aliyun.com/document_detail/25609.html">DescribeRegions</a> to query the most recent region list.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The destination service address in the VPC to access through the instance.</para>
        /// <remarks>
        /// <para>If this parameter is not empty, <c>PortNumber</c> specifies the port number of the destination service in the VPC to access through the managed instance.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.0.246</para>
        /// </summary>
        [NameInMap("TargetServer")]
        [Validation(Required=false)]
        public string TargetServer { get; set; }

        /// <summary>
        /// <para>The username for the connection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testUser</para>
        /// </summary>
        [NameInMap("Username")]
        [Validation(Required=false)]
        public string Username { get; set; }

    }

}
