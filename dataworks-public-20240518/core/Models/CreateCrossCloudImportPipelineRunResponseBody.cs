// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateCrossCloudImportPipelineRunResponseBody : TeaModel {
        /// <summary>
        /// <para>The business response.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public CreateCrossCloudImportPipelineRunResponseBodyData Data { get; set; }
        public class CreateCrossCloudImportPipelineRunResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the import pipeline run in the destination workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>d4ac6c7f-bd3a-42a9-8ed1-c17efa3ef656</para>
            /// </summary>
            [NameInMap("ImportPipelineRunId")]
            [Validation(Required=false)]
            public string ImportPipelineRunId { get; set; }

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
