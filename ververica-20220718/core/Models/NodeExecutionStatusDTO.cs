// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class NodeExecutionStatusDTO : TeaModel {
        /// <summary>
        /// <para>The ID of the execution instance for the workflow node.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00112233-4455-4677-8899-aabbccddeeff</para>
        /// </summary>
        [NameInMap("executionId")]
        [Validation(Required=false)]
        public string ExecutionId { get; set; }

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
        /// <para>The ID of the resource associated with the workflow node.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5a27a3aa-c5b9-4dc1-8c86-be57d2d6****</para>
        /// </summary>
        [NameInMap("resourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        /// <summary>
        /// <para>The execution status of the workflow node.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The type of the workflow node.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MATERIALIZED_TABLE</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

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
