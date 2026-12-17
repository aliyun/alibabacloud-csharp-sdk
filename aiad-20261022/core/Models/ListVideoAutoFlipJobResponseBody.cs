// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class ListVideoAutoFlipJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The tasks on the current page, sorted in descending order of creation time. If no data is found, an empty array is returned.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Jobs")]
        [Validation(Required=false)]
        public List<ListVideoAutoFlipJobResponseBodyJobs> Jobs { get; set; }
        public class ListVideoAutoFlipJobResponseBodyJobs : TeaModel {
            /// <summary>
            /// <para>The current task step of the node.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MEDIA_REGISTER</para>
            /// </summary>
            [NameInMap("CurrentStep")]
            [Validation(Required=false)]
            public string CurrentStep { get; set; }

            /// <summary>
            /// <para>The error message that can be displayed to users. This parameter has a value only when the task status is FAILED. The language is determined by the YikeLang parameter in the current query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Resource not found</para>
            /// </summary>
            [NameInMap("DisplayErrorMessage")]
            [Validation(Required=false)]
            public string DisplayErrorMessage { get; set; }

            /// <summary>
            /// <para>The error code returned when the task fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ResourceNotFound</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The common English description of the task failure. This parameter has a value only when the task status is FAILED.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The requested resource was not found</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The creation time in ISO 8601 format.</para>
            /// <para>This parameter is required.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2030-01-07T08:00:00Z</para>
            /// </summary>
            [NameInMap("GmtCreateTime")]
            [Validation(Required=false)]
            public string GmtCreateTime { get; set; }

            /// <summary>
            /// <para>The last update time in ISO 8601 format.</para>
            /// <para>This parameter is required.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2030-01-07T08:00:05Z</para>
            /// </summary>
            [NameInMap("GmtModifiedTime")]
            [Validation(Required=false)]
            public string GmtModifiedTime { get; set; }

            /// <summary>
            /// <para>The business ID of the task, which is returned by the submit operation.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vaf_1e513a549c2e45d1abfd1c1493f524a0</para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The media asset ID of the source video when the task is submitted.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>29fe30a0efa971f1ae2a7937aca6df02</para>
            /// </summary>
            [NameInMap("MediaId")]
            [Validation(Required=false)]
            public string MediaId { get; set; }

            /// <summary>
            /// <para>The height of the output video, in pixels. This parameter is required and must be a positive integer. No default value is provided. The value is not limited to portrait mode or a 9:16 aspect ratio.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1920</para>
            /// </summary>
            [NameInMap("OutputHeight")]
            [Validation(Required=false)]
            public int? OutputHeight { get; set; }

            /// <summary>
            /// <para>The width of the output video, in pixels. This parameter is required and must be a positive integer. No default value is provided.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1080</para>
            /// </summary>
            [NameInMap("OutputWidth")]
            [Validation(Required=false)]
            public int? OutputWidth { get; set; }

            /// <summary>
            /// <para>The task result. This parameter has a value only when Status is FINISHED. Otherwise, the value is null.</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public ListVideoAutoFlipJobResponseBodyJobsResult Result { get; set; }
            public class ListVideoAutoFlipJobResponseBodyJobsResult : TeaModel {
                /// <summary>
                /// <para>The new media asset ID of the output video. This ID is saved as a persistent identifier for the output.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c0ceaa22b24b71f1bb0aa60d9a55df02</para>
                /// </summary>
                [NameInMap("MediaId")]
                [Validation(Required=false)]
                public string MediaId { get; set; }

                /// <summary>
                /// <para>The temporary playback or download URL of the output. If the media asset is temporarily unavailable, you can query it later by using MediaId.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://cdn.example.com/assets/2030/01/07/08/video/c0ceaa22b24b71f1bb0aa60d9a55df02.mp4">https://cdn.example.com/assets/2030/01/07/08/video/c0ceaa22b24b71f1bb0aa60d9a55df02.mp4</a></para>
                /// </summary>
                [NameInMap("MediaUrl")]
                [Validation(Required=false)]
                public string MediaUrl { get; set; }

            }

            /// <summary>
            /// <para>Indicates whether the task can be retried. This parameter is provided when the task fails. A value of true indicates that the task can be resubmitted. To re-execute the task, you must use a new ClientToken.</para>
            /// </summary>
            [NameInMap("Retryable")]
            [Validation(Required=false)]
            public bool? Retryable { get; set; }

            /// <summary>
            /// <para>The business status of the task. A value of FINISHED indicates success, and a value of FAILED indicates failure. A successful query does not mean that the task is successful. Valid values: CREATED, EXECUTING, FINISHED, and FAILED.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FINISHED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The custom JSON string saved when the task is submitted. If this parameter is not specified, the value is null.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;campaign&quot;:&quot;spring-demo&quot;}</para>
            /// </summary>
            [NameInMap("UserData")]
            [Validation(Required=false)]
            public string UserData { get; set; }

        }

        /// <summary>
        /// <para>The current page number. Pages start from 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries returned per page.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4CE6F4F7-6C36-54FC-A8B1-F65268E3934E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. A value of true indicates success.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of tasks that match the query conditions.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
