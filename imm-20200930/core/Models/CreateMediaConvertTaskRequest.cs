// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class CreateMediaConvertTaskRequest : TeaModel {
        /// <summary>
        /// <para>The index of the primary media file in the concatenation list during media concatenation. The primary media file provides the default transcoding parameters such as resolution and frame rate in Video and Audio. Default value: 0, which aligns with the first media file in the concatenation list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("AlignmentIndex")]
        [Validation(Required=false)]
        public int? AlignmentIndex { get; set; }

        /// <summary>
        /// <para><b>Leave this parameter empty unless otherwise required.</b></para>
        /// <para>The chained authorization configurations. For more information, see <a href="https://help.aliyun.com/document_detail/465340.html">Use chained authorization to access resources of other entities</a>.</para>
        /// </summary>
        [NameInMap("CredentialConfig")]
        [Validation(Required=false)]
        public CredentialConfig CredentialConfig { get; set; }

        /// <summary>
        /// <para>The message notification configurations. For more information, click Notification. For the format of asynchronous notification messages, see <a href="https://help.aliyun.com/document_detail/2743997.html">Asynchronous notification message format</a>.</para>
        /// </summary>
        [NameInMap("Notification")]
        [Validation(Required=false)]
        public Notification Notification { get; set; }

        /// <summary>
        /// <para>The name of the project. For more information about how to obtain the project name, see <a href="https://help.aliyun.com/document_detail/478153.html">Create a project</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-project</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The list of media files. If the list contains more than one element, the concatenation feature is enabled. The concatenation order is the same as the order of the input video file URIs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Sources")]
        [Validation(Required=false)]
        public List<CreateMediaConvertTaskRequestSources> Sources { get; set; }
        public class CreateMediaConvertTaskRequestSources : TeaModel {
            /// <summary>
            /// <para>The alignment policy for adding audio and video streams. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>false (default): No alignment.</description></item>
            /// <item><description>loop: Loops audio and video content for alignment.</description></item>
            /// <item><description>pad: Aligns video by padding silent frames and black frames.<remarks>
            /// <list type="bullet">
            /// <item><description>This parameter is valid only when the Attached parameter is set to true.</description></item>
            /// </list>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("AlignMode")]
            [Validation(Required=false)]
            public string AlignMode { get; set; }

            /// <summary>
            /// <para>Specifies whether to add the current source media file as a synchronously played audio or video stream to the output media file. Default value: false.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>The Attached parameter of the source pointed to by the AlignmentIndex parameter cannot be set to true.</description></item>
            /// </list>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Attached")]
            [Validation(Required=false)]
            public bool? Attached { get; set; }

            /// <summary>
            /// <para>Specifies whether to disable the audio in the source media file. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Disabled.</description></item>
            /// <item><description>false (default): Not disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("DisableAudio")]
            [Validation(Required=false)]
            public bool? DisableAudio { get; set; }

            /// <summary>
            /// <para>Specifies whether to disable the video in the source media file. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Disabled.</description></item>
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
            /// <para>The duration of media transcoding, in seconds. Default value: 0, which indicates transcoding until the end of the video.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Duration")]
            [Validation(Required=false)]
            public double? Duration { get; set; }

            /// <summary>
            /// <para>The start time of media transcoding, in seconds. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0 (default): Transcoding starts from the beginning of the media.</description></item>
            /// <item><description>n (greater than 0): Transcoding starts n seconds after the beginning of the media.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public double? StartTime { get; set; }

            /// <summary>
            /// <para>The list of subtitles to add. Default value: empty.</para>
            /// </summary>
            [NameInMap("Subtitles")]
            [Validation(Required=false)]
            public List<CreateMediaConvertTaskRequestSourcesSubtitles> Subtitles { get; set; }
            public class CreateMediaConvertTaskRequestSourcesSubtitles : TeaModel {
                /// <summary>
                /// <para>The subtitle language. The reference standard is ISO 639-2. Default value: empty.</para>
                /// 
                /// <b>Example:</b>
                /// <para>eng</para>
                /// </summary>
                [NameInMap("Language")]
                [Validation(Required=false)]
                public string Language { get; set; }

                /// <summary>
                /// <para>The subtitle delay time, in seconds. Default value: 0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10.5</para>
                /// </summary>
                [NameInMap("TimeOffset")]
                [Validation(Required=false)]
                public double? TimeOffset { get; set; }

                /// <summary>
                /// <para>The OSS URL format is <c>oss://${Bucket}/${Object}</c>, where <c>${Bucket}</c> is the name of the OSS bucket in the same area as the current project, and <c>${Object}</c> is the full path of the file including the file name extension.
                /// Supported subtitle formats: srt, vtt, mov_text, ass, dvd_sub, and pgs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>oss://test-bucket/test-object</para>
                /// </summary>
                [NameInMap("URI")]
                [Validation(Required=false)]
                public string URI { get; set; }

            }

            /// <summary>
            /// <para>The OSS URL format is <c>oss://${Bucket}/${Object}</c>, where <c>${Bucket}</c> is the name of the OSS bucket in the same area as the current project, and <c>${Object}</c> is the full path of the file including the file name extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://test-bucket/test-object</para>
            /// </summary>
            [NameInMap("URI")]
            [Validation(Required=false)]
            public string URI { get; set; }

        }

        /// <summary>
        /// <para>The custom tags used to search and filter asynchronous tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;test&quot;:&quot;val1&quot;}</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public Dictionary<string, object> Tags { get; set; }

        /// <summary>
        /// <para>The list of media packaging tasks. Input media files are converted and packaged into HLS outputs. Each TargetGroup corresponds to an HLS Master Playlist. Multiple tasks can be configured.</para>
        /// </summary>
        [NameInMap("TargetGroups")]
        [Validation(Required=false)]
        public List<CreateMediaConvertTaskRequestTargetGroups> TargetGroups { get; set; }
        public class CreateMediaConvertTaskRequestTargetGroups : TeaModel {
            /// <summary>
            /// <para>The list of media packaging subtasks. Each Target corresponds to a variant stream (#EXT-X-STREAM-INF) in the HLS Master Playlist and generates the corresponding HLS Media Playlist.</para>
            /// </summary>
            [NameInMap("Targets")]
            [Validation(Required=false)]
            public List<CreateMediaConvertTaskRequestTargetGroupsTargets> Targets { get; set; }
            public class CreateMediaConvertTaskRequestTargetGroupsTargets : TeaModel {
                /// <summary>
                /// <para>The audio processing parameter settings.</para>
                /// <remarks>
                /// <para>Notice: If Audio is empty, the first audio stream (if any) is directly copied to the output file.
                /// </notice></para>
                /// </remarks>
                /// </summary>
                [NameInMap("Audio")]
                [Validation(Required=false)]
                public TargetAudio Audio { get; set; }

                /// <summary>
                /// <para>The packaging container type. Only mp4 and ts are supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mp4</para>
                /// </summary>
                [NameInMap("Container")]
                [Validation(Required=false)]
                public string Container { get; set; }

                /// <summary>
                /// <para>The media packaging configurations.</para>
                /// </summary>
                [NameInMap("Segment")]
                [Validation(Required=false)]
                public CreateMediaConvertTaskRequestTargetGroupsTargetsSegment Segment { get; set; }
                public class CreateMediaConvertTaskRequestTargetGroupsTargetsSegment : TeaModel {
                    /// <summary>
                    /// <para>The segment duration, in seconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>30</para>
                    /// </summary>
                    [NameInMap("Duration")]
                    [Validation(Required=false)]
                    public double? Duration { get; set; }

                    /// <summary>
                    /// <para>The media packaging format. Only hls is supported.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>hls</para>
                    /// </summary>
                    [NameInMap("Format")]
                    [Validation(Required=false)]
                    public string Format { get; set; }

                    /// <summary>
                    /// <para>The start number of segments. Default value: 0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>5</para>
                    /// </summary>
                    [NameInMap("StartNumber")]
                    [Validation(Required=false)]
                    public int? StartNumber { get; set; }

                }

                /// <summary>
                /// <para>The media playback speed setting. Valid values: [0.5, 1.0]. Default value: 1.0.</para>
                /// <remarks>
                /// <para>The ratio of the default playback speed of the transcoded media file to that of the source media file. This is not speed-adjusted transcoding.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>1.0</para>
                /// </summary>
                [NameInMap("Speed")]
                [Validation(Required=false)]
                public float? Speed { get; set; }

                /// <summary>
                /// <para>Specifies whether to remove metadata. Default value: false.</para>
                /// </summary>
                [NameInMap("StripMetadata")]
                [Validation(Required=false)]
                public bool? StripMetadata { get; set; }

                /// <summary>
                /// <para>The subtitle processing parameter settings. </para>
                /// <remarks>
                /// <para>Notice: You must use the Subtitle.ExtractSubtitle parameter to package subtitle streams. The Subtitle.ExtractSubtitle.URI must be in the same directory as TargetGroups.URI or in its subdirectory. Subtitle.ExtractSubtitle.Format must be set to vtt. You only need to configure this in one Target to package all subtitle streams.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("Subtitle")]
                [Validation(Required=false)]
                public TargetSubtitle Subtitle { get; set; }

                /// <summary>
                /// <para>The OSS address of the HLS Media Playlist file output by the packaging subtask.</para>
                /// <remarks>
                /// <para>Notice: This URI must be in the same directory as or a subdirectory of TargetGroups.URI.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>oss://test-bucket/test-target-object.mp4</para>
                /// </summary>
                [NameInMap("URI")]
                [Validation(Required=false)]
                public string URI { get; set; }

                /// <summary>
                /// <para>The video processing parameter settings.</para>
                /// <remarks>
                /// <para>Notice: If Video is empty, the first video stream (if any) is directly copied to the output file.
                /// </notice></para>
                /// </remarks>
                /// </summary>
                [NameInMap("Video")]
                [Validation(Required=false)]
                public TargetVideo Video { get; set; }

            }

            /// <summary>
            /// <para>The OSS address of the HLS Master Playlist file output by the packaging task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss://test-bucket/test-object/master.m3u8</para>
            /// </summary>
            [NameInMap("URI")]
            [Validation(Required=false)]
            public string URI { get; set; }

        }

        /// <summary>
        /// <para>The list of media processing tasks. Multiple tasks can be configured.</para>
        /// </summary>
        [NameInMap("Targets")]
        [Validation(Required=false)]
        public List<CreateMediaConvertTaskRequestTargets> Targets { get; set; }
        public class CreateMediaConvertTaskRequestTargets : TeaModel {
            /// <summary>
            /// <para>The cover image retention configurations. By default, cover images are not retained.</para>
            /// <remarks>
            /// <para>Notice: Cover images can be retained only when Container is set to mp4 or mkv.</para>
            /// </remarks>
            /// </summary>
            [NameInMap("AttachedPicture")]
            [Validation(Required=false)]
            public CreateMediaConvertTaskRequestTargetsAttachedPicture AttachedPicture { get; set; }
            public class CreateMediaConvertTaskRequestTargetsAttachedPicture : TeaModel {
                /// <summary>
                /// <para>The list of index numbers of the source file cover images to be processed. A null value (default) indicates that no cover images are retained. An index number of -1 indicates that all cover images are retained. </para>
                /// <list type="bullet">
                /// <item><description>Example: [0,1] processes the cover images with index numbers 0 and 1; [1] processes the cover image with index number 1; [-1] processes all cover images.</description></item>
                /// </list>
                /// <remarks>
                /// <para>Only cover images with existing index numbers are processed. If the cover image corresponding to an index number does not exist, the index number is ignored.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("Stream")]
                [Validation(Required=false)]
                public List<int?> Stream { get; set; }

            }

            /// <summary>
            /// <para>The audio processing parameter settings.</para>
            /// <remarks>
            /// <para>Notice: If Audio is empty, the first audio stream (if any) is directly copied to the output file.
            /// </notice></para>
            /// </remarks>
            /// </summary>
            [NameInMap("Audio")]
            [Validation(Required=false)]
            public TargetAudio Audio { get; set; }

            /// <summary>
            /// <para>The media container type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Audio and video containers: mp4, mkv, mov, asf, avi, mxf, ts, and flv.</description></item>
            /// <item><description>Audio containers: mp3, aac, flac, oga, ac3, and opus.<remarks>
            /// <para>Notice: The Container and URI parameters must be set at the same time. If you only extract subtitles, extract frames, generate sprite images, or convert media to animated images, you must set both Container and URI to null. In this case, parameters such as Segment, Video, Audio, and Speed are invalid.
            /// </notice></para>
            /// </remarks>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>mp4</para>
            /// </summary>
            [NameInMap("Container")]
            [Validation(Required=false)]
            public string Container { get; set; }

            /// <summary>
            /// <para>The data stream retention configurations. By default, data streams are not retained.</para>
            /// <remarks>
            /// <para>Notice: Data streams can be retained only when Container is set to mp4.</para>
            /// </remarks>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public CreateMediaConvertTaskRequestTargetsData Data { get; set; }
            public class CreateMediaConvertTaskRequestTargetsData : TeaModel {
                /// <summary>
                /// <para>The list of index numbers of the source file data streams to be processed. A null value (default) indicates that no data streams are retained. An index number of -1 indicates that all data streams are retained.</para>
                /// <list type="bullet">
                /// <item><description>Example: [0,1] processes the data streams with index numbers 0 and 1; [1] processes the data stream with index number 1; [-1] processes all data streams.</description></item>
                /// </list>
                /// <remarks>
                /// <para>Only data streams with existing index numbers are processed. If the data stream corresponding to an index number does not exist, the index number is ignored.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("Stream")]
                [Validation(Required=false)]
                public List<int?> Stream { get; set; }

            }

            /// <summary>
            /// <para>The parameter settings for frame capture, sprite snapshot capture, and animated image generation.</para>
            /// </summary>
            [NameInMap("Image")]
            [Validation(Required=false)]
            public TargetImage Image { get; set; }

            /// <summary>
            /// <para>The media segmentation settings. By default, segmentation is not performed.</para>
            /// </summary>
            [NameInMap("Segment")]
            [Validation(Required=false)]
            public CreateMediaConvertTaskRequestTargetsSegment Segment { get; set; }
            public class CreateMediaConvertTaskRequestTargetsSegment : TeaModel {
                /// <summary>
                /// <para>The segment length, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("Duration")]
                [Validation(Required=false)]
                public double? Duration { get; set; }

                /// <summary>
                /// <para>The media segmentation format. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>hls</description></item>
                /// <item><description>dash</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>hls</para>
                /// </summary>
                [NameInMap("Format")]
                [Validation(Required=false)]
                public string Format { get; set; }

                /// <summary>
                /// <para>The start number. This parameter is supported only for hls. Default value: 0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("StartNumber")]
                [Validation(Required=false)]
                public int? StartNumber { get; set; }

            }

            /// <summary>
            /// <para>The media playback speed setting. Valid values: [0.5, 1.0]. Default value: 1.0.</para>
            /// <remarks>
            /// <para>The ratio of the default playback speed of the transcoded media file to that of the source media file. This is not speed-adjusted transcoding.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1.0</para>
            /// </summary>
            [NameInMap("Speed")]
            [Validation(Required=false)]
            public float? Speed { get; set; }

            /// <summary>
            /// <para>Specifies whether to remove metadata such as <c>title</c> and <c>album</c> from the media file. Default value: false.</para>
            /// </summary>
            [NameInMap("StripMetadata")]
            [Validation(Required=false)]
            public bool? StripMetadata { get; set; }

            /// <summary>
            /// <para>The subtitle processing parameter settings.</para>
            /// <remarks>
            /// <para>Notice: If Subtitle is empty, the first subtitle stream (if any) is directly copied to the output file.
            /// </notice></para>
            /// </remarks>
            /// </summary>
            [NameInMap("Subtitle")]
            [Validation(Required=false)]
            public TargetSubtitle Subtitle { get; set; }

            /// <summary>
            /// <para>The OSS URL of the media transcoding output file.</para>
            /// <para>The OSS URL format is <c>oss://${Bucket}/${Object}</c>, where <c>${Bucket}</c> is the name of the OSS bucket in the same region as the current project, and <c>${Object}</c> is the full path of the file including the file extension.</para>
            /// <list type="bullet">
            /// <item><description>If <b>URI</b> has file name extension, the OSS URL of the transcoded media file is the same as <b>URI</b>. If multiple output files are generated, they may overwrite each other.</description></item>
            /// <item><description>If <b>URI</b> does not have file name extension, the OSS URL of the transcoded media file is determined by the <b>URI</b>, <b>Container</b>, and <b>Segment</b> parameters. For example, if <b>URI</b> is <c>oss://examplebucket/outputVideo</c>:<list type="bullet">
            /// <item><description>If <b>Container</b> is <c>mp4</c> and <b>Segment</b> is empty, the OSS URL of the generated media file is <c>oss://examplebucket/outputVideo.mp4</c>.</description></item>
            /// <item><description>If <b>Container</b> is <c>ts</c> and <b>Format</b> in <b>Segment</b> is <c>hls</c>, an m3u8 file with the OSS URL <c>oss://examplebucket/outputVideo.m3u8</c> and multiple ts files with the <c>oss://examplebucket/outputVideo</c> prefix are generated.</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>oss://test-bucket/test-target-object.mp4</para>
            /// </summary>
            [NameInMap("URI")]
            [Validation(Required=false)]
            public string URI { get; set; }

            /// <summary>
            /// <para>The video processing parameter settings.</para>
            /// <remarks>
            /// <para>Notice: If Video is empty, the first video stream (if any) is directly copied to the output file.
            /// </notice></para>
            /// </remarks>
            /// </summary>
            [NameInMap("Video")]
            [Validation(Required=false)]
            public TargetVideo Video { get; set; }

        }

        /// <summary>
        /// <para>The custom user information. This information is returned in asynchronous message notifications to help you associate and process message notifications in your system. Maximum length: 2048 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;ID&quot;: &quot;testuid&quot;,&quot;Name&quot;: &quot;test-user&quot;,&quot;Avatar&quot;: &quot;<a href="http://test.com/testuid%22%7D">http://test.com/testuid&quot;}</a></para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
