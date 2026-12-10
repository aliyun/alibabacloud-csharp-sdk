// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class CreateDatabaseRequest : TeaModel {
        /// <summary>
        /// <para>The name of the account that is authorized to access the database. You can call the <a href="https://help.aliyun.com/document_detail/98107.html">DescribeAccounts</a> operation to query account information.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Only standard accounts are supported. A privileged account has all permissions on the database by default and does not require authorization.</description></item>
        /// <item><description>This parameter is required if the cluster is a PolarDB for PostgreSQL (Compatible with Oracle) or PolarDB for PostgreSQL cluster. This parameter is optional if the cluster is a PolarDB for MySQL cluster.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>testacc</para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>The permissions of the account. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ReadWrite</b>: read and write. </description></item>
        /// <item><description><b>ReadOnly</b>: read-only. </description></item>
        /// <item><description><b>DMLOnly</b>: DML-only. </description></item>
        /// <item><description><b>DDLOnly</b>: DDL-only.  </description></item>
        /// <item><description><b>ReadIndex</b>: read-only and index.</description></item>
        /// </list>
        /// <para>If you do not specify this parameter, the default value is <b>ReadWrite</b>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter takes effect only when <b>AccountName</b> is not empty.</description></item>
        /// <item><description>This parameter is optional for PolarDB for PostgreSQL (Compatible with Oracle), PolarDB for PostgreSQL, and PolarDB for MySQL clusters. If <b>AccountName</b> is specified, the account becomes the owner of the created database.</description></item>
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
        /// <para>The character set. For information about the valid values of the character set, see <a href="https://help.aliyun.com/document_detail/99716.html">Character sets</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>utf8</para>
        /// </summary>
        [NameInMap("CharacterSetName")]
        [Validation(Required=false)]
        public string CharacterSetName { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the token, but you must make sure that the token is unique among different requests. The token can contain only ASCII characters and is case-sensitive. It can be up to 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426655440000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The locale settings used to specify the collation of the new database.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The locale must be compatible with the character set specified by the <b>CharacterSetName</b> parameter.</description></item>
        /// <item><description>This parameter is required if the cluster is a PolarDB for PostgreSQL (Compatible with Oracle) or PolarDB for PostgreSQL cluster. This parameter is optional if the cluster is a PolarDB for MySQL cluster.
        /// To view the valid values of this parameter, log on to the PolarDB console, go to the <b>Databases</b> tab on the <b>Configuration and Management</b> page, and click <b>Create Database</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>C</para>
        /// </summary>
        [NameInMap("Collate")]
        [Validation(Required=false)]
        public string Collate { get; set; }

        /// <summary>
        /// <para>The locale settings used to specify the character classification of the database.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The locale must be compatible with the character set specified by the <b>CharacterSetName</b> parameter.</description></item>
        /// <item><description>The value must be the same as the value of <b>Collate</b>.</description></item>
        /// <item><description>This parameter is required if the cluster is a PolarDB for PostgreSQL (Compatible with Oracle) or PolarDB for PostgreSQL cluster. This parameter is optional if the cluster is a PolarDB for MySQL cluster.
        /// To view the valid values of this parameter, log on to the PolarDB console, go to the <b>Databases</b> tab on the <b>Configuration and Management</b> page, and click <b>Create Database</b>.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>C</para>
        /// </summary>
        [NameInMap("Ctype")]
        [Validation(Required=false)]
        public string Ctype { get; set; }

        /// <summary>
        /// <para>The ID of the cluster.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pc-**************</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The description of the database. The description must meet the following requirements: </para>
        /// <list type="bullet">
        /// <item><description>It cannot start with <c>http://</c> or <c>https://</c>. </description></item>
        /// <item><description>It must be 2 to 256 characters in length.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required if the cluster is a PolarDB for PostgreSQL (Compatible with Oracle) or PolarDB for PostgreSQL cluster. This parameter is optional if the cluster is a PolarDB for MySQL cluster.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>testdesc</para>
        /// </summary>
        [NameInMap("DBDescription")]
        [Validation(Required=false)]
        public string DBDescription { get; set; }

        /// <summary>
        /// <para>The name of the database. The name must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>It can contain lowercase letters, digits, hyphens (-), and underscores (_).</description></item>
        /// <item><description>It must start with a letter and end with a letter or digit. It can be up to 64 characters in length.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>An underscore (_) counts as two characters.</description></item>
        /// <item><description>Do not use reserved keywords as the database name, such as <c>test</c> and <c>mysql</c>.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testDB</para>
        /// </summary>
        [NameInMap("DBName")]
        [Validation(Required=false)]
        public string DBName { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only a dry run. Valid values: true and false. Default value: false. If you set this parameter to true, the system checks your identity and permissions, request parameters, destination cluster, engine-related parameters, and database name availability. If the dry run succeeds, the system returns the DryRunOperation error code and does not perform actual resource changes or tasks. If the dry run fails, the system returns a corresponding error code, such as InvalidDBName.Malformed. For example, if DryRun is set to true and the checks succeed, the system returns Code=DryRunOperation. If the checks fail, the system returns Code=InvalidDBName.Malformed. A dry run does not cover all quota, dependency, or conflict checks in the actual execution phase. Passing a dry run does not guarantee the success of the subsequent actual execution. If you set this parameter to false, the request is executed normally.</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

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
