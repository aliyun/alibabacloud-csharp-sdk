// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetCrossCloudImportPipelineRunRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the import pipeline run in the destination workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d4ac6c7f-bd3a-42a9-8ed1-c17efa3ef656</para>
        /// </summary>
        [NameInMap("ImportPipelineRunId")]
        [Validation(Required=false)]
        public string ImportPipelineRunId { get; set; }

        /// <summary>
        /// <para>The ID of the destination workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20000</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
