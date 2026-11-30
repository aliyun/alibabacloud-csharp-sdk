// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitTranscodeJobRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure request idempotency.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>12e8864746a0a398</b></b></para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The input group of the job. A single input indicates a transcoding job. Multiple inputs indicate an audio and video stream merging job.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>job-name</para>
        /// </summary>
        [NameInMap("InputGroup")]
        [Validation(Required=false)]
        public List<SubmitTranscodeJobRequestInputGroup> InputGroup { get; set; }
        public class SubmitTranscodeJobRequestInputGroup : TeaModel {
            /// <summary>
            /// <para>The input stream path.</para>
            /// <list type="bullet">
            /// <item><description>This parameter takes effect only when Type is set to Media. It allows you to select a specific file under the media asset as the input. </description></item>
            /// <item><description>The system checks whether the InputUrl exists under the media asset.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>oss://bucket/path/to/video.mp4</para>
            /// </summary>
            [NameInMap("InputUrl")]
            [Validation(Required=false)]
            public string InputUrl { get; set; }

            /// <summary>
            /// <para>The media value.</para>
            /// <list type="bullet">
            /// <item><description><para>If Type is set to OSS, this parameter specifies a URL. Both the OSS and HTTP protocols are supported.</para>
            /// <remarks>
            /// <para>The OSS bucket in the URL must be added to the <a href="https://help.aliyun.com/document_detail/609918.html">Storage Management</a> module of IMS before use.</para>
            /// </remarks>
            /// </description></item>
            /// <item><description><para>If Type is set to Media, this parameter specifies a media asset ID.</para>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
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
            /// <item><description>OSS: OSS file</description></item>
            /// <item><description>Media: media asset ID</description></item>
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
        /// <para>The name of the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>job-name</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The task output group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-data</para>
        /// </summary>
        [NameInMap("OutputGroup")]
        [Validation(Required=false)]
        public List<SubmitTranscodeJobRequestOutputGroup> OutputGroup { get; set; }
        public class SubmitTranscodeJobRequestOutputGroup : TeaModel {
            /// <summary>
            /// <para>The output media configuration.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Output")]
            [Validation(Required=false)]
            public SubmitTranscodeJobRequestOutputGroupOutput Output { get; set; }
            public class SubmitTranscodeJobRequestOutputGroupOutput : TeaModel {
                /// <summary>
                /// <para>The media value.</para>
                /// <list type="bullet">
                /// <item><description><para>If Type is set to OSS, this parameter specifies a URL. Both the OSS and HTTP protocols are supported.</para>
                /// <remarks>
                /// <para>The OSS bucket in the URL must be added to the <a href="https://help.aliyun.com/document_detail/609918.html">Storage Management</a> module of IMS before use.</para>
                /// </remarks>
                /// </description></item>
                /// <item><description><para>If Type is set to Media, this parameter specifies a media asset ID.</para>
                /// </description></item>
                /// </list>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>oss://bucket/path/to/video.mp4</para>
                /// </summary>
                [NameInMap("Media")]
                [Validation(Required=false)]
                public string Media { get; set; }

                /// <summary>
                /// <para>The output stream path. This parameter takes effect only when Type is set to Media, allowing you to select a specific file under the media asset as the output. Supported placeholders:</para>
                /// <list type="bullet">
                /// <item><description>{MediaId}: the media asset ID.</description></item>
                /// <item><description>{JobId}: the transcoding subtask ID.</description></item>
                /// <item><description>{MediaBucket}: the bucket where the media asset ID is located.</description></item>
                /// <item><description>{ExtName}: the file name extension, which is the output format of the transcoding template.</description></item>
                /// <item><description>{DestMd5}: the MD5 hash value of the transcoded output file.<remarks>
                /// <ol>
                /// <item><description>This parameter must contain the {MediaId} and {JobId} placeholders.</description></item>
                /// <item><description>The output bucket must be the same as the bucket where the media asset ID is located.</description></item>
                /// </ol>
                /// </remarks>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>oss://bucket/path/to/{MediaId}/{JobId}.mp4</para>
                /// </summary>
                [NameInMap("OutputUrl")]
                [Validation(Required=false)]
                public string OutputUrl { get; set; }

                /// <summary>
                /// <para>The media object type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>OSS: OSS file</description></item>
                /// <item><description>Media: media asset ID</description></item>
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
            /// <para>The task processing configuration.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("ProcessConfig")]
            [Validation(Required=false)]
            public SubmitTranscodeJobRequestOutputGroupProcessConfig ProcessConfig { get; set; }
            public class SubmitTranscodeJobRequestOutputGroupProcessConfig : TeaModel {
                /// <summary>
                /// <para>The multi-input stream mixing configuration.</para>
                /// </summary>
                [NameInMap("CombineConfigs")]
                [Validation(Required=false)]
                public List<SubmitTranscodeJobRequestOutputGroupProcessConfigCombineConfigs> CombineConfigs { get; set; }
                public class SubmitTranscodeJobRequestOutputGroupProcessConfigCombineConfigs : TeaModel {
                    /// <summary>
                    /// <para>The audio stream index.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0 or exclude</para>
                    /// </summary>
                    [NameInMap("AudioIndex")]
                    [Validation(Required=false)]
                    public string AudioIndex { get; set; }

                    /// <summary>
                    /// <para>The duration of the input stream. Default value: the video duration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>20.0</para>
                    /// </summary>
                    [NameInMap("Duration")]
                    [Validation(Required=false)]
                    public double? Duration { get; set; }

                    /// <summary>
                    /// <para>The start time of the input stream. Default value: 0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.0</para>
                    /// </summary>
                    [NameInMap("Start")]
                    [Validation(Required=false)]
                    public double? Start { get; set; }

                    /// <summary>
                    /// <para>The video stream index.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0 or exclude</para>
                    /// </summary>
                    [NameInMap("VideoIndex")]
                    [Validation(Required=false)]
                    public string VideoIndex { get; set; }

                }

                /// <summary>
                /// <para>The encryption configuration.</para>
                /// </summary>
                [NameInMap("Encryption")]
                [Validation(Required=false)]
                public SubmitTranscodeJobRequestOutputGroupProcessConfigEncryption Encryption { get; set; }
                public class SubmitTranscodeJobRequestOutputGroupProcessConfigEncryption : TeaModel {
                    /// <summary>
                    /// <para>The ciphertext of the standard encryption key.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>MTYi00NDU0LTg5O****</para>
                    /// </summary>
                    [NameInMap("CipherText")]
                    [Validation(Required=false)]
                    public string CipherText { get; set; }

                    /// <summary>
                    /// <para>The decryption service URL for standard encryption.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://sample.com/path?CipherText=MTYi00NDU0LTg5O">https://sample.com/path?CipherText=MTYi00NDU0LTg5O</a>****</para>
                    /// </summary>
                    [NameInMap("DecryptKeyUri")]
                    [Validation(Required=false)]
                    public string DecryptKeyUri { get; set; }

                    /// <summary>
                    /// <para>The encryption type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>PrivateEncryption: Alibaba Cloud proprietary encryption.</description></item>
                    /// <item><description>HLSEncryption: HLS standard encryption.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PrivateEncryption</para>
                    /// </summary>
                    [NameInMap("EncryptType")]
                    [Validation(Required=false)]
                    public string EncryptType { get; set; }

                    /// <summary>
                    /// <para>The key service type for standard encryption. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>KMS</description></item>
                    /// <item><description>Base64</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>KMS</para>
                    /// </summary>
                    [NameInMap("KeyServiceType")]
                    [Validation(Required=false)]
                    public string KeyServiceType { get; set; }

                }

                /// <summary>
                /// <para>The image watermark settings.</para>
                /// </summary>
                [NameInMap("ImageWatermarks")]
                [Validation(Required=false)]
                public List<SubmitTranscodeJobRequestOutputGroupProcessConfigImageWatermarks> ImageWatermarks { get; set; }
                public class SubmitTranscodeJobRequestOutputGroupProcessConfigImageWatermarks : TeaModel {
                    /// <summary>
                    /// <para>The override parameters. If specified, these parameters override the corresponding parameters in the template.</para>
                    /// </summary>
                    [NameInMap("OverwriteParams")]
                    [Validation(Required=false)]
                    public SubmitTranscodeJobRequestOutputGroupProcessConfigImageWatermarksOverwriteParams OverwriteParams { get; set; }
                    public class SubmitTranscodeJobRequestOutputGroupProcessConfigImageWatermarksOverwriteParams : TeaModel {
                        /// <summary>
                        /// <para>The horizontal offset of the watermark image relative to the output video. Default value: 0. The value can be in one of the following formats:</para>
                        /// <list type="bullet">
                        /// <item><description>Integer: The offset in pixels.<list type="bullet">
                        /// <item><description>Valid values: [8, 4096].</description></item>
                        /// <item><description>Unit: px.</description></item>
                        /// </list>
                        /// </description></item>
                        /// <item><description>Decimal: The ratio of the horizontal offset to the width of the output resolution.<list type="bullet">
                        /// <item><description>Valid values: (0, 1).</description></item>
                        /// <item><description>Up to four decimal places are supported, such as 0.9999. Extra decimal places are automatically discarded by the system.</description></item>
                        /// </list>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Dx")]
                        [Validation(Required=false)]
                        public string Dx { get; set; }

                        /// <summary>
                        /// <para>The vertical offset of the watermark image relative to the output video. Default value: 0. The value can be in one of the following formats:</para>
                        /// <list type="bullet">
                        /// <item><description>Integer: The offset in pixels.<list type="bullet">
                        /// <item><description>Valid values: [8, 4096].</description></item>
                        /// <item><description>Unit: px.</description></item>
                        /// </list>
                        /// </description></item>
                        /// <item><description>Decimal: The ratio of the vertical offset to the height of the output resolution.<list type="bullet">
                        /// <item><description>Valid values: (0, 1).</description></item>
                        /// <item><description>Up to four decimal places are supported, such as 0.9999. Extra decimal places are automatically discarded by the system.</description></item>
                        /// </list>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Dy")]
                        [Validation(Required=false)]
                        public string Dy { get; set; }

                        /// <summary>
                        /// <para>The watermark image file.</para>
                        /// </summary>
                        [NameInMap("File")]
                        [Validation(Required=false)]
                        public SubmitTranscodeJobRequestOutputGroupProcessConfigImageWatermarksOverwriteParamsFile File { get; set; }
                        public class SubmitTranscodeJobRequestOutputGroupProcessConfigImageWatermarksOverwriteParamsFile : TeaModel {
                            /// <summary>
                            /// <para>The media value.</para>
                            /// <list type="bullet">
                            /// <item><description>If Type is set to OSS, the value is a URL that supports the OSS and HTTP protocols.</description></item>
                            /// <item><description>If Type is set to Media, the value is a media asset ID.</description></item>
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
                            /// <item><description>OSS: OSS file</description></item>
                            /// <item><description>Media: media asset ID</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>OSS</para>
                            /// </summary>
                            [NameInMap("Type")]
                            [Validation(Required=false)]
                            public string Type { get; set; }

                        }

                        /// <summary>
                        /// <para>The height of the watermark image on the output video. The value can be in one of the following formats:</para>
                        /// <list type="bullet">
                        /// <item><description>Integer: The pixel value of the watermark image height.<list type="bullet">
                        /// <item><description>Valid values: [8, 4096].</description></item>
                        /// <item><description>Unit: px.</description></item>
                        /// </list>
                        /// </description></item>
                        /// <item><description>Decimal: The ratio of the watermark image height to the height of the output video resolution.<list type="bullet">
                        /// <item><description>Valid values: (0, 1).</description></item>
                        /// <item><description>Up to four decimal places are supported, such as 0.9999. Extra decimal places are automatically discarded by the system.</description></item>
                        /// </list>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>32</para>
                        /// </summary>
                        [NameInMap("Height")]
                        [Validation(Required=false)]
                        public string Height { get; set; }

                        /// <summary>
                        /// <para>The position of the watermark.</para>
                        /// <list type="bullet">
                        /// <item><description>Valid values: TopRight (top right), TopLeft (top left), BottomRight (bottom right), and BottomLeft (bottom left).</description></item>
                        /// <item><description>Default value: TopRight.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>TopLeft</para>
                        /// </summary>
                        [NameInMap("ReferPos")]
                        [Validation(Required=false)]
                        public string ReferPos { get; set; }

                        /// <summary>
                        /// <para>The display time settings for dynamic watermarks.</para>
                        /// </summary>
                        [NameInMap("Timeline")]
                        [Validation(Required=false)]
                        public SubmitTranscodeJobRequestOutputGroupProcessConfigImageWatermarksOverwriteParamsTimeline Timeline { get; set; }
                        public class SubmitTranscodeJobRequestOutputGroupProcessConfigImageWatermarksOverwriteParamsTimeline : TeaModel {
                            /// <summary>
                            /// <para>The duration of the watermark.</para>
                            /// <list type="bullet">
                            /// <item><description>Valid values: [numeric value, ToEND].</description></item>
                            /// <item><description>Default value: ToEND.</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>ToEND</para>
                            /// </summary>
                            [NameInMap("Duration")]
                            [Validation(Required=false)]
                            public string Duration { get; set; }

                            /// <summary>
                            /// <para>The time when the watermark starts to appear.</para>
                            /// <list type="bullet">
                            /// <item><description>Unit: seconds.</description></item>
                            /// <item><description>Valid values: numeric values.</description></item>
                            /// <item><description>Default value: 0.</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>00:00:05</para>
                            /// </summary>
                            [NameInMap("Start")]
                            [Validation(Required=false)]
                            public string Start { get; set; }

                        }

                        /// <summary>
                        /// <para>The width of the watermark image on the output video. The value can be in one of the following formats:</para>
                        /// <list type="bullet">
                        /// <item><description>Integer: The pixel value of the watermark image width.<list type="bullet">
                        /// <item><description>Valid values: [8, 4096].</description></item>
                        /// <item><description>Unit: px.</description></item>
                        /// </list>
                        /// </description></item>
                        /// <item><description>Decimal: The ratio of the watermark image width to the width of the output video resolution.<list type="bullet">
                        /// <item><description>Valid values: (0, 1).</description></item>
                        /// <item><description>Up to four decimal places are supported, such as 0.9999. Extra decimal places are automatically discarded by the system.</description></item>
                        /// </list>
                        /// </description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>32</para>
                        /// </summary>
                        [NameInMap("Width")]
                        [Validation(Required=false)]
                        public string Width { get; set; }

                    }

                    /// <summary>
                    /// <para>The template ID.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>9547c6ad97cb4f2aaa29683ebd18d410</para>
                    /// </summary>
                    [NameInMap("TemplateId")]
                    [Validation(Required=false)]
                    public string TemplateId { get; set; }

                }

                /// <summary>
                /// <para>The subtitle burn-in configuration.</para>
                /// </summary>
                [NameInMap("Subtitles")]
                [Validation(Required=false)]
                public List<SubmitTranscodeJobRequestOutputGroupProcessConfigSubtitles> Subtitles { get; set; }
                public class SubmitTranscodeJobRequestOutputGroupProcessConfigSubtitles : TeaModel {
                    /// <summary>
                    /// <para>The override parameters. If specified, these parameters override the corresponding parameters in the template.</para>
                    /// </summary>
                    [NameInMap("OverwriteParams")]
                    [Validation(Required=false)]
                    public SubmitTranscodeJobRequestOutputGroupProcessConfigSubtitlesOverwriteParams OverwriteParams { get; set; }
                    public class SubmitTranscodeJobRequestOutputGroupProcessConfigSubtitlesOverwriteParams : TeaModel {
                        /// <summary>
                        /// <para>The file encoding format.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>UTF-8</para>
                        /// </summary>
                        [NameInMap("CharEnc")]
                        [Validation(Required=false)]
                        public string CharEnc { get; set; }

                        /// <summary>
                        /// <para>The subtitle file.</para>
                        /// </summary>
                        [NameInMap("File")]
                        [Validation(Required=false)]
                        public SubmitTranscodeJobRequestOutputGroupProcessConfigSubtitlesOverwriteParamsFile File { get; set; }
                        public class SubmitTranscodeJobRequestOutputGroupProcessConfigSubtitlesOverwriteParamsFile : TeaModel {
                            /// <summary>
                            /// <para>The media value.</para>
                            /// <list type="bullet">
                            /// <item><description>If Type is set to OSS, the value is a URL that supports the OSS and HTTP protocols.</description></item>
                            /// <item><description>If Type is set to Media, the value is a media asset ID.</description></item>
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
                            /// <item><description>OSS: OSS file</description></item>
                            /// <item><description>Media: media asset ID</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>OSS</para>
                            /// </summary>
                            [NameInMap("Type")]
                            [Validation(Required=false)]
                            public string Type { get; set; }

                        }

                        /// <summary>
                        /// <para>The subtitle file format.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>vtt</para>
                        /// </summary>
                        [NameInMap("Format")]
                        [Validation(Required=false)]
                        public string Format { get; set; }

                    }

                    /// <summary>
                    /// <para>The template ID.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>9547c6ad97cb4f2aaa29683ebd18d410</para>
                    /// </summary>
                    [NameInMap("TemplateId")]
                    [Validation(Required=false)]
                    public string TemplateId { get; set; }

                }

                /// <summary>
                /// <para>The text watermark settings.</para>
                /// </summary>
                [NameInMap("TextWatermarks")]
                [Validation(Required=false)]
                public List<SubmitTranscodeJobRequestOutputGroupProcessConfigTextWatermarks> TextWatermarks { get; set; }
                public class SubmitTranscodeJobRequestOutputGroupProcessConfigTextWatermarks : TeaModel {
                    /// <summary>
                    /// <para>The override parameters. If specified, these parameters override the corresponding parameters in the template.</para>
                    /// </summary>
                    [NameInMap("OverwriteParams")]
                    [Validation(Required=false)]
                    public SubmitTranscodeJobRequestOutputGroupProcessConfigTextWatermarksOverwriteParams OverwriteParams { get; set; }
                    public class SubmitTranscodeJobRequestOutputGroupProcessConfigTextWatermarksOverwriteParams : TeaModel {
                        /// <summary>
                        /// <para>Specifies whether to adjust the font size based on the output video size. Valid values: true and false. Default value: false.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("Adaptive")]
                        [Validation(Required=false)]
                        public string Adaptive { get; set; }

                        /// <summary>
                        /// <para>The stroke color. Default value: Black. For more valid values, see BorderColor.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>#006400</para>
                        /// </summary>
                        [NameInMap("BorderColor")]
                        [Validation(Required=false)]
                        public string BorderColor { get; set; }

                        /// <summary>
                        /// <para>The border width.</para>
                        /// <list type="bullet">
                        /// <item><description>Default value: 0.</description></item>
                        /// <item><description>Valid values: 1 to 4096.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>0</para>
                        /// </summary>
                        [NameInMap("BorderWidth")]
                        [Validation(Required=false)]
                        public int? BorderWidth { get; set; }

                        /// <summary>
                        /// <para>The watermark text. Base64 encoding is not required. The string must be UTF-8 encoded.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Test watermark</para>
                        /// </summary>
                        [NameInMap("Content")]
                        [Validation(Required=false)]
                        public string Content { get; set; }

                        /// <summary>
                        /// <para>The font transparency.</para>
                        /// <list type="bullet">
                        /// <item><description>Valid values: (0, 1].</description></item>
                        /// <item><description>Default value: 1.0.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1.0</para>
                        /// </summary>
                        [NameInMap("FontAlpha")]
                        [Validation(Required=false)]
                        public string FontAlpha { get; set; }

                        /// <summary>
                        /// <para>The color.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>#006400</para>
                        /// </summary>
                        [NameInMap("FontColor")]
                        [Validation(Required=false)]
                        public string FontColor { get; set; }

                        /// <summary>
                        /// <para>The font. Default value: SimSun.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>SimSun</para>
                        /// </summary>
                        [NameInMap("FontName")]
                        [Validation(Required=false)]
                        public string FontName { get; set; }

                        /// <summary>
                        /// <para>The font size.</para>
                        /// <list type="bullet">
                        /// <item><description>Default value: 16.</description></item>
                        /// <item><description>Valid values: 5 to 119.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>16</para>
                        /// </summary>
                        [NameInMap("FontSize")]
                        [Validation(Required=false)]
                        public int? FontSize { get; set; }

                        /// <summary>
                        /// <para>The left margin of the text.</para>
                        /// <list type="bullet">
                        /// <item><description>Default value: 0.</description></item>
                        /// <item><description>Valid values: 0 to 4096.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Left")]
                        [Validation(Required=false)]
                        public string Left { get; set; }

                        /// <summary>
                        /// <para>The top margin of the text.</para>
                        /// <list type="bullet">
                        /// <item><description>Default value: 0.</description></item>
                        /// <item><description>Valid values: 0 to 4096.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>10</para>
                        /// </summary>
                        [NameInMap("Top")]
                        [Validation(Required=false)]
                        public string Top { get; set; }

                    }

                    /// <summary>
                    /// <para>The template ID.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>9547c6ad97cb4f2aaa29683ebd18d410</para>
                    /// </summary>
                    [NameInMap("TemplateId")]
                    [Validation(Required=false)]
                    public string TemplateId { get; set; }

                }

                /// <summary>
                /// <para>The transcoding configuration.</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("Transcode")]
                [Validation(Required=false)]
                public SubmitTranscodeJobRequestOutputGroupProcessConfigTranscode Transcode { get; set; }
                public class SubmitTranscodeJobRequestOutputGroupProcessConfigTranscode : TeaModel {
                    /// <summary>
                    /// <para>The override parameters. If specified, these parameters override the corresponding parameters in the template.</para>
                    /// </summary>
                    [NameInMap("OverwriteParams")]
                    [Validation(Required=false)]
                    public SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParams OverwriteParams { get; set; }
                    public class SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParams : TeaModel {
                        /// <summary>
                        /// <para>The audio settings.</para>
                        /// </summary>
                        [NameInMap("Audio")]
                        [Validation(Required=false)]
                        public SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsAudio Audio { get; set; }
                        public class SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsAudio : TeaModel {
                            /// <summary>
                            /// <para>The audio bitrate of the output file. Valid values: 8 to 1000. Unit: Kbit/s. Default value: 128.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>128</para>
                            /// </summary>
                            [NameInMap("Bitrate")]
                            [Validation(Required=false)]
                            public string Bitrate { get; set; }

                            /// <summary>
                            /// <para>The number of audio channels. Default value: 2.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>2</para>
                            /// </summary>
                            [NameInMap("Channels")]
                            [Validation(Required=false)]
                            public string Channels { get; set; }

                            /// <summary>
                            /// <para>The audio codec. Valid values: AAC, MP3, VORBIS, and FLAC. Default value: AAC.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>AAC</para>
                            /// </summary>
                            [NameInMap("Codec")]
                            [Validation(Required=false)]
                            public string Codec { get; set; }

                            /// <summary>
                            /// <para>The audio encoding profile. When Codec is set to AAC, valid values are aac_low, aac_he, aac_he_v2, aac_ld, and aac_eld.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>aac_low</para>
                            /// </summary>
                            [NameInMap("Profile")]
                            [Validation(Required=false)]
                            public string Profile { get; set; }

                            /// <summary>
                            /// <para>Specifies whether to remove the audio stream.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Remove")]
                            [Validation(Required=false)]
                            public string Remove { get; set; }

                            /// <summary>
                            /// <para>The sample rate. Default value: 44100. Valid values: 22050, 32000, 44100, 48000, and 96000. Unit: Hz.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>44100</para>
                            /// </summary>
                            [NameInMap("Samplerate")]
                            [Validation(Required=false)]
                            public string Samplerate { get; set; }

                            /// <summary>
                            /// <para>The volume control settings.</para>
                            /// </summary>
                            [NameInMap("Volume")]
                            [Validation(Required=false)]
                            public SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsAudioVolume Volume { get; set; }
                            public class SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsAudioVolume : TeaModel {
                                /// <summary>
                                /// <para>The target volume.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>-6</para>
                                /// </summary>
                                [NameInMap("IntegratedLoudnessTarget")]
                                [Validation(Required=false)]
                                public string IntegratedLoudnessTarget { get; set; }

                                /// <summary>
                                /// <para>The loudness range.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>8</para>
                                /// </summary>
                                [NameInMap("LoudnessRangeTarget")]
                                [Validation(Required=false)]
                                public string LoudnessRangeTarget { get; set; }

                                /// <summary>
                                /// <para>The volume adjustment method.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>auto</para>
                                /// </summary>
                                [NameInMap("Method")]
                                [Validation(Required=false)]
                                public string Method { get; set; }

                                /// <summary>
                                /// <para>The peak volume.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>-1</para>
                                /// </summary>
                                [NameInMap("TruePeak")]
                                [Validation(Required=false)]
                                public string TruePeak { get; set; }

                            }

                        }

                        /// <summary>
                        /// <para>The container format settings.</para>
                        /// </summary>
                        [NameInMap("Container")]
                        [Validation(Required=false)]
                        public SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsContainer Container { get; set; }
                        public class SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsContainer : TeaModel {
                            /// <summary>
                            /// <para>The container format.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>mp4</para>
                            /// </summary>
                            [NameInMap("Format")]
                            [Validation(Required=false)]
                            public string Format { get; set; }

                        }

                        /// <summary>
                        /// <para>The multiplexing settings.</para>
                        /// </summary>
                        [NameInMap("MuxConfig")]
                        [Validation(Required=false)]
                        public SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsMuxConfig MuxConfig { get; set; }
                        public class SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsMuxConfig : TeaModel {
                            /// <summary>
                            /// <para>The segment settings.</para>
                            /// </summary>
                            [NameInMap("Segment")]
                            [Validation(Required=false)]
                            public SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsMuxConfigSegment Segment { get; set; }
                            public class SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsMuxConfigSegment : TeaModel {
                                /// <summary>
                                /// <para>The segment duration.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>10</para>
                                /// </summary>
                                [NameInMap("Duration")]
                                [Validation(Required=false)]
                                public string Duration { get; set; }

                                /// <summary>
                                /// <para>The forced segmentation time points.</para>
                                /// 
                                /// <b>Example:</b>
                                /// <para>2,3</para>
                                /// </summary>
                                [NameInMap("ForceSegTime")]
                                [Validation(Required=false)]
                                public string ForceSegTime { get; set; }

                            }

                        }

                        /// <summary>
                        /// <para>The conditional transcoding parameters.</para>
                        /// </summary>
                        [NameInMap("TransConfig")]
                        [Validation(Required=false)]
                        public SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsTransConfig TransConfig { get; set; }
                        public class SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsTransConfig : TeaModel {
                            /// <summary>
                            /// <para>The resolution adjustment method. This parameter takes effect only when both Width and Height are specified. It can be used together with LongShortMode. Valid values: rescale, crop, pad, and none.
                            /// Default value: none.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>none</para>
                            /// </summary>
                            [NameInMap("AdjDarMethod")]
                            [Validation(Required=false)]
                            public string AdjDarMethod { get; set; }

                            /// <summary>
                            /// <para>Specifies whether to check the audio bitrate. You can specify only one of IsCheckAudioBitrate and IsCheckAudioBitrateFail. IsCheckAudioBitrateFail has a higher priority. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>true: Checks the bitrate. If the input audio bitrate is lower than the output setting, the input audio bitrate is used for transcoding.</description></item>
                            /// <item><description>false: Does not check the bitrate.
                            /// Default value:</description></item>
                            /// <item><description>false if the parameter is empty and the codec is different from the input source.</description></item>
                            /// <item><description>true if the parameter is empty and the codec is the same as the input source.</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsCheckAudioBitrate")]
                            [Validation(Required=false)]
                            public string IsCheckAudioBitrate { get; set; }

                            /// <summary>
                            /// <para>Specifies whether to check the audio bitrate. You can specify only one of IsCheckAudioBitrate and IsCheckAudioBitrateFail. This parameter has a higher priority. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>true: Checks the bitrate. If the input audio bitrate is lower than the output setting, a transcoding failure is returned.</description></item>
                            /// <item><description>false: Does not check the bitrate.
                            /// Default value: false.</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsCheckAudioBitrateFail")]
                            [Validation(Required=false)]
                            public string IsCheckAudioBitrateFail { get; set; }

                            /// <summary>
                            /// <para>Specifies whether to check the video resolution. You can specify only one of IsCheckReso and IsCheckResoFail. IsCheckResoFail has a higher priority. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>true: Checks the resolution. If the width or height of the input video resolution is smaller than the output setting, the input video resolution is used for transcoding.</description></item>
                            /// <item><description>false: Does not check the resolution.
                            /// Default value: false.</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsCheckReso")]
                            [Validation(Required=false)]
                            public string IsCheckReso { get; set; }

                            /// <summary>
                            /// <para>Specifies whether to check the video resolution. You can specify only one of IsCheckReso and IsCheckResoFail. This parameter has a higher priority. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>true: Checks the resolution. If the width or height of the input video resolution is smaller than the output setting, a transcoding failure is returned.</description></item>
                            /// <item><description>false: Does not check the resolution.
                            /// Default value: false.</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsCheckResoFail")]
                            [Validation(Required=false)]
                            public string IsCheckResoFail { get; set; }

                            /// <summary>
                            /// <para>Specifies whether to check the video bitrate. You can specify only one of IsCheckVideoBitrate and IsCheckVideoBitrateFail. IsCheckVideoBitrateFail has a higher priority. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>true: Checks the bitrate. If the input video bitrate is lower than the output setting, the input video bitrate is used for transcoding.</description></item>
                            /// <item><description>false: Does not check the bitrate.
                            /// Default value: false.</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsCheckVideoBitrate")]
                            [Validation(Required=false)]
                            public string IsCheckVideoBitrate { get; set; }

                            /// <summary>
                            /// <para>Specifies whether to check the video bitrate. You can specify only one of IsCheckVideoBitrate and IsCheckVideoBitrateFail. This parameter has a higher priority. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>true: Checks the bitrate. If the input video bitrate is lower than the output setting, a transcoding failure is returned.</description></item>
                            /// <item><description>false: Does not check the bitrate.
                            /// Default value: false.</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>true</para>
                            /// </summary>
                            [NameInMap("IsCheckVideoBitrateFail")]
                            [Validation(Required=false)]
                            public string IsCheckVideoBitrateFail { get; set; }

                            /// <summary>
                            /// <para>The video transcoding mode. Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>onepass: Typically used for ABR. The encoding speed is faster than twopass.</description></item>
                            /// <item><description>twopass: Typically used for VBR. The encoding speed is slower than onepass.</description></item>
                            /// <item><description>CBR: Constant bitrate mode.
                            /// Default value: onepass.</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>onepass</para>
                            /// </summary>
                            [NameInMap("TransMode")]
                            [Validation(Required=false)]
                            public string TransMode { get; set; }

                        }

                        /// <summary>
                        /// <para>The video settings.</para>
                        /// </summary>
                        [NameInMap("Video")]
                        [Validation(Required=false)]
                        public SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsVideo Video { get; set; }
                        public class SubmitTranscodeJobRequestOutputGroupProcessConfigTranscodeOverwriteParamsVideo : TeaModel {
                            /// <summary>
                            /// <para>The maximum adaptive bitrate (ABR). This parameter is valid only when Narrowband HD 1.0 is enabled. Valid values: 10 to 50000. Unit: Kbit/s.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>6000</para>
                            /// </summary>
                            [NameInMap("AbrMax")]
                            [Validation(Required=false)]
                            public string AbrMax { get; set; }

                            /// <summary>
                            /// <para>The average video bitrate. Valid values: 10 to 50000. Unit: Kbit/s.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>3000</para>
                            /// </summary>
                            [NameInMap("Bitrate")]
                            [Validation(Required=false)]
                            public string Bitrate { get; set; }

                            /// <summary>
                            /// <para>The buffer size. Valid values: 1000 to 128000. Default value: 6000. Unit: Kbit.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>6000</para>
                            /// </summary>
                            [NameInMap("Bufsize")]
                            [Validation(Required=false)]
                            public string Bufsize { get; set; }

                            /// <summary>
                            /// <para>The codec.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>H.264</para>
                            /// </summary>
                            [NameInMap("Codec")]
                            [Validation(Required=false)]
                            public string Codec { get; set; }

                            /// <summary>
                            /// <para>The constant rate factor (CRF). Valid values: 0 to 51. Default value: 23 for H.264 and 26 for H.265.</para>
                            /// <remarks>
                            /// <para>If CRF is specified, the Bitrate setting becomes invalid.</para>
                            /// </remarks>
                            /// 
                            /// <b>Example:</b>
                            /// <para>23</para>
                            /// </summary>
                            [NameInMap("Crf")]
                            [Validation(Required=false)]
                            public string Crf { get; set; }

                            /// <summary>
                            /// <para>The video cropping settings. Two methods are supported:               </para>
                            /// <list type="bullet">
                            /// <item><description>Automatically detect and crop black borders. Set this parameter to border.</description></item>
                            /// <item><description>Custom cropping. Parameter format: width:height:left:top. Example: 1280:800:0:140.</description></item>
                            /// </list>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1280:800:0:140</para>
                            /// </summary>
                            [NameInMap("Crop")]
                            [Validation(Required=false)]
                            public string Crop { get; set; }

                            /// <summary>
                            /// <para>The frame rate. Valid values: (0,60]. Default value: the frame rate of the input file.</para>
                            /// <remarks>
                            /// <para>If the frame rate of the input file exceeds 60, the value 60 is used.</para>
                            /// </remarks>
                            /// 
                            /// <b>Example:</b>
                            /// <para>25</para>
                            /// </summary>
                            [NameInMap("Fps")]
                            [Validation(Required=false)]
                            public string Fps { get; set; }

                            /// <summary>
                            /// <para>The maximum number of frames between keyframes. Valid values: 1 to 1080000. Default value: 250.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>250</para>
                            /// </summary>
                            [NameInMap("Gop")]
                            [Validation(Required=false)]
                            public string Gop { get; set; }

                            /// <summary>
                            /// <para>The height. Valid values: 128 to 4096. Unit: pixels. Default value: the original height of the video.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1080</para>
                            /// </summary>
                            [NameInMap("Height")]
                            [Validation(Required=false)]
                            public string Height { get; set; }

                            /// <summary>
                            /// <para>Specifies whether to enable the adaptive landscape and portrait mode, which adjusts the output based on the long and short edges of the video.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("LongShortMode")]
                            [Validation(Required=false)]
                            public string LongShortMode { get; set; }

                            /// <summary>
                            /// <para>The maximum video bitrate. Valid values: 10 to 50000. Unit: Kbit/s.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>9000</para>
                            /// </summary>
                            [NameInMap("Maxrate")]
                            [Validation(Required=false)]
                            public string Maxrate { get; set; }

                            /// <summary>
                            /// <para>The video padding settings. Parameter format: width:height:left:top. Example: 1280:800:0:140.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1280:800:0:140</para>
                            /// </summary>
                            [NameInMap("Pad")]
                            [Validation(Required=false)]
                            public string Pad { get; set; }

                            /// <summary>
                            /// <para>The video pixel format. Valid values: standard color formats such as yuv420p and yuvj420p.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>yuv420p</para>
                            /// </summary>
                            [NameInMap("PixFmt")]
                            [Validation(Required=false)]
                            public string PixFmt { get; set; }

                            /// <summary>
                            /// <para>The video algorithm preset. This parameter is supported only for H.264. Valid values: veryfast, fast, medium, slow, and slower. Default value: medium.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>medium</para>
                            /// </summary>
                            [NameInMap("Preset")]
                            [Validation(Required=false)]
                            public string Preset { get; set; }

                            /// <summary>
                            /// <para>The encoding profile.
                            /// Valid values:</para>
                            /// <list type="bullet">
                            /// <item><description>baseline: For mobile devices.</description></item>
                            /// <item><description>main: For standard-resolution devices.</description></item>
                            /// <item><description>high: For high-resolution devices.</description></item>
                            /// </list>
                            /// <para>Default value: high.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>Main</para>
                            /// </summary>
                            [NameInMap("Profile")]
                            [Validation(Required=false)]
                            public string Profile { get; set; }

                            /// <summary>
                            /// <para>Specifies whether to remove the video stream.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("Remove")]
                            [Validation(Required=false)]
                            public string Remove { get; set; }

                            /// <summary>
                            /// <para>The scan mode. Valid values: interlaced and progressive.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>progressive</para>
                            /// </summary>
                            [NameInMap("ScanMode")]
                            [Validation(Required=false)]
                            public string ScanMode { get; set; }

                            /// <summary>
                            /// <para>The width. Valid values: 128 to 4096. Unit: pixels. Default value: the original width of the video.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1920</para>
                            /// </summary>
                            [NameInMap("Width")]
                            [Validation(Required=false)]
                            public string Width { get; set; }

                        }

                    }

                    /// <summary>
                    /// <para>The template ID.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>9547c6ad97cb4f2aaa29683ebd18d410</para>
                    /// </summary>
                    [NameInMap("TemplateId")]
                    [Validation(Required=false)]
                    public string TemplateId { get; set; }

                }

            }

        }

        /// <summary>
        /// <para>The task scheduling information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>job-name</para>
        /// </summary>
        [NameInMap("ScheduleConfig")]
        [Validation(Required=false)]
        public SubmitTranscodeJobRequestScheduleConfig ScheduleConfig { get; set; }
        public class SubmitTranscodeJobRequestScheduleConfig : TeaModel {
            /// <summary>
            /// <para>The pipeline ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>e37ebee5d98b4781897f6086e89f9c56</para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public string PipelineId { get; set; }

            /// <summary>
            /// <para>The task priority. A larger value indicates a higher priority. Valid values: 1 to 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("Priority")]
            [Validation(Required=false)]
            public int? Priority { get; set; }

        }

        /// <summary>
        /// <para>The custom settings in JSON format. The maximum length is 512 bytes. <a href="https://help.aliyun.com/document_detail/451631.html">Custom callback URL configuration</a> is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-data</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
