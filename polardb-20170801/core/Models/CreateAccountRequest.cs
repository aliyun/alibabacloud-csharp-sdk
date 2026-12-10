// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class CreateAccountRequest : TeaModel {
        /// <summary>
        /// <para>The description of the account. The description must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>It cannot start with <c>http://</c> or <c>https://</c>.</description></item>
        /// <item><description>It must be 2 to 256 characters in length.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>testdes</para>
        /// </summary>
        [NameInMap("AccountDescription")]
        [Validation(Required=false)]
        public string AccountDescription { get; set; }

        /// <summary>
        /// <para>The account name. The name must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>It must start with a lowercase letter and end with a letter or a digit.</description></item>
        /// <item><description>It can contain only lowercase letters, digits, and underscores (_).</description></item>
        /// <item><description>It must be 2 to 16 characters in length.</description></item>
        /// <item><description>It cannot be a reserved username, such as root or admin.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testacc</para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>The account password. The password must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>It must contain at least three of the following character types: uppercase letters, lowercase letters, digits, and special characters.</description></item>
        /// <item><description>It must be 8 to 32 characters in length.</description></item>
        /// <item><description>Special characters include <c>!@#$%^&amp;*()_+-=</c>.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Test1111</para>
        /// </summary>
        [NameInMap("AccountPassword")]
        [Validation(Required=false)]
        public string AccountPassword { get; set; }

        /// <summary>
        /// <para>The permissions of the account. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><b>ReadWrite</b>: read and write permissions.</description></item>
        /// <item><description><b>ReadOnly</b>: read-only permissions.</description></item>
        /// <item><description><b>DMLOnly</b>: DML-only permissions.</description></item>
        /// <item><description><b>DDLOnly</b>: DDL-only permissions.</description></item>
        /// <item><description><b>ReadIndex</b>: read-only and index permissions.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The AccountPrivilege parameter takes effect only when the DBName parameter is specified.</description></item>
        /// <item><description>If you specify multiple database names for the DBName parameter, you must grant the corresponding permissions to each database. Separate multiple permissions with commas (,), and ensure that the length of the AccountPrivilege string does not exceed 900 characters. For example, to grant read and write permissions to the DB1 database and read-only permissions to the DB2 database, set DBName to DB1,DB2 and AccountPrivilege to ReadWrite,ReadOnly.</description></item>
        /// <item><description>This parameter is supported only for standard accounts of PolarDB for MySQL clusters.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ReadWrite</para>
        /// </summary>
        [NameInMap("AccountPrivilege")]
        [Validation(Required=false)]
        public string AccountPrivilege { get; set; }

        /// <summary>
        /// <para>The account type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Normal</b>: standard account. </description></item>
        /// <item><description><b>Super</b>: privileged account. </description></item>
        /// <item><description><b>DynamoDB</b>: DynamoDB account.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If you leave this parameter empty, a <b>Super</b> account is created by default.</description></item>
        /// <item><description>For a PolarDB for PostgreSQL (Compatible with Oracle) or PolarDB for PostgreSQL cluster, you can create multiple privileged accounts. Privileged accounts have more permissions than standard accounts. For more information about creating database accounts, see <a href="https://help.aliyun.com/document_detail/68508.html">Create a database account</a>.</description></item>
        /// <item><description>For a PolarDB for MySQL cluster, you can create only one privileged account. Privileged accounts have more permissions than standard accounts. For more information about creating database accounts, see <a href="https://help.aliyun.com/document_detail/68508.html">Create a database account</a>.</description></item>
        /// <item><description>A DynamoDB account is a dedicated account created for the DynamoDB compatibility feature of PolarDB for PostgreSQL. For more information, see <a href="https://help.aliyun.com/document_detail/2979941.html">DynamoDB usage guide</a>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Normal</para>
        /// </summary>
        [NameInMap("AccountType")]
        [Validation(Required=false)]
        public string AccountType { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request and prevent duplicate submissions. You can use the client to generate the token, and you must ensure that the token is unique among different requests. The token is case-sensitive and can be up to 64 ASCII characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6000170000591aed949d0f54a343f1a4233c1e7d1c5c******</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The cluster ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pc-**************</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The names of the databases that the account is allowed to access. You can specify multiple database names separated by commas (,).</para>
        /// <remarks>
        /// <para>This parameter is supported only for standard accounts of PolarDB for MySQL clusters.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>testdb</para>
        /// </summary>
        [NameInMap("DBName")]
        [Validation(Required=false)]
        public string DBName { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only a dry run. Valid values: true and false. Default value: false. If you set this parameter to true, the system checks your identity and permissions, and validates the request parameters, cluster parameters, and account parameters. For a standard account, the system also checks whether the account name is available. If the dry run succeeds, the system returns the DryRunOperation error code and does not perform actual resource changes or tasks. If the dry run fails, the system returns a corresponding error code, such as InvalidAccountName.Malformed. For example, if DryRun is set to true and the checks succeed, the system returns Code=DryRunOperation. If the checks fail, the system returns Code=InvalidAccountName.Malformed. A dry run does not cover all quota, dependency, or conflict checks in the actual execution phase. Passing a dry run does not guarantee that the subsequent actual execution will succeed. If you set this parameter to false, the system performs the actual execution.</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The node type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Search: Specify this value when you create an account for a PolarDB Search node.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Search</para>
        /// </summary>
        [NameInMap("NodeType")]
        [Validation(Required=false)]
        public string NodeType { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>Specifies whether to grant permissions on all existing and future databases in the cluster. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>0 or empty</b>: No.</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: Yes.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when the AccountPrivilege parameter is specified.</description></item>
        /// <item><description>If this parameter is set to 1, the permissions specified by AccountPrivilege are granted on all databases.</description></item>
        /// </list>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("PrivForAllDB")]
        [Validation(Required=false)]
        public string PrivForAllDB { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
