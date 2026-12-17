// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class GetAiGenerationWithSuperResolutionJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the video generation and automatic super-resolution task.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Job")]
        [Validation(Required=false)]
        public GetAiGenerationWithSuperResolutionJobResponseBodyJob Job { get; set; }
        public class GetAiGenerationWithSuperResolutionJobResponseBodyJob : TeaModel {
            /// <summary>
            /// <para>The aspect ratio setting of the original video.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16:9</para>
            /// </summary>
            [NameInMap("AspectRatio")]
            [Validation(Required=false)]
            public string AspectRatio { get; set; }

            /// <summary>
            /// <para>The duration of the original video, in seconds.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("Duration")]
            [Validation(Required=false)]
            public int? Duration { get; set; }

            /// <summary>
            /// <para>The English error message returned when the task fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>An external service is temporarily unavailable</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The time when the task was created, in ISO 8601 format with time zone.</para>
            /// <para>This parameter is required.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-17T06:45:35.068+00:00</para>
            /// </summary>
            [NameInMap("GmtCreateTime")]
            [Validation(Required=false)]
            public string GmtCreateTime { get; set; }

            /// <summary>
            /// <para>The assets used for this generation. This is an empty array for text-to-video tasks.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("InputAssets")]
            [Validation(Required=false)]
            public List<GetAiGenerationWithSuperResolutionJobResponseBodyJobInputAssets> InputAssets { get; set; }
            public class GetAiGenerationWithSuperResolutionJobResponseBodyJobInputAssets : TeaModel {
                /// <summary>
                /// <para>The index of the asset. Indexes are unique within the same purpose.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Index")]
                [Validation(Required=false)]
                public int? Index { get; set; }

                /// <summary>
                /// <para>The ID of the asset used to generate the original video.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>d4eb4610c6f271f1a20de6e6c4586301</para>
                /// </summary>
                [NameInMap("MediaId")]
                [Validation(Required=false)]
                public string MediaId { get; set; }

                /// <summary>
                /// <para>The purpose of the asset in the video generation process.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>first_frame</para>
                /// </summary>
                [NameInMap("Slot")]
                [Validation(Required=false)]
                public string Slot { get; set; }

                /// <summary>
                /// <para>The ID of the upload record provided when the task is submitted.</para>
                /// 
                /// <b>Example:</b>
                /// <para>upl_ed0a64b584be4f97911a252435e4f3aa</para>
                /// </summary>
                [NameInMap("UploadRecordId")]
                [Validation(Required=false)]
                public string UploadRecordId { get; set; }

            }

            /// <summary>
            /// <para>The ID of the task returned when the task is submitted.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>agsr_548b051341e04d39833554ff55f0fceb</para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The model parameters used for this generation.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("JobParams")]
            [Validation(Required=false)]
            public GetAiGenerationWithSuperResolutionJobResponseBodyJobJobParams JobParams { get; set; }
            public class GetAiGenerationWithSuperResolutionJobResponseBodyJobJobParams : TeaModel {
                /// <summary>
                /// <para>Specifies whether to generate audio.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("EnableAudio")]
                [Validation(Required=false)]
                public bool? EnableAudio { get; set; }

                /// <summary>
                /// <para>Specifies whether to automatically expand the prompt. This parameter applies only to the Wan 3.0 series.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("PromptExtend")]
                [Validation(Required=false)]
                public bool? PromptExtend { get; set; }

                /// <summary>
                /// <para>The random seed. This parameter applies only to the Wan 3.0 series.</para>
                /// 
                /// <b>Example:</b>
                /// <para>58342031</para>
                /// </summary>
                [NameInMap("Seed")]
                [Validation(Required=false)]
                public long? Seed { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the model watermark when generating the original video.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Watermark")]
                [Validation(Required=false)]
                public bool? Watermark { get; set; }

            }

            /// <summary>
            /// <para>The actual generation method.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>image_to_video</para>
            /// </summary>
            [NameInMap("JobType")]
            [Validation(Required=false)]
            public string JobType { get; set; }

            /// <summary>
            /// <para>The model used to generate the original video.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wan3.0-video-prime</para>
            /// </summary>
            [NameInMap("Model")]
            [Validation(Required=false)]
            public string Model { get; set; }

            /// <summary>
            /// <para>The list of final videos. This list contains one video when the task status is Finished, and is an empty array in other states.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Outputs")]
            [Validation(Required=false)]
            public List<GetAiGenerationWithSuperResolutionJobResponseBodyJobOutputs> Outputs { get; set; }
            public class GetAiGenerationWithSuperResolutionJobResponseBodyJobOutputs : TeaModel {
                /// <summary>
                /// <para>The media asset ID of the super-resolution video.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>65a43af0d9e471f1bf8af6e7e57a6602</para>
                /// </summary>
                [NameInMap("MediaId")]
                [Validation(Required=false)]
                public string MediaId { get; set; }

                /// <summary>
                /// <para>The temporary playback or download URL of the final video. This field can be null if the URL is temporarily unavailable.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://media.example.com/video/65a43af0d9e471f1bf8af6e7e57a6602.mp4">https://media.example.com/video/65a43af0d9e471f1bf8af6e7e57a6602.mp4</a></para>
                /// </summary>
                [NameInMap("MediaUrl")]
                [Validation(Required=false)]
                public string MediaUrl { get; set; }

            }

            /// <summary>
            /// <para>The prompt for the task.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>A blue paper boat drifts slowly on the water surface, with the camera moving steadily forward</para>
            /// </summary>
            [NameInMap("Prompt")]
            [Validation(Required=false)]
            public string Prompt { get; set; }

            /// <summary>
            /// <para>The resolution of the original video.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>720P</para>
            /// </summary>
            [NameInMap("Resolution")]
            [Validation(Required=false)]
            public string Resolution { get; set; }

            /// <summary>
            /// <para>The status of the task. Created indicates that the task is created, Executing indicates that the task is being processed, Finished indicates that the task is completed, and Failed indicates that the task failed.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Finished</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The actual configurations used for super-resolution.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("SuperResolution")]
            [Validation(Required=false)]
            public GetAiGenerationWithSuperResolutionJobResponseBodyJobSuperResolution SuperResolution { get; set; }
            public class GetAiGenerationWithSuperResolutionJobResponseBodyJobSuperResolution : TeaModel {
                /// <summary>
                /// <para>The effective super-resolution algorithm.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pro</para>
                /// </summary>
                [NameInMap("AlgoType")]
                [Validation(Required=false)]
                public string AlgoType { get; set; }

                /// <summary>
                /// <para>The enhancement strength. This parameter has a value only when the pro algorithm is used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mid</para>
                /// </summary>
                [NameInMap("Strength")]
                [Validation(Required=false)]
                public string Strength { get; set; }

                /// <summary>
                /// <para>The target number of pixels for the short side of the final video.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2160</para>
                /// </summary>
                [NameInMap("TargetResolution")]
                [Validation(Required=false)]
                public int? TargetResolution { get; set; }

            }

        }

        /// <summary>
        /// <para>The unique identifier of the request.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6D3E1B7C-E307-5C00-A184-DFD5BC0EA564</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Check the task status for the execution result of the task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
