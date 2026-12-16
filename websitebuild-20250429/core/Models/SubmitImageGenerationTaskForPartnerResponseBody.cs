// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class SubmitImageGenerationTaskForPartnerResponseBody : TeaModel {
        /// <summary>
        /// <para>The detailed cause of access denial. Returned only in scenarios such as RAM authentication failures.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>Indicates whether the caller is allowed to retry the current request.</para>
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
        /// <para>The error code returned when the request fails. Empty when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PartnerImage.InvalidRequest</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails. Empty when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid image generation parameters. Metering requires a specified site and a maximum of 10 images per batch</para>
        /// </summary>
        [NameInMap("ErrorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The business response data, which includes the ID, status, and total number of accepted images of the accepted task.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public SubmitImageGenerationTaskForPartnerResponseBodyModule Module { get; set; }
        public class SubmitImageGenerationTaskForPartnerResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The status is PENDING upon initial acceptance. Idempotent replay returns the current execution status of the original task. Refer to the query API snapshot for image and partial failure details.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PENDING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The UUID of the persisted task. Idempotent replay uses the original ID for querying.</para>
            /// 
            /// <b>Example:</b>
            /// <para>95495b96-6b2c-4ab6-a0a9-0f318d8c7dd7</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The original total number of accepted images, ranging from 1 to 10. This number does not decrease due to generation failures.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request, which is used to locate and troubleshoot issues.</para>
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
        /// <para>Indicates whether the submission request is successful. A success only indicates that the task is persistently accepted, not that the images are generated.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The synchronous processing identifier compatible with the existing result structure. It does not indicate that the image generation task is synchronously completed.</para>
        /// </summary>
        [NameInMap("Synchro")]
        [Validation(Required=false)]
        public bool? Synchro { get; set; }

    }

}
