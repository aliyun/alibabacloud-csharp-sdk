// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class SqlFile : TeaModel {
        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>Specifies whether to run the query script in batch mode.</para>
        /// </summary>
        [NameInMap("batchMode")]
        [Validation(Required=false)]
        [Obsolete]
        public string BatchMode { get; set; }

        /// <summary>
        /// <para>The description of the query script file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order data query script</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the query script. This field is required when you create a SqlFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para>orders-query</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The name of the project workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-flink-bigdata-default</para>
        /// </summary>
        [NameInMap("namespace")]
        [Validation(Required=false)]
        public string Namespace { get; set; }

        /// <summary>
        /// <para>The ID of the parent folder. This field is required when you create a SqlFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para>95c0787c-408f-4e1f-88ba-ef0a84a2c2ee</para>
        /// </summary>
        [NameInMap("parentId")]
        [Validation(Required=false)]
        public string ParentId { get; set; }

        /// <summary>
        /// <para>The session cluster used to run the query script. This field is required when you create a SqlFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-session</para>
        /// </summary>
        [NameInMap("sessionClusterName")]
        [Validation(Required=false)]
        public string SessionClusterName { get; set; }

        /// <summary>
        /// <para>The unique ID of the query script file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sql-f-abc123xyz</para>
        /// </summary>
        [NameInMap("sqlFileId")]
        [Validation(Required=false)]
        public string SqlFileId { get; set; }

        /// <summary>
        /// <para>The SQL script. This field is required when you create a SqlFile.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT * FROM orders;</para>
        /// </summary>
        [NameInMap("sqlScript")]
        [Validation(Required=false)]
        public string SqlScript { get; set; }

        /// <summary>
        /// <para>The workspace ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>710d6a64d8****</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
