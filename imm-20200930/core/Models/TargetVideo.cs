// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class TargetVideo : TeaModel {
        /// <summary>
        /// <para>Specifies whether to disable video stream generation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Disabled. The output file will not contain a video stream.</description></item>
        /// <item><description>false (default): Not disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DisableVideo")]
        [Validation(Required=false)]
        public bool? DisableVideo { get; set; }

        /// <summary>
        /// <para>The video processing parameters. This parameter is invalid when the <b>TranscodeVideo</b> parameter is null or <b>TranscodeVideo.Codec</b> is set to copy.</para>
        /// <remarks>
        /// <para>This parameter is not supported when the API is GenerateVideoPlaylist.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("FilterVideo")]
        [Validation(Required=false)]
        public TargetVideoFilterVideo FilterVideo { get; set; }
        public class TargetVideoFilterVideo : TeaModel {
            /// <summary>
            /// <para>Blurs a rectangular area of the video to remove logos or station icons.</para>
            /// </summary>
            [NameInMap("Delogos")]
            [Validation(Required=false)]
            public List<TargetVideoFilterVideoDelogos> Delogos { get; set; }
            public class TargetVideoFilterVideoDelogos : TeaModel {
                /// <summary>
                /// <para>The duration of the mosaic, in seconds. The default value lasts until the end of the video.</para>
                /// 
                /// <b>Example:</b>
                /// <para>15</para>
                /// </summary>
                [NameInMap("Duration")]
                [Validation(Required=false)]
                public double? Duration { get; set; }

                /// <summary>
                /// <para>The meanings vary based on whether the value is an integer or a decimal:</para>
                /// <list type="bullet">
                /// <item><description>0 (default): Both the offset in pixels and the ratio of the horizontal offset to the output resolution height are 0.</description></item>
                /// <item><description>Integer: Indicates the offset in pixels (px). Valid values: [1,4096].</description></item>
                /// <item><description>Decimal: Indicates the ratio of the horizontal offset to the output resolution height. Valid values: (0,1).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Dx")]
                [Validation(Required=false)]
                public float? Dx { get; set; }

                /// <summary>
                /// <para>The default value is 0. The meanings vary based on whether the value is an integer or a decimal:</para>
                /// <list type="bullet">
                /// <item><description>0 (default): Both the offset in pixels and the ratio of the vertical offset to the output resolution height are 0.</description></item>
                /// <item><description>Integer: Indicates the offset in pixels (px). Valid values: [1,4096].</description></item>
                /// <item><description>Decimal: Indicates the ratio of the vertical offset to the output resolution height. Valid values: (0,1).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Dy")]
                [Validation(Required=false)]
                public float? Dy { get; set; }

                /// <summary>
                /// <para>The height of the mosaic. The default value is the decimal 1.0, which indicates that the mosaic fills the height of the output video. The meanings vary based on whether the value is an integer or a decimal:</para>
                /// <list type="bullet">
                /// <item><description>Integer: Indicates the height in pixels (px). Valid values: [1,4096].</description></item>
                /// <item><description>Decimal: Indicates the ratio relative to the height of the output video resolution. Valid values: (0,1).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>40</para>
                /// </summary>
                [NameInMap("Height")]
                [Validation(Required=false)]
                public float? Height { get; set; }

                /// <summary>
                /// <para>The reference position for adding the mosaic. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>topleft (default): Top left</description></item>
                /// <item><description>topright: Top right</description></item>
                /// <item><description>bottomright: Bottom right</description></item>
                /// <item><description>bottomleft: Bottom left</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>topleft</para>
                /// </summary>
                [NameInMap("ReferPos")]
                [Validation(Required=false)]
                public string ReferPos { get; set; }

                /// <summary>
                /// <para>The start time for adding the mosaic, in seconds. The default value is the start time of the video.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("StartTime")]
                [Validation(Required=false)]
                public double? StartTime { get; set; }

                /// <summary>
                /// <para>The width of the mosaic. The default value is the decimal 1.0, which indicates that the mosaic fills the width of the output video. The meanings vary based on whether the value is an integer or a decimal:</para>
                /// <list type="bullet">
                /// <item><description>Integer: Indicates the width in pixels (px). Valid values: [1,4096].</description></item>
                /// <item><description>Decimal: Indicates the ratio relative to the width of the output video resolution. Valid values: (0,1).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("Width")]
                [Validation(Required=false)]
                public float? Width { get; set; }

            }

            /// <summary>
            /// <para>The video desensitization configuration.</para>
            /// <remarks>
            /// <para>Notice: </para>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>Applies only to the CreateMediaConvertTask API.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("Desensitization")]
            [Validation(Required=false)]
            public TargetVideoFilterVideoDesensitization Desensitization { get; set; }
            public class TargetVideoFilterVideoDesensitization : TeaModel {
                /// <summary>
                /// <para>The face desensitization configuration.</para>
                /// <remarks>
                /// <para>This feature is in public preview. If you encounter any issues, join the DingTalk group for feedback. For the DingTalk group ID, see <a href="https://help.aliyun.com/document_detail/84454.html">Contact us</a>.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("Face")]
                [Validation(Required=false)]
                public TargetVideoFilterVideoDesensitizationFace Face { get; set; }
                public class TargetVideoFilterVideoDesensitizationFace : TeaModel {
                    /// <summary>
                    /// <para>The blur radius. Valid values: 1 to 100. Generally, a larger value results in a more blurred area.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("BlurRadius")]
                    [Validation(Required=false)]
                    public int? BlurRadius { get; set; }

                    /// <summary>
                    /// <para>The face confidence threshold, which is used to set the lower limit of confidence for face recognition. If the confidence value of a recognized face is less than this threshold, the face is not desensitized.</para>
                    /// <list type="bullet">
                    /// <item><description>Valid values: 0.0 to 1.0.</description></item>
                    /// <item><description>Default value: 0.0, which indicates that confidence filtering is not performed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.4</para>
                    /// </summary>
                    [NameInMap("Confidence")]
                    [Validation(Required=false)]
                    public float? Confidence { get; set; }

                    /// <summary>
                    /// <para>The minimum face size threshold, which is used to set the minimum size of faces to be desensitized. If the width or height of a recognized face is less than this threshold, the face is not desensitized. Unit: pixels. Default value: 0, which indicates that the face size is not limited.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("MinSize")]
                    [Validation(Required=false)]
                    public int? MinSize { get; set; }

                    /// <summary>
                    /// <para>The scaling ratio of the detection box. Valid values: 0.1 to 5.0. The width and height of the detection box are scaled simultaneously based on the center of the detection box.
                    /// • &gt; 1.0: Expands the blurred area.
                    /// • &lt; 1.0: Shrinks the blurred area.
                    /// • = 1.0: Uses the original detection box.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.0</para>
                    /// </summary>
                    [NameInMap("ScaleRatio")]
                    [Validation(Required=false)]
                    public float? ScaleRatio { get; set; }

                    /// <summary>
                    /// <para>The transparency of the blurred area and the edge feathering intensity. Valid values: 0.0 to 1.0.
                    /// • 0.0: Displays the full blur effect.
                    /// • 1.0: Does not perform blurring and displays only the original image.
                    /// • 0.0 to 1.0: A larger value indicates a higher proportion of the original image, a smaller actual blur radius, and generally a larger edge feathering range.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.0</para>
                    /// </summary>
                    [NameInMap("Transparency")]
                    [Validation(Required=false)]
                    public float? Transparency { get; set; }

                }

                /// <summary>
                /// <para>The license plate desensitization configuration.</para>
                /// <remarks>
                /// <para>This feature is in public preview. If you encounter any issues, join the DingTalk group for feedback. For the DingTalk group ID, see <a href="https://help.aliyun.com/document_detail/84454.html">Contact us</a>.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("LicensePlate")]
                [Validation(Required=false)]
                public TargetVideoFilterVideoDesensitizationLicensePlate LicensePlate { get; set; }
                public class TargetVideoFilterVideoDesensitizationLicensePlate : TeaModel {
                    /// <summary>
                    /// <para>The blur radius. Valid values: 1 to 100. Generally, a larger value results in a more blurred area.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("BlurRadius")]
                    [Validation(Required=false)]
                    public int? BlurRadius { get; set; }

                    /// <summary>
                    /// <para>The license plate confidence threshold, which is used to set the lower limit of confidence for license plate recognition. If the confidence value of a recognized license plate is less than this threshold, the license plate is not desensitized.</para>
                    /// <list type="bullet">
                    /// <item><description>Valid values: 0.0 to 1.0.</description></item>
                    /// <item><description>Default value: 0.0, which indicates that confidence filtering is not performed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.4</para>
                    /// </summary>
                    [NameInMap("Confidence")]
                    [Validation(Required=false)]
                    public float? Confidence { get; set; }

                    /// <summary>
                    /// <para>The minimum license plate size threshold, which is used to set the minimum size of license plates to be desensitized. If the width or height of a recognized license plate is less than this threshold, the license plate is not desensitized. Unit: pixels. Default value: 0, which indicates that the license plate size is not limited.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("MinSize")]
                    [Validation(Required=false)]
                    public int? MinSize { get; set; }

                    /// <summary>
                    /// <para>The scaling ratio of the detection box. Valid values: 0.1 to 5.0. The width and height of the detection box are scaled simultaneously based on the center of the detection box.
                    /// • &gt; 1.0: Expands the blurred area.
                    /// • &lt; 1.0: Shrinks the blurred area.
                    /// • = 1.0: Uses the original detection box.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.0</para>
                    /// </summary>
                    [NameInMap("ScaleRatio")]
                    [Validation(Required=false)]
                    public float? ScaleRatio { get; set; }

                    /// <summary>
                    /// <para>The transparency of the blurred area and the edge feathering intensity. Valid values: 0.0 to 1.0.
                    /// • 0.0: Displays the full blur effect.
                    /// • 1.0: Does not perform blurring and displays only the original image.
                    /// • 0.0 to 1.0: A larger value indicates a higher proportion of the original image, a smaller actual blur radius, and generally a larger edge feathering range.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.0</para>
                    /// </summary>
                    [NameInMap("Transparency")]
                    [Validation(Required=false)]
                    public float? Transparency { get; set; }

                }

            }

            /// <summary>
            /// <para>The video playback speed setting. Valid values: [0.5,1.0]. The default value is 1.0.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>The ratio of the default playback speed of the transcoded media file to that of the source media file. This is not speed-adjusted transcoding.
            /// Notice:</description></item>
            /// </list>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>Applies only to the CreateMediaConvertTask API.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1.0</para>
            /// </summary>
            [NameInMap("Speed")]
            [Validation(Required=false)]
            public float? Speed { get; set; }

            /// <summary>
            /// <para>The super resolution configuration.</para>
            /// </summary>
            [NameInMap("SuperResolution")]
            [Validation(Required=false)]
            public TargetVideoFilterVideoSuperResolution SuperResolution { get; set; }
            public class TargetVideoFilterVideoSuperResolution : TeaModel {
                /// <summary>
                /// <para>The super resolution strength. Valid values: low, medium, and high.</para>
                /// 
                /// <b>Example:</b>
                /// <para>medium</para>
                /// </summary>
                [NameInMap("Strength")]
                [Validation(Required=false)]
                public string Strength { get; set; }

                /// <summary>
                /// <para>The super resolution type. Valid values: basement and enhancement.</para>
                /// 
                /// <b>Example:</b>
                /// <para>enhancement</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The list of video watermarks.</para>
            /// </summary>
            [NameInMap("Watermarks")]
            [Validation(Required=false)]
            public List<TargetVideoFilterVideoWatermarks> Watermarks { get; set; }
            public class TargetVideoFilterVideoWatermarks : TeaModel {
                /// <summary>
                /// <para>The border color of the text watermark. The format is #RRGGBB. The default value is #000000. Values such as &quot;red&quot; and &quot;green&quot; are also supported.</para>
                /// <remarks>
                /// <para>Notice:  This parameter takes effect only when the <c>Type</c> parameter is set to <c>text</c>.</notice></para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>red</para>
                /// </summary>
                [NameInMap("BorderColor")]
                [Validation(Required=false)]
                public string BorderColor { get; set; }

                /// <summary>
                /// <para>The border width of the text watermark, in pixels (px). The value must be an integer. Valid values: [0,4096]. The default value is 0.</para>
                /// <remarks>
                /// <para>Notice:  This parameter takes effect only when the <c>Type</c> parameter is set to <c>text</c>.</notice></para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("BorderWidth")]
                [Validation(Required=false)]
                public int? BorderWidth { get; set; }

                /// <summary>
                /// <para>The content of the text watermark. The default value is empty.</para>
                /// <remarks>
                /// <para>Notice:  This parameter takes effect only when the <c>Type</c> parameter is set to <c>text</c>.</notice></para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The duration of the watermark, in seconds. The default value lasts until the end of the video.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Duration")]
                [Validation(Required=false)]
                public double? Duration { get; set; }

                /// <summary>
                /// <para>The meanings vary based on whether the value is an integer or a decimal:</para>
                /// <list type="bullet">
                /// <item><description>0 (default): Both the offset in pixels and the ratio of the horizontal offset to the output resolution height are 0.</description></item>
                /// <item><description>Integer: Indicates the offset in pixels (px). Valid values: [1,4096].</description></item>
                /// <item><description>Decimal: Indicates the ratio of the horizontal offset to the output resolution height. Valid values: (0,1).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Dx")]
                [Validation(Required=false)]
                public float? Dx { get; set; }

                /// <summary>
                /// <para>The meanings vary based on whether the value is an integer or a decimal:</para>
                /// <list type="bullet">
                /// <item><description>0 (default): Both the offset in pixels and the ratio of the vertical offset to the output resolution height are 0.</description></item>
                /// <item><description>Integer: Indicates the offset in pixels (px). Valid values: [1,4096].</description></item>
                /// <item><description>Decimal: Indicates the ratio of the vertical offset to the output resolution height. Valid values: (0,1).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Dy")]
                [Validation(Required=false)]
                public float? Dy { get; set; }

                /// <summary>
                /// <para>The font transparency of the text watermark. Valid values: (0,1]. The default value is 1, which indicates completely opaque.</para>
                /// <remarks>
                /// <para>Notice:  This parameter takes effect only when the <c>Type</c> parameter is set to <c>text</c>.</notice></para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>0.8</para>
                /// </summary>
                [NameInMap("FontApha")]
                [Validation(Required=false)]
                public float? FontApha { get; set; }

                /// <summary>
                /// <para>The font color of the text watermark. The format is #RRGGBB. The default value is #000000. Values such as &quot;red&quot; and &quot;green&quot; are also supported.</para>
                /// <remarks>
                /// <para>Notice:  This parameter takes effect only when the <c>Type</c> parameter is set to <c>text</c>.</notice></para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>red</para>
                /// </summary>
                [NameInMap("FontColor")]
                [Validation(Required=false)]
                public string FontColor { get; set; }

                /// <summary>
                /// <para>The font name of the text watermark. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>SourceHanSans-Regular (default)</description></item>
                /// <item><description>SourceHanSans-Bold</description></item>
                /// <item><description>SourceHanSerif-Regular</description></item>
                /// <item><description>SourceHanSerif-Bold<remarks>
                /// <para>Notice:  This parameter takes effect only when the <c>Type</c> parameter is set to <c>text</c>.</notice></para>
                /// </remarks>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>SourceHanSans-Bold</para>
                /// </summary>
                [NameInMap("FontName")]
                [Validation(Required=false)]
                public string FontName { get; set; }

                /// <summary>
                /// <para>The font size of the text watermark. The default value is 16. The value must be an integer. Valid values: (4,120).</para>
                /// <remarks>
                /// <para>Notice:  This parameter takes effect only when the <c>Type</c> parameter is set to <c>text</c>.</notice></para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>18</para>
                /// </summary>
                [NameInMap("FontSize")]
                [Validation(Required=false)]
                public int? FontSize { get; set; }

                /// <summary>
                /// <para>The height of the watermark image. The default value is the height of the original watermark image. The meanings vary based on whether the value is an integer or a decimal:</para>
                /// <list type="bullet">
                /// <item><description>Integer: Indicates the height in pixels (px). Valid values: [1,4096].</description></item>
                /// <item><description>Decimal: Indicates the ratio relative to the height of the output video resolution. Valid values: (0,1).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>40</para>
                /// </summary>
                [NameInMap("Height")]
                [Validation(Required=false)]
                public float? Height { get; set; }

                /// <summary>
                /// <para>The reference position for adding the watermark. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>topleft (default): Top left</description></item>
                /// <item><description>topright: Top right</description></item>
                /// <item><description>bottomright: Bottom right</description></item>
                /// <item><description>bottomleft: Bottom left</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>topleft</para>
                /// </summary>
                [NameInMap("ReferPos")]
                [Validation(Required=false)]
                public string ReferPos { get; set; }

                /// <summary>
                /// <para>The start time for adding the watermark, in seconds. The default value is the start time of the video.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("StartTime")]
                [Validation(Required=false)]
                public double? StartTime { get; set; }

                /// <summary>
                /// <para>The watermark type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>text (default): Text watermark.</description></item>
                /// <item><description>file: Image or animated image watermark.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>text</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The OSS URL of the watermark file. Supported formats are PNG and MOV.
                /// The OSS URL format is <c>oss://&lt;bucket&gt;/&lt;object&gt;</c>, where <c>&lt;bucket&gt;</c> is the name of the OSS bucket that resides in the same region as the current project, and <c>&lt;object&gt;</c> is the full path of the file including the file name extension.</para>
                /// <remarks>
                /// <para>Notice:  This parameter takes effect only when the <c>Type</c> parameter is set to <c>file</c>.</notice></para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>oss://test-bucket/watermark.jpg</para>
                /// </summary>
                [NameInMap("URI")]
                [Validation(Required=false)]
                public string URI { get; set; }

                /// <summary>
                /// <para>The width of the watermark image. The default value is the width of the original watermark image. The meanings vary based on whether the value is an integer or a decimal:</para>
                /// <list type="bullet">
                /// <item><description>Integer: Indicates the width in pixels (px). Valid values: [1,4096].</description></item>
                /// <item><description>Decimal: Indicates the ratio relative to the width of the output video resolution. Valid values: (0,1).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>80</para>
                /// </summary>
                [NameInMap("Width")]
                [Validation(Required=false)]
                public float? Width { get; set; }

            }

        }

        /// <summary>
        /// <para>The list of video stream index numbers in the source file to be processed. A null value (default) indicates that the video stream with the smallest index number (the first video stream) is processed. An index number greater than 100 indicates that all video streams are processed.</para>
        /// <list type="bullet">
        /// <item><description>Example: <c>[0,1]</c> processes the video streams with index numbers 0 and 1. <c>[1]</c> processes the video stream with index number 1. <c>[101]</c> processes all video streams.<remarks>
        /// <para>Only video streams with existing index numbers are processed. If a video stream corresponding to an index number does not exist, the index number is ignored.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </summary>
        [NameInMap("Stream")]
        [Validation(Required=false)]
        public List<int?> Stream { get; set; }

        /// <summary>
        /// <para>The video transcoding parameters. A null value indicates that video processing is disabled, and the output file will not contain a video stream.</para>
        /// <remarks>
        /// <para>Do not disable video processing by setting this parameter to a null value.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("TranscodeVideo")]
        [Validation(Required=false)]
        public TargetVideoTranscodeVideo TranscodeVideo { get; set; }
        public class TargetVideoTranscodeVideo : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable adaptive long and short sides. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Yes. In this case, the format of the <b>Resolution</b> parameter is <c>Long sidexShort side</c>.</description></item>
            /// <item><description>false (default): No. In this case, the format of the <b>Resolution</b> parameter is <c>WidthxHeight</c>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("AdaptiveResolutionDirection")]
            [Validation(Required=false)]
            public bool? AdaptiveResolutionDirection { get; set; }

            /// <summary>
            /// <para>The number of consecutive B-frames. The default value is 3.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("BFrames")]
            [Validation(Required=false)]
            public int? BFrames { get; set; }

            /// <summary>
            /// <para>The bitrate of the video stream, in bit/s.</para>
            /// <remarks>
            /// <para>This parameter is mutually exclusive with <b>CRF</b>. If both this parameter and the <b>CRF</b> parameter are null, the video is encoded with the <b>CRF</b> parameter set to 23.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>128000</para>
            /// </summary>
            [NameInMap("Bitrate")]
            [Validation(Required=false)]
            public int? Bitrate { get; set; }

            /// <summary>
            /// <para>The video bitrate option. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>fixed: Always uses the specified target video bitrate.</description></item>
            /// <item><description>adaptive: Uses the source video bitrate if it is lower than the specified target video bitrate.</description></item>
            /// <item><description>fall: Returns a failure if the source video bitrate is lower than the specified target video bitrate.
            /// Default values:</description></item>
            /// <item><description>When the API is CreateMediaConvert, the default value is fixed.</description></item>
            /// <item><description>When the API is GenerateVideoPlaylist, the default value is adaptive.<remarks>
            /// <para>This parameter must be set together with the <b>Bitrate</b> parameter.</para>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>fixed</para>
            /// </summary>
            [NameInMap("BitrateOption")]
            [Validation(Required=false)]
            public string BitrateOption { get; set; }

            /// <summary>
            /// <para>The decode buffer size for variable bitrate, in bps.</para>
            /// <remarks>
            /// <para>This parameter is valid only when used together with the <b>CRF</b> parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>4000000</para>
            /// </summary>
            [NameInMap("BufferSize")]
            [Validation(Required=false)]
            public int? BufferSize { get; set; }

            /// <summary>
            /// <para>Specifies the constant quality mode. This parameter is mutually exclusive with the <b>Bitrate</b> parameter. Valid values: [0,51]. A larger value indicates lower video quality. The recommended value range is [18,38].</para>
            /// 
            /// <b>Example:</b>
            /// <para>18</para>
            /// </summary>
            [NameInMap("CRF")]
            [Validation(Required=false)]
            public float? CRF { get; set; }

            /// <summary>
            /// <para>The video codec format. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>When the API is CreateMediaConvert: copy (default), h264, h265, and vp9.
            /// <warning>When this parameter is set to copy, the video streams to be processed are directly copied to the output file, and the other parameters under <b>TranscodeVideo</b> become invalid. The copy value cannot be used for video concatenation and is typically used in remuxing scenarios.</warning></description></item>
            /// <item><description>When the API is GenerateVideoPlaylist: h264 (default) and h265.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>h264</para>
            /// </summary>
            [NameInMap("Codec")]
            [Validation(Required=false)]
            public string Codec { get; set; }

            /// <summary>
            /// <para>The video frame rate. The default value is the same as that of the source video.</para>
            /// 
            /// <b>Example:</b>
            /// <para>25</para>
            /// </summary>
            [NameInMap("FrameRate")]
            [Validation(Required=false)]
            public float? FrameRate { get; set; }

            /// <summary>
            /// <para>The frame rate option. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>fixed: Always uses the specified target video frame rate.</description></item>
            /// <item><description>adaptive: Uses the source video frame rate if it is lower than the specified target video frame rate.</description></item>
            /// <item><description>fall: Returns a failure if the source video frame rate is lower than the specified target video frame rate.
            /// Default values:</description></item>
            /// <item><description>When the API is CreateMediaConvert, the default value is fixed.</description></item>
            /// <item><description>When the API is GenerateVideoPlaylist, the default value is adaptive.<remarks>
            /// <para>This parameter must be set together with the <b>FrameRate</b> parameter.</para>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>fixed</para>
            /// </summary>
            [NameInMap("FrameRateOption")]
            [Validation(Required=false)]
            public string FrameRateOption { get; set; }

            /// <summary>
            /// <para>The number of frames between keyframes. The default value is 150.</para>
            /// <remarks>
            /// <para>This parameter is not supported when the API is GenerateVideoPlaylist.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("GOPSize")]
            [Validation(Required=false)]
            public int? GOPSize { get; set; }

            /// <summary>
            /// <para>The maximum bitrate limit for variable bitrate. When using this parameter, specify the BufferSize parameter.</para>
            /// <remarks>
            /// <para>This parameter is valid only when used together with the <b>CRF</b> parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>128000</para>
            /// </summary>
            [NameInMap("MaxBitrate")]
            [Validation(Required=false)]
            public int? MaxBitrate { get; set; }

            /// <summary>
            /// <para>The pixel format. The default value is the same as that of the source video. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>yuv420p</description></item>
            /// <item><description>yuv422p</description></item>
            /// <item><description>yuv444p</description></item>
            /// <item><description>yuv420p10le</description></item>
            /// <item><description>yuv422p10le</description></item>
            /// <item><description>yuv444p10le</description></item>
            /// <item><description>yuva420p<remarks>
            /// <para>The yuva420p value is available only when the API is CreateMediaConvert and the <b>Codec</b> parameter is set to vp9.</para>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>yuv420p</para>
            /// </summary>
            [NameInMap("PixelFormat")]
            [Validation(Required=false)]
            public string PixelFormat { get; set; }

            /// <summary>
            /// <para>The number of reference frames. The default value is 2.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Refs")]
            [Validation(Required=false)]
            public int? Refs { get; set; }

            /// <summary>
            /// <para>The resolution of the output video. The format is <c>WidthxHeight</c>. The default value is the same as the playback resolution of the source video. You can configure both width and height, or configure only the width or height. You can also configure the long and short sides together or configure only the long or short side in combination with the <b>AdaptiveResolutionDirection</b> parameter. The value range for a single side is (0,4096].</para>
            /// <list type="bullet">
            /// <item><description>Example 1: If <b>AdaptiveResolutionDirection</b> is false, <c>1280x720</c> sets the width to 1280 and the height to 720. <c>1280x</c> sets the width to 1280 and keeps the height the same as the source video. <c>x720</c> sets the height to 720 and keeps the width the same as the source video.</description></item>
            /// <item><description>Example 2: If <b>AdaptiveResolutionDirection</b> is true, <c>1280x720</c> sets the long side to 1280 and the short side to 720. <c>1280x</c> sets the long side to 1280 and keeps the short side the same as the source video. <c>x720</c> sets the short side to 720 and keeps the long side the same as the source video.<remarks>
            /// <para>If the source video contains rotation information, the width, height, long side, and short side are determined based on the rotated state, which is the playback resolution.</para>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>640x480</para>
            /// </summary>
            [NameInMap("Resolution")]
            [Validation(Required=false)]
            public string Resolution { get; set; }

            /// <summary>
            /// <para>The resolution option. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>fixed: Always uses the specified target video resolution.</description></item>
            /// <item><description>adaptive: Uses the source video resolution if its area is smaller than the area of the specified target video resolution.</description></item>
            /// <item><description>fall: Returns a failure if the area of the source video resolution is smaller than the area of the specified target video resolution.
            /// Default values:</description></item>
            /// <item><description>When the API is CreateMediaConvert, the default value is fixed.</description></item>
            /// <item><description>When the API is GenerateVideoPlaylist, the default value is adaptive.<remarks>
            /// <para>This parameter must be set together with the <b>Resolution</b> parameter.</para>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>fixed</para>
            /// </summary>
            [NameInMap("ResolutionOption")]
            [Validation(Required=false)]
            public string ResolutionOption { get; set; }

            /// <summary>
            /// <para>The clockwise rotation angle of the video. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0 (default)</description></item>
            /// <item><description>90</description></item>
            /// <item><description>180</description></item>
            /// <item><description>270</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>90</para>
            /// </summary>
            [NameInMap("Rotation")]
            [Validation(Required=false)]
            public int? Rotation { get; set; }

            /// <summary>
            /// <para>The scaling mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>stretch (default): Fixes the width and height or the long and short sides, and forcibly scales and stretches the video to fill the blank areas.</description></item>
            /// <item><description>crop: Scales the video proportionally to the minimum resolution that extends beyond the specified width and height or long and short sides, and then crops the excess part from the center.</description></item>
            /// <item><description>fill: Scales the video proportionally to the maximum resolution within the specified width and height or long and short sides, and then fills the blank areas with black from the center.</description></item>
            /// <item><description>fit: Scales the video proportionally to the maximum resolution within the specified width and height or long and short sides.<remarks>
            /// <para>This parameter must be set together with the <b>Resolution</b> parameter.</para>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>crop</para>
            /// </summary>
            [NameInMap("ScaleType")]
            [Validation(Required=false)]
            public string ScaleType { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the narrowband HD mode. Valid values:
            /// 0: Default value, which indicates that the mode is disabled.
            /// 1: Transcodes the video in narrowband HD mode.</para>
            /// <remarks>
            /// <para>For optimal results, use the officially recommended Bitrate or CRF parameter for video transcoding in narrowband HD mode.</para>
            /// <para>Notice: Narrowband HD supports only the H.264 and H.265 formats, and only supports yuv420p and 8-bit color depth. It does not support multi-destination video transcoding output or video concatenation. For more information, see <a href="https://help.aliyun.com/document_detail/2984556.html">Narrowband HD product introduction</a>.
            /// </notice></para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("VideoSlim")]
            [Validation(Required=false)]
            public int? VideoSlim { get; set; }

        }

    }

}
