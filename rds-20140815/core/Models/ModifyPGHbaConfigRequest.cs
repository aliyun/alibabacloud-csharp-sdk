// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class ModifyPGHbaConfigRequest : TeaModel {
        /// <summary>
        /// <para>The reserved parameter. No configuration is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The instance ID. You can call the DescribeDBInstances operation to query the instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pgm-bp1lymyn1v3i****</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>The list of AD domain service information.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("HbaItem")]
        [Validation(Required=false)]
        public List<ModifyPGHbaConfigRequestHbaItem> HbaItem { get; set; }
        public class ModifyPGHbaConfigRequestHbaItem : TeaModel {
            /// <summary>
            /// <para>The IP address or CIDR block from which users are allowed to access the database. A value of 0.0.0.0/0 indicates that users are allowed to access the database from all IP addresses.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.0.0.0/0</para>
            /// </summary>
            [NameInMap("Address")]
            [Validation(Required=false)]
            public string Address { get; set; }

            /// <summary>
            /// <para>The name of the database that users are allowed to access. A value of all indicates that users are allowed to access all databases.</para>
            /// <para>If you specify multiple databases, separate them with commas (,).</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>all</para>
            /// </summary>
            [NameInMap("Database")]
            [Validation(Required=false)]
            public string Database { get; set; }

            /// <summary>
            /// <para>The subnet mask. If <b>Address</b> is an IP address, you can use this parameter to specify the subnet mask of the IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Mask")]
            [Validation(Required=false)]
            public string Mask { get; set; }

            /// <summary>
            /// <para>The authentication method. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>trust</b></description></item>
            /// <item><description><b>reject</b></description></item>
            /// <item><description><b>scram-sha-256</b></description></item>
            /// <item><description><b>md5</b></description></item>
            /// <item><description><b>password</b></description></item>
            /// <item><description><b>gss</b></description></item>
            /// <item><description><b>sspi</b></description></item>
            /// <item><description><b>ldap</b></description></item>
            /// <item><description><b>radius</b></description></item>
            /// <item><description><b>cert</b></description></item>
            /// <item><description><b>pam</b></description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ldap</para>
            /// </summary>
            [NameInMap("Method")]
            [Validation(Required=false)]
            public string Method { get; set; }

            /// <summary>
            /// <para>The optional parameters for the authentication method. In this example, LDAP authentication is used and this parameter must be configured. For more information about the parameters, see <a href="https://www.postgresql.org/docs/11/auth-methods.html">Authentication Methods</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ldapserver=192.168.XX.XX ldapbasedn=&quot;CN=Users,DC=pgsqldomain,DC=net&quot; ldapbinddn=&quot;CN=pgadminuser,CN=Users,DC=pgsqldomain,DC=net&quot; ldapbindpasswd=&quot;Test123!&quot; ldapsearchattribute=&quot;sAMAccountName&quot;</para>
            /// </summary>
            [NameInMap("Option")]
            [Validation(Required=false)]
            public string Option { get; set; }

            /// <summary>
            /// <para>The priority of the record. Valid values: 0 to 10000. A value of 0 indicates the highest priority.</para>
            /// <para>This parameter is used to identify each record. When you add a record, the priority cannot be the same as that of an existing record. When you modify or delete a record, the priority must be the same as the PriorityId of the existing record to match the record.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("PriorityId")]
            [Validation(Required=false)]
            public int? PriorityId { get; set; }

            /// <summary>
            /// <para>The connection type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>host</b>: The record authenticates TCP/IP connections, including SSL and non-SSL connections.</description></item>
            /// <item><description><b>hostssl</b>: The record authenticates only TCP/IP connections established over SSL.</description></item>
            /// <item><description><b>hostnossl</b>: The record authenticates only TCP/IP connections established without SSL.<remarks>
            /// <para>If you use the hostssl connection type, you must enable SSL encryption. For more information, see <a href="https://help.aliyun.com/document_detail/229518.html">SSL encryption</a>.</para>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>host</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The users who are allowed to access the database. Enter the usernames of the instance. If you specify multiple users, separate them with commas (,).</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ldapuser</para>
            /// </summary>
            [NameInMap("User")]
            [Validation(Required=false)]
            public string User { get; set; }

        }

        /// <summary>
        /// <para>The configuration type. You can use one of the following methods to modify the Active Directory (AD) domain service information.</para>
        /// <list type="bullet">
        /// <item><description><b>add</b>: Adds one or more records. The PriorityId parameter of the new records cannot be the same as that of existing records.</description></item>
        /// <item><description><b>delete</b>: Deletes one or more records. The records whose <b>PriorityId</b> parameter values match the specified values are deleted from the current configuration.</description></item>
        /// <item><description><b>modify</b>: Modifies one or more records. The records whose <b>PriorityId</b> parameter values match the specified values are modified in the current configuration.</description></item>
        /// <item><description><b>update</b>: Fully updates the configuration. The current configuration is overwritten by the passed configuration.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>add</para>
        /// </summary>
        [NameInMap("OpsType")]
        [Validation(Required=false)]
        public string OpsType { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
