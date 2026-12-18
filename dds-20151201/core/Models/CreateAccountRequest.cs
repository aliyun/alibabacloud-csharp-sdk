// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dds20151201.Models
{
    public class CreateAccountRequest : TeaModel {
        /// <summary>
        /// <para>The description of the account.</para>
        /// <list type="bullet">
        /// <item><description>The description cannot start with <c>http://</c> or <c>https://</c> (case-insensitive).</description></item>
        /// <item><description>It must start with a Chinese character or an English letter.</description></item>
        /// <item><description>The description can contain Chinese characters, English letters, underscores (_), hyphens (-), and digits. It must be 2 to 256 characters in length.</description></item>
        /// <item><description>Control characters are not allowed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("AccountDescription")]
        [Validation(Required=false)]
        public string AccountDescription { get; set; }

        /// <summary>
        /// <para>The account name.</para>
        /// <list type="bullet">
        /// <item><description>Regular expression: <c>^[a-z]+[a-z0-9|_]*[a-z0-9]+$</c>. The name must start with a lowercase letter, end with a lowercase letter or a digit, and can contain lowercase letters, digits, and underscores (_). The name must be 2 to 16 characters in length.</description></item>
        /// <item><description>The reserved name <c>root</c> is not allowed (case-insensitive). It is a built-in system account and cannot be recreated.</description></item>
        /// <item><description>The name cannot start with <c>__cloud</c>, which is a reserved prefix for system accounts.</description></item>
        /// <item><description>If the name is invalid, the <c>InvalidAccountName.Malformed</c> error is returned.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>admin1</para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>The account password.</para>
        /// <list type="bullet">
        /// <item><description>The password must be 8 to 32 characters in length. It can contain uppercase letters, lowercase letters, digits, and the following special characters: <c>!@#$%^&amp;*()_+-=</c>.</description></item>
        /// <item><description>The password must contain at least <b>three</b> of the following character types: uppercase letters, lowercase letters, digits, and special characters.</description></item>
        /// <item><description>If the password is invalid, the <c>InvalidAccountPassword.Malformed</c> error is returned.</description></item>
        /// </list>
        /// <remarks>
        /// <para>For information about how to handle special characters, see <a href="https://help.aliyun.com/document_detail/471568.html">What do I do if a connection failure occurs because the account password in the connection string contains special characters?</a></para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test123456!</para>
        /// </summary>
        [NameInMap("AccountPassword")]
        [Validation(Required=false)]
        public string AccountPassword { get; set; }

        /// <summary>
        /// <para>The account type.<br>Valid values:<br>- <c>normal</c>: replica set account. For a replica set instance, any value specified is processed as <c>normal</c>.<br>- <c>cs</c>: ConfigServer account of a sharded cluster instance.<br>- <c>db</c>: Shard direct connection account of a sharded cluster instance. For a sharded cluster instance, any value other than <c>cs</c> is processed as <c>db</c>.<br>Default value: <c>db</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>db</para>
        /// </summary>
        [NameInMap("CharacterType")]
        [Validation(Required=false)]
        public string CharacterType { get; set; }

        /// <summary>
        /// <para>The instance ID. For a sharded cluster instance, specify the ID of the sharded cluster. Account operations are performed from the perspective of the ConfigServer.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dds-uf6e9433e955xxxx</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>The database to which the account belongs (authentication database).<br>
        /// Default value: <c>admin</c>.<br>Rules: If this parameter is left empty, the request is allowed and the downstream system processes it as <c>admin</c>. If this parameter is specified, it must be 1 to 63 characters in length and cannot contain <c>/</c>, <c>\</c>, <c>.</c>, spaces, <c>&quot;</c>, or <c>$</c>. The value cannot be <c>local</c>. If the value is invalid, the <c>InvalidParameter</c> error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>admin</para>
        /// </summary>
        [NameInMap("DBName")]
        [Validation(Required=false)]
        public string DBName { get; set; }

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

        /// <summary>
        /// <para>The list of authorization roles for the account. <b>Required for replica set and ConfigServer (cs) accounts</b>. <b>Must not be specified for Shard direct connection (db) accounts of sharded cluster instances</b>.</para>
        /// <list type="bullet">
        /// <item><description><b>Globally prohibited roles</b> (returns <c>InvalidRoles.NotAllowed</c>): <c>root</c>, <c>clusterAdmin</c>, <c>hostManager</c>, <c>clusterManager</c>, <c>__system</c>, <c>__queryableBackup</c>, and <c>restore</c>.</description></item>
        /// <item><description><b>Roles that can be authorized to any database (including admin)</b>: <c>read</c>, <c>userAdmin</c>, and <c>enableSharding</c>.</description></item>
        /// <item><description><b>Roles that can only be authorized to non-admin databases</b> (returns <c>InvalidRoles.InvalidDB</c> if authorized to the admin database): <c>readWrite</c>, <c>dbAdmin</c>, and <c>dbOwner</c>.</description></item>
        /// <item><description><b>Roles that can only be authorized to the admin database</b>: <c>readAnyDatabase</c>, <c>readWriteAnyDatabase</c>, <c>userAdminAnyDatabase</c>, <c>dbAdminAnyDatabase</c>, <c>clusterMonitor</c>, <c>backup</c>, and <c>alibabaCloudAdmin</c>. The <c>alibabaCloudAdmin</c> role is supported only for instances with kernel version 4.4 or later. For earlier versions, the <c>InvalidRoles.NotAllowed</c> error is returned.</description></item>
        /// <item><description><b>Custom roles</b>: Roles other than the preceding ones are considered custom roles. They must already exist in the instance (you can call the DescribeAccountRoles operation to query them). Otherwise, the <c>InvalidRoles.NotFound</c> error is returned. The <c>Roles.N.DBName</c> parameter must be set to the database where the role is defined. Otherwise, the <c>InvalidRoles.DBNotMatch</c> error is returned.</description></item>
        /// <item><description>If the <c>Roles</c> parameter is missing entirely, the <c>MissingRoles</c> error is returned. If <c>Roles.N.Role</c> and <c>Roles.N.DBName</c> are not specified in pairs, the <c>InvalidRoles.Malformed</c> error is returned. If the <c>Roles</c> parameter is specified for a Shard direct connection (db) account of a sharded cluster instance, the <c>InvalidRoles.NotSupported</c> error is returned.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Roles")]
        [Validation(Required=false)]
        public List<CreateAccountRequestRoles> Roles { get; set; }
        public class CreateAccountRequestRoles : TeaModel {
            /// <summary>
            /// <para>The database to which the account belongs (authentication database).<br>
            /// Default value: <c>admin</c>.<br>Rules: If this parameter is left empty, the request is allowed and the downstream system processes it as <c>admin</c>. If this parameter is specified, it must be 1 to 63 characters in length and cannot contain <c>/</c>, <c>\</c>, <c>.</c>, spaces, <c>&quot;</c>, or <c>$</c>. The value cannot be <c>local</c>. If the value is invalid, the <c>InvalidParameter</c> error is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>admin</para>
            /// </summary>
            [NameInMap("DBName")]
            [Validation(Required=false)]
            public string DBName { get; set; }

            /// <summary>
            /// <para>The role name. It can be a built-in role or a custom role created on the instance. For information about the value rules, see <a href="https://www.alibabacloud.com/help/en/mongodb/manage-database-accounts-through-the-console">Roles parameter description</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>read</para>
            /// </summary>
            [NameInMap("Role")]
            [Validation(Required=false)]
            public string Role { get; set; }

        }

    }

}
