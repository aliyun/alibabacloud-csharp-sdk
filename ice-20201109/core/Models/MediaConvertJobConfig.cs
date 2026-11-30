// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class MediaConvertJobConfig : TeaModel {
        /// <summary>
        /// <para>The list of inputs for the transcoding job.</para>
        /// </summary>
        [NameInMap("Inputs")]
        [Validation(Required=false)]
        public List<MediaConvertJobConfigInputs> Inputs { get; set; }
        public class MediaConvertJobConfigInputs : TeaModel {
            /// <summary>
            /// <para>The input file.</para>
            /// </summary>
            [NameInMap("InputFile")]
            [Validation(Required=false)]
            public MediaConvertJobConfigInputsInputFile InputFile { get; set; }
            public class MediaConvertJobConfigInputsInputFile : TeaModel {
                /// <summary>
                /// <para>The URL or ID of the media asset file.</para>
                /// <list type="bullet">
                /// <item><description>When Type is set to OSS, the value is a URL that supports the OSS or HTTP protocol. Do not include signature parameters. Otherwise, permission verification may fail. </description></item>
                /// <item><description>When Type is set to Media, the value is a media asset ID. By default, the source stream is used as the input.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://bucket.loction.aliyuncs.com/path/to/video.mp4">http://bucket.loction.aliyuncs.com/path/to/video.mp4</a></para>
                /// </summary>
                [NameInMap("Media")]
                [Validation(Required=false)]
                public string Media { get; set; }

                /// <summary>
                /// <para>The media file type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>OSS: OSS file.</description></item>
                /// <item><description>Media: Media asset file.</description></item>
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
            /// <para>The name of the input file. This name can be referenced when InputRef is used in Output.</para>
            /// 
            /// <b>Example:</b>
            /// <para>InputVideo</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>The job name.</para>
        /// <list type="bullet">
        /// <item><description>The maximum length is 64 bytes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Name</para>
        /// </summary>
        [NameInMap("JobName")]
        [Validation(Required=false)]
        public string JobName { get; set; }

        /// <summary>
        /// <para>The list of output group configurations for the transcoding job.</para>
        /// </summary>
        [NameInMap("OutputGroups")]
        [Validation(Required=false)]
        public List<MediaConvertJobConfigOutputGroups> OutputGroups { get; set; }
        public class MediaConvertJobConfigOutputGroups : TeaModel {
            /// <summary>
            /// <para>The group information configuration.</para>
            /// </summary>
            [NameInMap("GroupConfig")]
            [Validation(Required=false)]
            public MediaConvertJobConfigOutputGroupsGroupConfig GroupConfig { get; set; }
            public class MediaConvertJobConfigOutputGroupsGroupConfig : TeaModel {
                /// <summary>
                /// <para>The extended configuration of the manifest file. This feature allows you to reference an existing manifest file and generate a new manifest file by combining it with the current output group results.</para>
                /// </summary>
                [NameInMap("ManifestExtend")]
                [Validation(Required=false)]
                public MediaConvertJobConfigOutputGroupsGroupConfigManifestExtend ManifestExtend { get; set; }
                public class MediaConvertJobConfigOutputGroupsGroupConfigManifestExtend : TeaModel {
                    /// <summary>
                    /// <para>The conditions used to exclude streams from the referenced manifest file. The AND logic is used within a condition, and the OR logic is used between conditions for filtering.</para>
                    /// </summary>
                    [NameInMap("Excludes")]
                    [Validation(Required=false)]
                    public List<MediaConvertJobConfigOutputGroupsGroupConfigManifestExtendExcludes> Excludes { get; set; }
                    public class MediaConvertJobConfigOutputGroupsGroupConfigManifestExtendExcludes : TeaModel {
                        /// <summary>
                        /// <para>Filters items based on the Language field of the stream. This field follows the RFC 5646 standard.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>en</para>
                        /// </summary>
                        [NameInMap("Language")]
                        [Validation(Required=false)]
                        public string Language { get; set; }

                        /// <summary>
                        /// <para>Filters items based on the Name field of the stream.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>audio-1</para>
                        /// </summary>
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>Filters items based on the Type field of the stream. Valid values:</para>
                        /// <list type="bullet">
                        /// <item><description>Audio.</description></item>
                        /// <item><description>Subtitle.</description></item>
                        /// </list>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Audio</para>
                        /// </summary>
                        [NameInMap("Type")]
                        [Validation(Required=false)]
                        public string Type { get; set; }

                    }

                    /// <summary>
                    /// <para>The referenced manifest file. The value is the Name of the Input.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Input-Manifest</para>
                    /// </summary>
                    [NameInMap("InputRef")]
                    [Validation(Required=false)]
                    public string InputRef { get; set; }

                }

                /// <summary>
                /// <para>The name of the manifest file. When Type is set to Hls or Dash, this parameter specifies the file name of the generated manifest file.</para>
                /// 
                /// <b>Example:</b>
                /// <para>manifest</para>
                /// </summary>
                [NameInMap("ManifestName")]
                [Validation(Required=false)]
                public string ManifestName { get; set; }

                /// <summary>
                /// <para>The output directory of the group. All files generated by this OutputGroup are stored in this directory.</para>
                /// </summary>
                [NameInMap("OutputFileBase")]
                [Validation(Required=false)]
                public MediaConvertJobConfigOutputGroupsGroupConfigOutputFileBase OutputFileBase { get; set; }
                public class MediaConvertJobConfigOutputGroupsGroupConfigOutputFileBase : TeaModel {
                    /// <summary>
                    /// <para>The media asset of the file.</para>
                    /// <list type="bullet">
                    /// <item><description>When Type is set to OSS, the value is a URL that supports the OSS and HTTP protocols.</description></item>
                    /// <item><description>When Type is set to Media, the value is a media asset ID. By default, the source stream is used as the input.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>oss://bucket/path/to/dir</para>
                    /// </summary>
                    [NameInMap("Media")]
                    [Validation(Required=false)]
                    public string Media { get; set; }

                    /// <summary>
                    /// <para>The media object type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>OSS: Alibaba Cloud OSS file.</description></item>
                    /// <item><description>Media: Media asset.</description></item>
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
                /// <para>The output group type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>File: Independent file.</description></item>
                /// <item><description>Hls: HTTP Live Streaming (HLS) protocol file that generates an adaptive streaming playlist.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Hls</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The name of the output group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hls-group</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The list of single-output transcoding configurations. Each configuration in the array represents an output stream file.</para>
            /// </summary>
            [NameInMap("Outputs")]
            [Validation(Required=false)]
            public List<MediaConvertJobConfigOutputGroupsOutputs> Outputs { get; set; }
            public class MediaConvertJobConfigOutputGroupsOutputs : TeaModel {
                /// <summary>
                /// <para>The feature parameters. For more information, see <a href="https://help.aliyun.com/document_detail/2979993.html">MediaConvertJobFeature</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{}</para>
                /// </summary>
                [NameInMap("Features")]
                [Validation(Required=false)]
                public string Features { get; set; }

                /// <summary>
                /// <para>The HLS group configuration. This parameter configures the behavior of the current stream in the manifest. This parameter takes effect only when the group type is Hls.</para>
                /// </summary>
                [NameInMap("HlsGroupConfig")]
                [Validation(Required=false)]
                public MediaConvertJobConfigOutputGroupsOutputsHlsGroupConfig HlsGroupConfig { get; set; }
                public class MediaConvertJobConfigOutputGroupsOutputsHlsGroupConfig : TeaModel {
                    /// <summary>
                    /// <para>The audio group referenced by this video stream. This parameter takes effect when Type is set to video.
                    /// Default value: audio.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>audio</para>
                    /// </summary>
                    [NameInMap("AudioGroup")]
                    [Validation(Required=false)]
                    public string AudioGroup { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to automatically select the stream. This parameter takes effect when Type is set to audio or subtitle.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("AutoSelect")]
                    [Validation(Required=false)]
                    public string AutoSelect { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to force the display of the stream. This parameter takes effect when Type is set to audio or subtitle.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Forced")]
                    [Validation(Required=false)]
                    public string Forced { get; set; }

                    /// <summary>
                    /// <para>The GROUP_ID attribute of this output stream in the HLS manifest. This attribute takes effect when Type is set to audio or subtitle.
                    /// Default value: the same as the value of Type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>audio</para>
                    /// </summary>
                    [NameInMap("Group")]
                    [Validation(Required=false)]
                    public string Group { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to set the stream as the default stream. This parameter takes effect when Type is set to audio or subtitle. Only one default stream is allowed in the same group.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsDefault")]
                    [Validation(Required=false)]
                    public string IsDefault { get; set; }

                    /// <summary>
                    /// <para>The LANGUAGE attribute of this output stream in the HLS manifest. This attribute takes effect when Type is set to audio or subtitle and must follow the RFC 5646 standard.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>zh</para>
                    /// </summary>
                    [NameInMap("Language")]
                    [Validation(Required=false)]
                    public string Language { get; set; }

                    /// <summary>
                    /// <para>The NAME attribute of this output stream in the HLS manifest. This parameter is <b>required</b> when Type is set to audio or subtitle.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>audio</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The subtitle group referenced by this video stream. This parameter takes effect when Type is set to video or hybrid.
                    /// Default value: subtitle.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>subtitle</para>
                    /// </summary>
                    [NameInMap("SubtitleGroup")]
                    [Validation(Required=false)]
                    public string SubtitleGroup { get; set; }

                    /// <summary>
                    /// <para>Specifies the output stream type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>video: Video stream. Only video-related settings are retained during processing.</description></item>
                    /// <item><description>audio: Audio stream. Only audio-related settings are retained during processing.</description></item>
                    /// <item><description>subtitle: Subtitle stream. Only subtitle-related settings are retained during processing.</description></item>
                    /// <item><description>hybrid: Hybrid stream. Both audio- and video-related settings are retained during processing.
                    /// Default value: hybrid.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>hybrid</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The name of the transcoding output. This name is used only to label the output.</para>
                /// 
                /// <b>Example:</b>
                /// <para>group-output</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The file name of the transcoding output. This parameter is used together with OutputFileBase in GroupConfig.</para>
                /// 
                /// <b>Example:</b>
                /// <para>720p.mp4</para>
                /// </summary>
                [NameInMap("OutputFileName")]
                [Validation(Required=false)]
                public string OutputFileName { get; set; }

                /// <summary>
                /// <para>The override parameters in JSON string format. This parameter allows you to override the parameters associated with the transcoding template.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{}</para>
                /// </summary>
                [NameInMap("OverrideParams")]
                [Validation(Required=false)]
                public string OverrideParams { get; set; }

                /// <summary>
                /// <para>The priority. A larger value indicates a higher priority. Valid values: 1 to 10. Default value: 6.</para>
                /// 
                /// <b>Example:</b>
                /// <para>6</para>
                /// </summary>
                [NameInMap("Priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The ID of the transcoding template.</para>
                /// 
                /// <b>Example:</b>
                /// <para><b><b>96e8864746a0b6f3</b></b></para>
                /// </summary>
                [NameInMap("TemplateId")]
                [Validation(Required=false)]
                public string TemplateId { get; set; }

            }

        }

    }

}
