// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class ListVideoSuperResolutionJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The jobs on the current page, sorted in descending order of creation time. An empty array is returned if no data is found.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Jobs")]
        [Validation(Required=false)]
        public List<ListVideoSuperResolutionJobResponseBodyJobs> Jobs { get; set; }
        public class ListVideoSuperResolutionJobResponseBodyJobs : TeaModel {
            /// <summary>
            /// <para>The actual algorithm tier that takes effect.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pro</para>
            /// </summary>
            [NameInMap("AlgoType")]
            [Validation(Required=false)]
            public string AlgoType { get; set; }

            /// <summary>
            /// <para>The current processing stage. SUPER_RESOLUTION indicates video super resolution, and MEDIA_REGISTER indicates registering the video after super resolution.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MEDIA_REGISTER</para>
            /// </summary>
            [NameInMap("CurrentStep")]
            [Validation(Required=false)]
            public string CurrentStep { get; set; }

            /// <summary>
            /// <para>The error message that can be displayed to users. This field has a value only when the status is FAILED. The language is determined by the YikeLang parameter of the current query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The specified resource is not found</para>
            /// </summary>
            [NameInMap("DisplayErrorMessage")]
            [Validation(Required=false)]
            public string DisplayErrorMessage { get; set; }

            /// <summary>
            /// <para>The error code when the job fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ResourceNotFound</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The common English description of the job failure. This field has a value only when the status is FAILED.</para>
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
            /// <para>The business ID of the job, which is returned by the submit operation.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vsr_6219895b81ce472a93d28a7466ffa24e</para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The media asset ID of the source video when the job is submitted.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>29fe30a0efa971f1ae2a7937aca6df02</para>
            /// </summary>
            [NameInMap("MediaId")]
            [Validation(Required=false)]
            public string MediaId { get; set; }

            /// <summary>
            /// <para>The super resolution result. This parameter is returned when the job status is FINISHED, and is null in other statuses.</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public ListVideoSuperResolutionJobResponseBodyJobsResult Result { get; set; }
            public class ListVideoSuperResolutionJobResponseBodyJobsResult : TeaModel {
                /// <summary>
                /// <para>The new media asset ID of the output video. It is saved as a persistent identifier of the output.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>427b4e9c393871f1bbf333f728366402</para>
                /// </summary>
                [NameInMap("MediaId")]
                [Validation(Required=false)]
                public string MediaId { get; set; }

                /// <summary>
                /// <para>The temporary playback or download URL of the super-resolved video. If the URL is temporarily unavailable, this field can be null, and you can query it later by using MediaId.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://cdn.example.com/assets/2030/01/07/08/video/427b4e9c393871f1bbf333f728366402.mp4">https://cdn.example.com/assets/2030/01/07/08/video/427b4e9c393871f1bbf333f728366402.mp4</a></para>
                /// </summary>
                [NameInMap("MediaUrl")]
                [Validation(Required=false)]
                public string MediaUrl { get; set; }

            }

            /// <summary>
            /// <para>Provided when the job fails. A value of true indicates that the job can be resubmitted. A new ClientToken must be used to re-execute the job.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Retryable")]
            [Validation(Required=false)]
            public bool? Retryable { get; set; }

            /// <summary>
            /// <para>The business status of the job. FINISHED indicates success, and FAILED indicates failure. A successful query does not mean that the job is successful. Valid values: CREATED, EXECUTING, FINISHED, and FAILED.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FINISHED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The actual enhancement strength that takes effect. The value is null for standard. If not specified for pro, the value is mid.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mid</para>
            /// </summary>
            [NameInMap("Strength")]
            [Validation(Required=false)]
            public string Strength { get; set; }

            /// <summary>
            /// <para>The actual effective output resolution of the short side in pixels.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1080</para>
            /// </summary>
            [NameInMap("TargetResolution")]
            [Validation(Required=false)]
            public int? TargetResolution { get; set; }

            /// <summary>
            /// <para>The custom JSON string saved during submission. The value is null if this parameter is not passed.</para>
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
        /// <para>F61FA06A-556E-5A16-9D7E-1407099F9B1F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. The value is true if the request is successful.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of jobs that match the specified conditions.</para>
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
