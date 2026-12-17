// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class UpdateMediaResponseBody : TeaModel {
        /// <summary>
        /// <para>The media information.</para>
        /// </summary>
        [NameInMap("Media")]
        [Validation(Required=false)]
        public UpdateMediaResponseBodyMedia Media { get; set; }
        public class UpdateMediaResponseBodyMedia : TeaModel {
            /// <summary>
            /// <para>The bitrate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2659.326</para>
            /// </summary>
            [NameInMap("Bitrate")]
            [Validation(Required=false)]
            public string Bitrate { get; set; }

            /// <summary>
            /// <para>The category ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CateId")]
            [Validation(Required=false)]
            public long? CateId { get; set; }

            /// <summary>
            /// <para>The content moderation status of the video. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Initiated</b>: The video is uploaded, but moderation is not completed.</para>
            /// </description></item>
            /// <item><description><para><b>Pass</b>: The video is uploaded and has passed moderation.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Initiated</para>
            /// </summary>
            [NameInMap("CensorState")]
            [Validation(Required=false)]
            public string CensorState { get; set; }

            /// <summary>
            /// <para>The URL of the cover image.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://example-bucket-****.oss-cn-shanghai.aliyuncs.com/example-****.jpg">http://example-bucket-****.oss-cn-shanghai.aliyuncs.com/example-****.jpg</a></para>
            /// </summary>
            [NameInMap("CoverURL")]
            [Validation(Required=false)]
            public string CoverURL { get; set; }

            /// <summary>
            /// <para>The creation time. The time is displayed in UTC and follows the ISO 8601 standard in the YYYY-MM-DDTHH:mm:ssZ format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2016-09-14T08:30:33Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The description of the media file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example description</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The duration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7.965000</para>
            /// </summary>
            [NameInMap("Duration")]
            [Validation(Required=false)]
            public string Duration { get; set; }

            /// <summary>
            /// <para>The source file.</para>
            /// </summary>
            [NameInMap("File")]
            [Validation(Required=false)]
            public UpdateMediaResponseBodyMediaFile File { get; set; }
            public class UpdateMediaResponseBodyMediaFile : TeaModel {
                /// <summary>
                /// <para>The status of the file. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>Normal</b>: normal.</para>
                /// </description></item>
                /// <item><description><para><b>Deleted</b>: deleted.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Normal</para>
                /// </summary>
                [NameInMap("State")]
                [Validation(Required=false)]
                public string State { get; set; }

                /// <summary>
                /// <para>The OSS bucket of the input file.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://example-bucket-****.oss-cn-hangzhou.aliyuncs.com//example-****.mp4">http://example-bucket-****.oss-cn-hangzhou.aliyuncs.com//example-****.mp4</a></para>
                /// </summary>
                [NameInMap("URL")]
                [Validation(Required=false)]
                public string URL { get; set; }

            }

            /// <summary>
            /// <para>The format. Supported formats: mov, mp4, m4a, 3gp, 3g2, and mj2.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mov</para>
            /// </summary>
            [NameInMap("Format")]
            [Validation(Required=false)]
            public string Format { get; set; }

            /// <summary>
            /// <para>The frame rate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>25.0</para>
            /// </summary>
            [NameInMap("Fps")]
            [Validation(Required=false)]
            public string Fps { get; set; }

            /// <summary>
            /// <para>The height of the media file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1080</para>
            /// </summary>
            [NameInMap("Height")]
            [Validation(Required=false)]
            public string Height { get; set; }

            /// <summary>
            /// <para>The ID of the media file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3e1cd21131a94525be55acf65888****</para>
            /// </summary>
            [NameInMap("MediaId")]
            [Validation(Required=false)]
            public string MediaId { get; set; }

            /// <summary>
            /// <para>The publish status of the media file, which indicates whether the media file is published. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Initiated</b>: initial state.</description></item>
            /// <item><description><b>UnPublish</b>: unpublished. The playback permission of the OSS file is Private.</description></item>
            /// <item><description><b>Published</b>: published. The playback permission of the OSS file is Default.</description></item>
            /// <item><description><b>Deleted</b>: deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Published</para>
            /// </summary>
            [NameInMap("PublishState")]
            [Validation(Required=false)]
            public string PublishState { get; set; }

            [NameInMap("RunIdList")]
            [Validation(Required=false)]
            public UpdateMediaResponseBodyMediaRunIdList RunIdList { get; set; }
            public class UpdateMediaResponseBodyMediaRunIdList : TeaModel {
                [NameInMap("RunId")]
                [Validation(Required=false)]
                public List<string> RunId { get; set; }

            }

            /// <summary>
            /// <para>The size of the media file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2647692</para>
            /// </summary>
            [NameInMap("Size")]
            [Validation(Required=false)]
            public string Size { get; set; }

            [NameInMap("Tags")]
            [Validation(Required=false)]
            public UpdateMediaResponseBodyMediaTags Tags { get; set; }
            public class UpdateMediaResponseBodyMediaTags : TeaModel {
                [NameInMap("Tag")]
                [Validation(Required=false)]
                public List<string> Tag { get; set; }

            }

            /// <summary>
            /// <para>The title.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hello</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

            /// <summary>
            /// <para>The width of the media file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1920</para>
            /// </summary>
            [NameInMap("Width")]
            [Validation(Required=false)]
            public string Width { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6A88246F-C91F-42BD-BABE-DB0DF993F960</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
