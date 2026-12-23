// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms20250414.Models
{
    public class DescribeDataAgentUserPermissionsRequest : TeaModel {
        /// <summary>
        /// <para>The query scopes specified by database and table pairs. If this parameter is not specified, the entire workspace is queried. You can specify up to 1,000 database and table scopes, and the total number of table names across all scopes cannot exceed 1,000.</para>
        /// </summary>
        [NameInMap("DatabaseScopes")]
        [Validation(Required=false)]
        public List<DescribeDataAgentUserPermissionsRequestDatabaseScopes> DatabaseScopes { get; set; }
        public class DescribeDataAgentUserPermissionsRequestDatabaseScopes : TeaModel {
            /// <summary>
            /// <para>The database identifier for this query scope. Wildcard <c>*</c> is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("DatabaseKey")]
            [Validation(Required=false)]
            public string DatabaseKey { get; set; }

            /// <summary>
            /// <para>The list of table names to query permissions for in this database. Wildcard <c>*</c> is supported. If this parameter is empty, tables are not filtered by name.</para>
            /// </summary>
            [NameInMap("TableNames")]
            [Validation(Required=false)]
            public List<string> TableNames { get; set; }

        }

        /// <summary>
        /// <para>The UID of the account to be queried or the principal identifier of the role. The maximum length is 128 characters. Account identifier example: <c>209074723538726xxx</c>. Role identifier example: <c>209074723538726xxx:rolexxx</c>. Full name rules override role wildcard rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>209074723538726xxx:rolexxx</para>
        /// </summary>
        [NameInMap("UserKey")]
        [Validation(Required=false)]
        public string UserKey { get; set; }

        /// <summary>
        /// <para>The ID of the public workspace. The maximum length is 64 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b5pvepooxfvcowb9gnpwfxxx</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
