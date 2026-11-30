// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class SqlExecution : TeaModel {
        /// <summary>
        /// <para>Specifies whether the batch mode is used.</para>
        /// </summary>
        [NameInMap("batchMode")]
        [Validation(Required=false)]
        public bool? BatchMode { get; set; }

        /// <summary>
        /// <para>The description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order data query</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The error or status message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SQL execution failed</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sql-query-1</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The namespace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-namespace</para>
        /// </summary>
        [NameInMap("namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The session cluster name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-session</para>
        /// </summary>
        [NameInMap("sessionClusterName")]
        [Validation(Required=false)]
        public string SessionClusterName { get; set; }

        /// <summary>
        /// <para>The SQL execution ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exec-sql-20250405abc</para>
        /// </summary>
        [NameInMap("sqlExecutionId")]
        [Validation(Required=false)]
        public string SqlExecutionId { get; set; }

        /// <summary>
        /// <para>The associated SQL file ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sql-f-abc123xyz</para>
        /// </summary>
        [NameInMap("sqlFileId")]
        [Validation(Required=false)]
        public string SqlFileId { get; set; }

        /// <summary>
        /// <para>The SQL script content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT * FROM orders;</para>
        /// </summary>
        [NameInMap("sqlScript")]
        [Validation(Required=false)]
        public string SqlScript { get; set; }

        /// <summary>
        /// <para>The execution status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FINISHED</para>
        /// </summary>
        [NameInMap("state")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>The execution information of each statement in the SQL script.</para>
        /// </summary>
        [NameInMap("statements")]
        [Validation(Required=false)]
        public List<SqlStatement> Statements { get; set; }

        /// <summary>
        /// <para>The workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>edcef******b4f</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
