// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListPipelineVersionsRequest : TeaModel {
        /// <summary>
        /// <para>The request context information.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Context")]
        [Validation(Required=false)]
        public ListPipelineVersionsRequestContext Context { get; set; }
        public class ListPipelineVersionsRequestContext : TeaModel {
            /// <summary>
            /// <para>The current operating environment. Valid values: DEV: the development environment. PROD: the production environment.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DEV</para>
            /// </summary>
            [NameInMap("Env")]
            [Validation(Required=false)]
            public string Env { get; set; }

            /// <summary>
            /// <para>The ID of the project to which the task to be operated belongs. Workflows only support BASIC projects.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("ProjectId")]
            [Validation(Required=false)]
            public long? ProjectId { get; set; }

        }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The ID of the operating user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>The task identifier used to query submit records. You must specify one and only one of PipelineId, FileId, or NodeId.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("QueryId")]
        [Validation(Required=false)]
        public ListPipelineVersionsRequestQueryId QueryId { get; set; }
        public class ListPipelineVersionsRequestQueryId : TeaModel {
            /// <summary>
            /// <para>The file ID corresponding to the task. This parameter is mutually exclusive with the other two task identifiers. Specify only one of the three.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23456</para>
            /// </summary>
            [NameInMap("FileId")]
            [Validation(Required=false)]
            public long? FileId { get; set; }

            /// <summary>
            /// <para>The scheduling node ID corresponding to the task. This parameter is mutually exclusive with the other two task identifiers. Specify only one of the three.</para>
            /// 
            /// <b>Example:</b>
            /// <para>n_12345</para>
            /// </summary>
            [NameInMap("NodeId")]
            [Validation(Required=false)]
            public string NodeId { get; set; }

            /// <summary>
            /// <para>The pipeline ID of the task. This parameter is mutually exclusive with the other two task identifiers. Specify only one of the three.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345</para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public long? PipelineId { get; set; }

        }

    }

}
