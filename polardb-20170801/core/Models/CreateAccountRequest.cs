// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class CreateAccountRequest : TeaModel {
        /// <summary>
        /// <para>The description of the account. It must meet the following requirements:</para>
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
        /// <para>The account name. It must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>It must start with a lowercase letter and end with a letter or a digit.</description></item>
        /// <item><description>It can contain lowercase letters, digits, and underscores (_).</description></item>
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
        /// <para>The account password. It must meet the following requirements:</para>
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
        /// <item><description><b>ReadWrite</b>: read and write.</description></item>
        /// <item><description><b>ReadOnly</b>: read-only.</description></item>
        /// <item><description><b>DMLOnly</b>: DML-only.</description></item>
        /// <item><description><b>DDLOnly</b>: DDL-only.</description></item>
        /// <item><description><b>ReadIndex</b>: read-only and index.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when the <c>DBName</c> parameter is specified.</description></item>
        /// <item><description>If you specify multiple database names for the <c>DBName</c> parameter, you must grant the corresponding permissions to each database. Separate multiple permissions with commas (,), and ensure that the length of the <c>AccountPrivilege</c> string does not exceed 900 characters. For example, to grant read and write permissions on DB1 and read-only permissions on DB2, set <c>DBName</c> to <c>DB1,DB2</c> and <c>AccountPrivilege</c> to <c>ReadWrite,ReadOnly</c>.</description></item>
        /// <item><description>This parameter can be configured only for standard accounts in PolarDB for MySQL clusters.</description></item>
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
        /// <item><description>If this parameter is left empty, a <b>Super</b> account is created by default.</description></item>
        /// <item><description>For PolarDB for PostgreSQL (Compatible with Oracle) or PolarDB for PostgreSQL clusters, you can create multiple privileged accounts per cluster. Privileged accounts have more permissions than standard accounts. For more information, see <a href="https://help.aliyun.com/document_detail/68508.html">Create a database account</a>.</description></item>
        /// <item><description>For PolarDB for MySQL clusters, you can create only one privileged account per cluster. Privileged accounts have more permissions than standard accounts. For more information, see <a href="https://help.aliyun.com/document_detail/68508.html">Create a database account</a>.</description></item>
        /// <item><description>A DynamoDB account is a dedicated account created for the DynamoDB compatibility feature of PolarDB for PostgreSQL. For more information, see <a href="https://help.aliyun.com/document_detail/2979941.html">DynamoDB usage notes</a>.</description></item>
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
        /// <para>The client token that is used to ensure the idempotence of the request and prevent duplicate submissions. You can generate the token on the client side. The token must be unique across different requests and is case-sensitive. It can be up to 64 ASCII characters in length.</para>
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
        /// <para>The names of the databases that the account is authorized to access. You can specify multiple database names separated by commas (,).</para>
        /// <remarks>
        /// <para>This parameter is supported only for standard accounts in PolarDB for MySQL clusters.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>testdb</para>
        /// </summary>
        [NameInMap("DBName")]
        [Validation(Required=false)]
        public string DBName { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run. true: performs only a dry run without making actual changes. If the dry run succeeds, DryRunOperation is returned. If the dry run fails, the corresponding error code is returned. false (default): performs the actual operation.</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The node type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Search: required when creating an account for a PolarDB Search node.</description></item>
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
        /// <item><description><para><b>0 or empty</b>: Do not grant permissions.</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: Grant permissions.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when the <c>AccountPrivilege</c> parameter is specified.</description></item>
        /// <item><description>If this parameter is set to <c>1</c>, the permissions specified by <c>AccountPrivilege</c> are granted to all databases.</description></item>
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
