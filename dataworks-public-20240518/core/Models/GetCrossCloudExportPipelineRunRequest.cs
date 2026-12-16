// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetCrossCloudExportPipelineRunRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the export run in the source workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>91bcd889-589a-4b97-94d0-5ec2c204b47c</para>
        /// </summary>
        [NameInMap("ExportPipelineRunId")]
        [Validation(Required=false)]
        public string ExportPipelineRunId { get; set; }

        /// <summary>
        /// <para>The ID of the source workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
