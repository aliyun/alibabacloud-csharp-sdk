// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitDynamicImageJobRequest : TeaModel {
        /// <summary>
        /// <para>The task input.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public SubmitDynamicImageJobRequestInput Input { get; set; }
        public class SubmitDynamicImageJobRequestInput : TeaModel {
            /// <summary>
            /// <para>The input media.</para>
            /// <list type="bullet">
            /// <item><description><para>If Type is set to OSS, specify an OSS URL.</para>
            /// </description></item>
            /// <item><description><para>If Type is set to Media, specify a media asset ID.</para>
            /// </description></item>
            /// </list>
            /// <para>OSS URL format:</para>
            /// <ol>
            /// <item><description><para>oss://bucket/object</para>
            /// </description></item>
            /// <item><description><para>http(s)://bucket.oss-[RegionId].aliyuncs.com/object</para>
            /// </description></item>
            /// </ol>
            /// <para>In the URL, bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the file path.</para>
            /// <remarks>
            /// <para>Before you use the OSS bucket in the URL, add it to IMS <a href="https://help.aliyun.com/document_detail/609918.html">storage management</a>.</para>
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
            /// <item><description><para>OSS: an OSS file URL.</para>
            /// </description></item>
            /// <item><description><para>Media: a media asset ID.</para>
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
        /// <para>The task name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SampleJob</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The task output.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public SubmitDynamicImageJobRequestOutput Output { get; set; }
        public class SubmitDynamicImageJobRequestOutput : TeaModel {
            /// <summary>
            /// <para>The output media. Both OSS URLs and media asset IDs are supported.
            /// OSS URL format:</para>
            /// <list type="bullet">
            /// <item><description>oss://bucket/object</description></item>
            /// <item><description>http(s)://bucket.oss-[regionId].aliyuncs.com/object</description></item>
            /// </list>
            /// <para>In the URL, bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the file path.</para>
            /// <remarks>
            /// <para>Before you use the OSS bucket in the URL, add it to IMS <a href="https://help.aliyun.com/document_detail/609918.html">storage management</a>.</para>
            /// </remarks>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>96e8864746a0b6f3</b></b></para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The output type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>OSS: an OSS file URL.</para>
            /// </description></item>
            /// <item><description><para>Media: a media asset ID.</para>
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
        /// <para>The scheduling configuration.</para>
        /// </summary>
        [NameInMap("ScheduleConfig")]
        [Validation(Required=false)]
        public SubmitDynamicImageJobRequestScheduleConfig ScheduleConfig { get; set; }
        public class SubmitDynamicImageJobRequestScheduleConfig : TeaModel {
            /// <summary>
            /// <para>The pipeline ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para><b><b>96e8864746a0b6f3</b></b></para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public string PipelineId { get; set; }

            /// <summary>
            /// <para>The priority. Valid values: 1 to 10. Default value: 6. A larger value indicates a higher priority.</para>
            /// 
            /// <b>Example:</b>
            /// <para>6</para>
            /// </summary>
            [NameInMap("Priority")]
            [Validation(Required=false)]
            public int? Priority { get; set; }

        }

        /// <summary>
        /// <para>The snapshot template configuration.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("TemplateConfig")]
        [Validation(Required=false)]
        public SubmitDynamicImageJobRequestTemplateConfig TemplateConfig { get; set; }
        public class SubmitDynamicImageJobRequestTemplateConfig : TeaModel {
            /// <summary>
            /// <para>The override parameters.</para>
            /// </summary>
            [NameInMap("OverwriteParams")]
            [Validation(Required=false)]
            public SubmitDynamicImageJobRequestTemplateConfigOverwriteParams OverwriteParams { get; set; }
            public class SubmitDynamicImageJobRequestTemplateConfigOverwriteParams : TeaModel {
                /// <summary>
                /// <para>The animated image format. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>gif</description></item>
                /// <item><description>webp</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>gif</para>
                /// </summary>
                [NameInMap("Format")]
                [Validation(Required=false)]
                public string Format { get; set; }

                /// <summary>
                /// <para>The frame rate. Valid values: 1 to 60.</para>
                /// 
                /// <b>Example:</b>
                /// <para>15</para>
                /// </summary>
                [NameInMap("Fps")]
                [Validation(Required=false)]
                public int? Fps { get; set; }

                /// <summary>
                /// <para>The height of the output animated image. Valid values: 128 to 4096.</para>
                /// 
                /// <b>Example:</b>
                /// <para>720</para>
                /// </summary>
                [NameInMap("Height")]
                [Validation(Required=false)]
                public int? Height { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable auto-rotation (long-short side mode). Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Enables auto-rotation.</description></item>
                /// <item><description><b>false</b>: Disables auto-rotation.</description></item>
                /// </list>
                /// <para>Default value: <b>true</b>.</para>
                /// <remarks>
                /// <para>The width of the transcoding output corresponds to the long side of the input source (the height for portrait videos), and the height corresponds to the short side of the input source (the width for portrait videos).</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("LongShortMode")]
                [Validation(Required=false)]
                public bool? LongShortMode { get; set; }

                /// <summary>
                /// <para>The scan mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>interlaced</b>: interlaced scan.</para>
                /// </description></item>
                /// <item><description><para><b>progressive</b>: progressive scan. This is the default value.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>progressive</para>
                /// </summary>
                [NameInMap("ScanMode")]
                [Validation(Required=false)]
                public string ScanMode { get; set; }

                /// <summary>
                /// <para>The timeline parameters.</para>
                /// </summary>
                [NameInMap("TimeSpan")]
                [Validation(Required=false)]
                public SubmitDynamicImageJobRequestTemplateConfigOverwriteParamsTimeSpan TimeSpan { get; set; }
                public class SubmitDynamicImageJobRequestTemplateConfigOverwriteParamsTimeSpan : TeaModel {
                    /// <summary>
                    /// <para>The duration.</para>
                    /// <list type="bullet">
                    /// <item><description>Format: <c>hh:mm:ss[.SSS]</c> or <c>sssss[.SSS]</c>.</description></item>
                    /// <item><description>Valid values: <c>[00:00:00.000,23:59:59.999]</c> or <c>[0.000,86399.999]</c>.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>01:59:59.999 or 32000.23</para>
                    /// </summary>
                    [NameInMap("Duration")]
                    [Validation(Required=false)]
                    public string Duration { get; set; }

                    /// <summary>
                    /// <para>The tail trimming duration, which specifies the length of time to trim from the end. When this parameter is set, the Duration parameter becomes invalid.</para>
                    /// <list type="bullet">
                    /// <item><description>Format: <c>hh:mm:ss[.SSS]</c> or <c>sssss[.SSS]</c>.</description></item>
                    /// <item><description>Valid values: <c>[00:00:00.000,23:59:59.999]</c> or <c>[0.000,86399.999]</c>.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>01:59:59.999 or 32000.23</para>
                    /// </summary>
                    [NameInMap("End")]
                    [Validation(Required=false)]
                    public string End { get; set; }

                    /// <summary>
                    /// <para>The start time.  </para>
                    /// <list type="bullet">
                    /// <item><description>Format: <c>hh:mm:ss[.SSS]</c> or <c>sssss[.SSS]</c>.</description></item>
                    /// <item><description>Valid values: <c>[00:00:00.000,23:59:59.999]</c> or <c>[0.000,86399.999]</c>.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>01:59:59.999 or 32000.23</para>
                    /// </summary>
                    [NameInMap("Seek")]
                    [Validation(Required=false)]
                    public string Seek { get; set; }

                }

                /// <summary>
                /// <para>The width of the output animated image. Valid values: 128 to 4096.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// </summary>
                [NameInMap("Width")]
                [Validation(Required=false)]
                public int? Width { get; set; }

            }

            /// <summary>
            /// <para>The template ID.</para>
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
        /// <para>{&quot;SampleKey&quot;: &quot;SampleValue&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
