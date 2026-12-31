// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ComparePipelineVersionsRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the pipeline and version numbers to be compared. If only PipelineId is provided, the current draft and the online version are compared.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("CompareCommand")]
        [Validation(Required=false)]
        public ComparePipelineVersionsRequestCompareCommand CompareCommand { get; set; }
        public class ComparePipelineVersionsRequestCompareCommand : TeaModel {
            /// <summary>
            /// <para>The left commit version number, which is obtained from the Version parameter of ListPipelineVersions. If this parameter is omitted, the current draft is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("LeftVersion")]
            [Validation(Required=false)]
            public int? LeftVersion { get; set; }

            /// <summary>
            /// <para>The pipeline ID of the task.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345</para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public long? PipelineId { get; set; }

            /// <summary>
            /// <para>The right commit version number. If this parameter is omitted, the latest submitted version is used for BASIC projects, and the latest published version is used for dual-environment projects. Specify this parameter when no online version is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("RightVersion")]
            [Validation(Required=false)]
            public int? RightVersion { get; set; }

        }

        /// <summary>
        /// <para>The request context information.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Context")]
        [Validation(Required=false)]
        public ComparePipelineVersionsRequestContext Context { get; set; }
        public class ComparePipelineVersionsRequestContext : TeaModel {
            /// <summary>
            /// <para>The current operation environment. DEV indicates the development environment, and PROD indicates the production environment.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DEV</para>
            /// </summary>
            [NameInMap("Env")]
            [Validation(Required=false)]
            public string Env { get; set; }

            /// <summary>
            /// <para>The ID of the project to which the task to be operated belongs. Workflows support only BASIC projects.</para>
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
        /// <para>The operator user ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

    }

}
