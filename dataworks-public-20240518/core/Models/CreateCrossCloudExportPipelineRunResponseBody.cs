// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateCrossCloudExportPipelineRunResponseBody : TeaModel {
        /// <summary>
        /// <para>The business response.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public CreateCrossCloudExportPipelineRunResponseBodyData Data { get; set; }
        public class CreateCrossCloudExportPipelineRunResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the export pipeline run in the source workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>91bcd889-589a-4b97-94d0-5ec2c204b47c</para>
            /// </summary>
            [NameInMap("ExportPipelineRunId")]
            [Validation(Required=false)]
            public string ExportPipelineRunId { get; set; }

            /// <summary>
            /// <para>The request ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>req-cross-cloud</para>
            /// </summary>
            [NameInMap("RequestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>req-cross-cloud</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
