// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitSnapshotJobRequest : TeaModel {
        /// <summary>
        /// <para>The snapshot input.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public SubmitSnapshotJobRequestInput Input { get; set; }
        public class SubmitSnapshotJobRequestInput : TeaModel {
            /// <summary>
            /// <para>The input media.</para>
            /// <list type="bullet">
            /// <item><description><para>If Type is set to OSS, enter the OSS URL.</para>
            /// </description></item>
            /// <item><description><para>If Type is set to Media, enter the media asset ID.</para>
            /// </description></item>
            /// </list>
            /// <para>The OSS URL must follow these rules:</para>
            /// <ol>
            /// <item><description><para>oss://bucket/object</para>
            /// </description></item>
            /// <item><description><para>http(s)://bucket.oss-[RegionId].aliyuncs.com/object
            /// In the URLs, bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the file path.</para>
            /// </description></item>
            /// </ol>
            /// <remarks>
            /// <para>The OSS bucket in the URL must be added to the IMS <a href="https://help.aliyun.com/document_detail/609918.html">storage management</a> before it can be used.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://bucket/object.mp4</para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The input type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>OSS: the URL of an OSS object.</para>
            /// </description></item>
            /// <item><description><para>Media: the ID of a media asset.</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Media</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The name of the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SampleJob</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The snapshot output.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public SubmitSnapshotJobRequestOutput Output { get; set; }
        public class SubmitSnapshotJobRequestOutput : TeaModel {
            /// <summary>
            /// <para>The output media.</para>
            /// <list type="bullet">
            /// <item><description><para>If Type is set to OSS, enter the OSS URL.</para>
            /// </description></item>
            /// <item><description><para>If Type is set to Media, enter the media asset ID.</para>
            /// </description></item>
            /// </list>
            /// <para>The OSS URL must follow these rules:</para>
            /// <ol>
            /// <item><description><para>oss://bucket/object</para>
            /// </description></item>
            /// <item><description><para>http(s)://bucket.oss-[RegionId].aliyuncs.com/object</para>
            /// </description></item>
            /// </ol>
            /// <para>In the URLs, bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the file path.</para>
            /// <list type="bullet">
            /// <item><description><para>When capturing multiple static snapshots, the object must contain the &quot;{Count}&quot; placeholder.</para>
            /// </description></item>
            /// <item><description><para>When capturing a sprite snapshot, the object must contain the &quot;{TileCount}&quot; placeholder.</para>
            /// </description></item>
            /// <item><description><para>For WebVTT snapshots, the object suffix must be &quot;.vtt&quot;.</para>
            /// </description></item>
            /// </list>
            /// <remarks>
            /// <para>The OSS bucket in the URL must be added to the IMS <a href="https://help.aliyun.com/document_detail/609918.html">storage management</a> before it can be used.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://test-bucket/output-{Count}.jpg</para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The input type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>OSS: the URL of an OSS object.</para>
            /// </description></item>
            /// <item><description><para>Media: the ID of a media asset.</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The scheduling configuration.</para>
        /// </summary>
        [NameInMap("ScheduleConfig")]
        [Validation(Required=false)]
        public SubmitSnapshotJobRequestScheduleConfig ScheduleConfig { get; set; }
        public class SubmitSnapshotJobRequestScheduleConfig : TeaModel {
            /// <summary>
            /// <para>The ID of the pipeline.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>96e8864746a0b6f3</b></b></para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public string PipelineId { get; set; }

        }

        /// <summary>
        /// <para>The snapshot template configuration.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("TemplateConfig")]
        [Validation(Required=false)]
        public SubmitSnapshotJobRequestTemplateConfig TemplateConfig { get; set; }
        public class SubmitSnapshotJobRequestTemplateConfig : TeaModel {
            /// <summary>
            /// <para>The override parameters.</para>
            /// </summary>
            [NameInMap("OverwriteParams")]
            [Validation(Required=false)]
            public SubmitSnapshotJobRequestTemplateConfigOverwriteParams OverwriteParams { get; set; }
            public class SubmitSnapshotJobRequestTemplateConfigOverwriteParams : TeaModel {
                /// <summary>
                /// <para>The threshold for filtering black screen images in the first frame of multi-frame snapshots.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("BlackLevel")]
                [Validation(Required=false)]
                public int? BlackLevel { get; set; }

                /// <summary>
                /// <para>The number of snapshots.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("Count")]
                [Validation(Required=false)]
                public long? Count { get; set; }

                /// <summary>
                /// <para>The frame type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>intra</para>
                /// </summary>
                [NameInMap("FrameType")]
                [Validation(Required=false)]
                public string FrameType { get; set; }

                /// <summary>
                /// <para>The height of the output image.</para>
                /// 
                /// <b>Example:</b>
                /// <para>480</para>
                /// </summary>
                [NameInMap("Height")]
                [Validation(Required=false)]
                public int? Height { get; set; }

                /// <summary>
                /// <para>The snapshot interval. Unit: seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("Interval")]
                [Validation(Required=false)]
                public long? Interval { get; set; }

                /// <summary>
                /// <para>The WebVTT snapshot configuration. Specifies whether to stitch the output.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsSptFrag")]
                [Validation(Required=false)]
                public bool? IsSptFrag { get; set; }

                /// <summary>
                /// <para>The threshold for determining whether a pixel is a black pixel.</para>
                /// 
                /// <b>Example:</b>
                /// <para>70</para>
                /// </summary>
                [NameInMap("PixelBlackThreshold")]
                [Validation(Required=false)]
                public int? PixelBlackThreshold { get; set; }

                /// <summary>
                /// <para>The sprite snapshot configuration.</para>
                /// </summary>
                [NameInMap("SpriteSnapshotConfig")]
                [Validation(Required=false)]
                public SubmitSnapshotJobRequestTemplateConfigOverwriteParamsSpriteSnapshotConfig SpriteSnapshotConfig { get; set; }
                public class SubmitSnapshotJobRequestTemplateConfigOverwriteParamsSpriteSnapshotConfig : TeaModel {
                    /// <summary>
                    /// <para>The height of a single image. Default value: the height of the snapshot output resolution.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>480</para>
                    /// </summary>
                    [NameInMap("CellHeight")]
                    [Validation(Required=false)]
                    public int? CellHeight { get; set; }

                    /// <summary>
                    /// <para>The width of a single image. Default value: the width of the snapshot output resolution.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>720</para>
                    /// </summary>
                    [NameInMap("CellWidth")]
                    [Validation(Required=false)]
                    public int? CellWidth { get; set; }

                    /// <summary>
                    /// <para>The background color.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>#000000</para>
                    /// </summary>
                    [NameInMap("Color")]
                    [Validation(Required=false)]
                    public string Color { get; set; }

                    /// <summary>
                    /// <para>The number of columns for image stitching.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>20</para>
                    /// </summary>
                    [NameInMap("Columns")]
                    [Validation(Required=false)]
                    public int? Columns { get; set; }

                    /// <summary>
                    /// <para>The number of rows for image stitching.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>20</para>
                    /// </summary>
                    [NameInMap("Lines")]
                    [Validation(Required=false)]
                    public int? Lines { get; set; }

                    /// <summary>
                    /// <para>The margin width. Default value: 0. Unit: pixels.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>20</para>
                    /// </summary>
                    [NameInMap("Margin")]
                    [Validation(Required=false)]
                    public int? Margin { get; set; }

                    /// <summary>
                    /// <para>The spacing between images. Default value: 0. Unit: pixels.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>20</para>
                    /// </summary>
                    [NameInMap("Padding")]
                    [Validation(Required=false)]
                    public int? Padding { get; set; }

                }

                /// <summary>
                /// <para>The start time of the snapshot. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000</para>
                /// </summary>
                [NameInMap("Time")]
                [Validation(Required=false)]
                public long? Time { get; set; }

                /// <summary>
                /// <para>The snapshot type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sprite</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The width of the output image.</para>
                /// 
                /// <b>Example:</b>
                /// <para>720</para>
                /// </summary>
                [NameInMap("Width")]
                [Validation(Required=false)]
                public int? Width { get; set; }

            }

            /// <summary>
            /// <para>The ID of the template.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>96e8864746a0b6f3</b></b></para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

        }

        /// <summary>
        /// <para>The custom user data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;test parameter&quot;: &quot;test value&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
