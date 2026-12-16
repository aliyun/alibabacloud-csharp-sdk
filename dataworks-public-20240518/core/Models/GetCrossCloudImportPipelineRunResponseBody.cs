// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetCrossCloudImportPipelineRunResponseBody : TeaModel {
        /// <summary>
        /// <para>The business response.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetCrossCloudImportPipelineRunResponseBodyData Data { get; set; }
        public class GetCrossCloudImportPipelineRunResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The error code returned when the operation fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DeploymentFailed</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The reason returned when the operation fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Deployment failed</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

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
            /// <para>The ID of the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>req-cross-cloud</para>
            /// </summary>
            [NameInMap("RequestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            /// <summary>
            /// <para>The status of the deployment pipeline run in the destination workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Success</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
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
