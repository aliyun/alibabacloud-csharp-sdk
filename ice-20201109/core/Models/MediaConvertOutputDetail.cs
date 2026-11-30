// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class MediaConvertOutputDetail : TeaModel {
        /// <summary>
        /// <para>The error code for a transcoding failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter.ResourceContentBad</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The time when the output was created. The time is displayed in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-12-07T06:06:58Z</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The time when the output was completed. The time is displayed in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format (UTC).</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-12-07T13:01:07Z</para>
        /// </summary>
        [NameInMap("FinishTime")]
        [Validation(Required=false)]
        public string FinishTime { get; set; }

        /// <summary>
        /// <para>The detailed cause of the transcoding failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The resource operated InputFile is bad</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The name of the transcoding output.</para>
        /// 
        /// <b>Example:</b>
        /// <para>720P-mp4</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The details of the output result.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public MediaConvertOutputDetailResult Result { get; set; }
        public class MediaConvertOutputDetailResult : TeaModel {
            /// <summary>
            /// <para>The metadata of the audio and video streams.</para>
            /// </summary>
            [NameInMap("OutFileMeta")]
            [Validation(Required=false)]
            public MediaConvertOutputDetailFileMeta OutFileMeta { get; set; }

            /// <summary>
            /// <para>The details of the output file.</para>
            /// </summary>
            [NameInMap("OutputFile")]
            [Validation(Required=false)]
            public MediaConvertOutputDetailResultOutputFile OutputFile { get; set; }
            public class MediaConvertOutputDetailResultOutputFile : TeaModel {
                /// <summary>
                /// <para>The media value.</para>
                /// <list type="bullet">
                /// <item><description>When Type is set to OSS, the URL supports the OSS and HTTP protocols.</description></item>
                /// <item><description>When Type is set to Media, the value is the media asset ID.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>oss://bucket/path/to/video.mp4</para>
                /// </summary>
                [NameInMap("Media")]
                [Validation(Required=false)]
                public string Media { get; set; }

                /// <summary>
                /// <para>The media object type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>OSS: OSS file.</description></item>
                /// <item><description>Media: Media asset ID.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>OSS</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The actual file URL when Type is set to Media.</para>
                /// 
                /// <b>Example:</b>
                /// <para>oss://bucket/path/to/video.mp4</para>
                /// </summary>
                [NameInMap("Url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

        }

        /// <summary>
        /// <para>The task status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Init: Initialized.</description></item>
        /// <item><description>Scheduled: Scheduled.</description></item>
        /// <item><description>Success: Succeeded.</description></item>
        /// <item><description>Failed: Failed.</description></item>
        /// <item><description>Skipped: Skipped.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The ID of the transcoding output task.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>4215e042b3966ca5441e</b></b></b></para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
