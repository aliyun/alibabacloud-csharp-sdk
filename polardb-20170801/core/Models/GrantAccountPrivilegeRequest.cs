// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class GrantAccountPrivilegeRequest : TeaModel {
        /// <summary>
        /// <para>The account name.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testacc</para>
        /// </summary>
        [NameInMap("AccountName")]
        [Validation(Required=false)]
        public string AccountName { get; set; }

        /// <summary>
        /// <para>The permissions of the account. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><b>ReadWrite</b>: read and write</description></item>
        /// <item><description><b>ReadOnly</b>: read-only</description></item>
        /// <item><description><b>DMLOnly</b>: DML only </description></item>
        /// <item><description><b>DDLOnly</b>: DDL only</description></item>
        /// <item><description><b>ReadIndex</b>: read-only and index</description></item>
        /// </list>
        /// <remarks>
        /// <para>The number of values specified for <b>AccountPrivilege</b> must be the same as the number of values specified for <b>DBName</b>, and the values must be in the same order. For example, if <b>DBName</b> is set to <c>testdb_1,testdb_2</c> and <b>AccountPrivilege</b> is set to <c>ReadWrite,ReadOnly</c>, the target account is granted the <b>read and write</b> permissions on the <b>testdb_1</b> database and the <b>read-only</b> permissions on the <b>testdb_2</b> database.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ReadWrite,ReadOnly</para>
        /// </summary>
        [NameInMap("AccountPrivilege")]
        [Validation(Required=false)]
        public string AccountPrivilege { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the token, and you must make sure that the token is unique across different requests. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426655440000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The cluster ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pc-****************</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The name of the database to which you want to grant access. You can grant access to one or more databases at a time. Separate multiple database names with commas (,).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testdb_1,testdb_2</para>
        /// </summary>
        [NameInMap("DBName")]
        [Validation(Required=false)]
        public string DBName { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run. true: performs a dry run without making actual changes. If the dry run succeeds, DryRunOperation is returned. If the dry run fails, an error code is returned. false (default): performs the operation.</para>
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
