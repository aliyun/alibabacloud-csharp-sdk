// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class GetImageGenerationTaskForPartnerResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed cause of access denial. This field is returned only in scenarios such as RAM authentication failures.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>Specifies whether the caller is allowed to retry the current request.</para>
        /// </summary>
        [NameInMap("AllowRetry")]
        [Validation(Required=false)]
        public bool? AllowRetry { get; set; }

        /// <summary>
        /// <para>The name of the application that generated the error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msea-app-builder</para>
        /// </summary>
        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        /// <summary>
        /// <para>The dynamic error code returned by the platform, which is used to supplement the specific error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ERROR-oo1</para>
        /// </summary>
        [NameInMap("DynamicCode")]
        [Validation(Required=false)]
        public string DynamicCode { get; set; }

        /// <summary>
        /// <para>The dynamic error message, which is used to replace parameter placeholders in the error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SYSTEM_ERROR</para>
        /// </summary>
        [NameInMap("DynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <para>The list of error parameters returned, which is used to describe the parameters involved in the error.</para>
        /// </summary>
        [NameInMap("ErrorArgs")]
        [Validation(Required=false)]
        public List<object> ErrorArgs { get; set; }

        /// <summary>
        /// <para>The error code returned when the request fails. This field is empty when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PartnerImage.TaskNotFound</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails. This field is empty when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The image generation task does not exist</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The business response data, which includes the task ID, execution status, quantity statistics, and successful image results.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public GetImageGenerationTaskForPartnerResponseBodyModule Module { get; set; }
        public class GetImageGenerationTaskForPartnerResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The number of explicitly failed items, including items that failed to save after generation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("FailedCount")]
            [Validation(Required=false)]
            public int? FailedCount { get; set; }

            /// <summary>
            /// <para>The number of images explicitly generated successfully by the model. This value may be greater than SuccessCount. When metering is required, a failed save after successful generation may still consume inspiration points. This field does not indicate that the deduction is completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("GeneratedCount")]
            [Validation(Required=false)]
            public int? GeneratedCount { get; set; }

            /// <summary>
            /// <para>The number of unfinished items. The value is 0 in the final state.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("PendingCount")]
            [Validation(Required=false)]
            public int? PendingCount { get; set; }

            /// <summary>
            /// <para>The list containing only successful images in ascending order of the original Index. It is an empty list when there are no successful items. For sites, the original image URL of the model is returned by default, and only successfully saved items are returned after the material switch is enabled. No placeholders are used for failed items.</para>
            /// </summary>
            [NameInMap("Results")]
            [Validation(Required=false)]
            public List<GetImageGenerationTaskForPartnerResponseBodyModuleResults> Results { get; set; }
            public class GetImageGenerationTaskForPartnerResponseBodyModuleResults : TeaModel {
                /// <summary>
                /// <para>The image result URL. For non-site scenarios, it is the partner shared image library CDN URL. For site scenarios, the original image link of the model is returned by default, which may have an expiration time. The caller should download and save it promptly, and the query does not refresh the link. After the server-side Diamond material switch is enabled, it is the site material center URL.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://image.example.com/partner/95495b96-6b2c-4ab6-a0a9-0f318d8c7dd7.png">https://image.example.com/partner/95495b96-6b2c-4ab6-a0a9-0f318d8c7dd7.png</a></para>
                /// </summary>
                [NameInMap("ImageUrl")]
                [Validation(Required=false)]
                public string ImageUrl { get; set; }

                /// <summary>
                /// <para>The original input index starting from 0. The index is not renumbered after failed items are filtered out.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Index")]
                [Validation(Required=false)]
                public int? Index { get; set; }

            }

            /// <summary>
            /// <para>The task status. Valid values: PENDING: not started, RUNNING: executing, SUCCEEDED: all completed according to the result policy, PARTIALLY_SUCCEEDED: all finished but partially failed, FAILED: all finished with no successful items. Failed tasks can still be queried successfully.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PARTIALLY_SUCCEEDED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The number of images generated and completed according to the result policy. This value is consistent with the length of the Results list. For sites, the original image is returned by default, and successful saving is required only when the material switch is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("SuccessCount")]
            [Validation(Required=false)]
            public int? SuccessCount { get; set; }

            /// <summary>
            /// <para>The UUID of the accepted task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>95495b96-6b2c-4ab6-a0a9-0f318d8c7dd7</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The total number of accepted images. The value ranges from 1 to 10 and equals the sum of the number of successful, failed, and pending images.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request, which is used to locate and troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6C6B99AC-39EC-5350-874C-204128C905E6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The root cause error code, which is used to troubleshoot downstream or internal service exceptions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SYSTEM.ERROR</para>
        /// </summary>
        [NameInMap("RootErrorCode")]
        [Validation(Required=false)]
        public string RootErrorCode { get; set; }

        /// <summary>
        /// <para>The root cause error message, which is used to troubleshoot downstream or internal service exceptions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>System exception</para>
        /// </summary>
        [NameInMap("RootErrorMsg")]
        [Validation(Required=false)]
        public string RootErrorMsg { get; set; }

        /// <summary>
        /// <para>Indicates whether the query request is successful. A success only indicates that the query operation is successful. The status and result of the task itself are subject to the Module field.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The synchronization processing identifier compatible with the existing result structure. It does not indicate that the image generation task synchronization is complete.</para>
        /// </summary>
        [NameInMap("Synchro")]
        [Validation(Required=false)]
        public bool? Synchro { get; set; }

    }

}
