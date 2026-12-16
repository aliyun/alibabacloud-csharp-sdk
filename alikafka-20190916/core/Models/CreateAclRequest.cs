// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alikafka20190916.Models
{
    public class CreateAclRequest : TeaModel {
        /// <summary>
        /// <para>The operation type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Write</b>: write</para>
        /// </description></item>
        /// <item><description><para><b>Read</b>: read</para>
        /// </description></item>
        /// <item><description><para><b>Describe</b>: read a transactional ID</para>
        /// </description></item>
        /// <item><description><para><b>IdempotentWrite</b>: perform an idempotent write to a cluster</para>
        /// </description></item>
        /// <item><description><para><b>IDEMPOTENT_WRITE</b>: perform an idempotent write to a cluster. Available only for serverless instances.</para>
        /// </description></item>
        /// <item><description><para><b>DESCRIBE_CONFIGS</b>: query configurations. Available only for serverless instances.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Read</para>
        /// </summary>
        [NameInMap("AclOperationType")]
        [Validation(Required=false)]
        public string AclOperationType { get; set; }

        /// <summary>
        /// <para>The operation types for batch authorization. Separate multiple operations with commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Write</b>: write</para>
        /// </description></item>
        /// <item><description><para><b>Read</b>: read</para>
        /// </description></item>
        /// <item><description><para><b>Describe</b>: read a transactional ID</para>
        /// </description></item>
        /// <item><description><para><b>IdempotentWrite</b>: perform an idempotent write to a cluster</para>
        /// </description></item>
        /// <item><description><para><b>IDEMPOTENT_WRITE</b>: perform an idempotent write to a cluster. Available only for serverless instances.</para>
        /// </description></item>
        /// <item><description><para><b>DESCRIBE_CONFIGS</b>: query configurations. Available only for serverless instances.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is supported only for serverless instances.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Write,Read</para>
        /// </summary>
        [NameInMap("AclOperationTypes")]
        [Validation(Required=false)]
        public string AclOperationTypes { get; set; }

        /// <summary>
        /// <para>The authorization method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>DENY</b>: deny.</para>
        /// </description></item>
        /// <item><description><para><b>ALLOW</b>: allow.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is supported only for serverless instances.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>DENY</para>
        /// </summary>
        [NameInMap("AclPermissionType")]
        [Validation(Required=false)]
        public string AclPermissionType { get; set; }

        /// <summary>
        /// <para>The resource name.</para>
        /// <list type="bullet">
        /// <item><description><para>The name of the resource. It can be a topic name, a group ID, a cluster name, or a transactional ID.</para>
        /// </description></item>
        /// <item><description><para>You can use an asterisk (*) to specify all resources of this type.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can query the authorized resources by using an asterisk (*) only after you grant permissions to all resources.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>X****</para>
        /// </summary>
        [NameInMap("AclResourceName")]
        [Validation(Required=false)]
        public string AclResourceName { get; set; }

        /// <summary>
        /// <para>The matching mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>LITERAL</b>: exact match</para>
        /// </description></item>
        /// <item><description><para><b>PREFIXED</b>: prefix match</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>LITERAL</para>
        /// </summary>
        [NameInMap("AclResourcePatternType")]
        [Validation(Required=false)]
        public string AclResourcePatternType { get; set; }

        /// <summary>
        /// <para>The resource type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Topic</b>: topic</para>
        /// </description></item>
        /// <item><description><para><b>Group</b>: consumer group</para>
        /// </description></item>
        /// <item><description><para><b>Cluster</b>: instance</para>
        /// </description></item>
        /// <item><description><para><b>TransactionalId</b>: transactional ID</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Group</para>
        /// </summary>
        [NameInMap("AclResourceType")]
        [Validation(Required=false)]
        public string AclResourceType { get; set; }

        /// <summary>
        /// <para>The source IP address.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Only specific IP addresses or an asterisk (*) (which allows all IP addresses) are supported. CIDR blocks are not supported.</description></item>
        /// <item><description>This parameter is supported only for serverless instances.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <list type="bullet">
        /// <item><description></description></item>
        /// </list>
        /// </summary>
        [NameInMap("Host")]
        [Validation(Required=false)]
        public string Host { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alikafka_pre-cn-v0h1cng0****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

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
        /// <para>The username.</para>
        /// <list type="bullet">
        /// <item><description>Before calling this API, you must create a SASL user by calling CreateSaslUser. You can query existing users by calling DescribeSaslUsers.</description></item>
        /// <item><description>You can use an asterisk (*) to specify all usernames.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You can query the authorized users by using an asterisk (*) only after you grant permissions to all users.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test***</para>
        /// </summary>
        [NameInMap("Username")]
        [Validation(Required=false)]
        public string Username { get; set; }

    }

}
