// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class TargetSubtitle : TeaModel {
        /// <summary>
        /// <para>Specifies whether to disable subtitle processing. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Disables subtitle processing. Subtitles will not be included in the output file.</description></item>
        /// <item><description>false: Does not disable subtitle processing. Default value.</description></item>
        /// </list>
        /// <remarks>
        /// <para>When the API operation is GenerateVideoPlaylist and subtitles are generated, this field is required and must be set to false.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DisableSubtitle")]
        [Validation(Required=false)]
        public bool? DisableSubtitle { get; set; }

        /// <summary>
        /// <para>The subtitle extraction configuration.</para>
        /// <remarks>
        /// <para>When the API operation is GenerateVideoPlaylist, this field is not supported.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("ExtractSubtitle")]
        [Validation(Required=false)]
        public TargetSubtitleExtractSubtitle ExtractSubtitle { get; set; }
        public class TargetSubtitleExtractSubtitle : TeaModel {
            /// <summary>
            /// <para>The output format for subtitle extraction. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ass</description></item>
            /// <item><description>srt</description></item>
            /// <item><description>webvtt</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>webvtt</para>
            /// </summary>
            [NameInMap("Format")]
            [Validation(Required=false)]
            public string Format { get; set; }

            /// <summary>
            /// <para>The OSS URL prefix for saving extracted subtitles.
            /// The URL format is oss://bucket/object, where bucket is the name of the OSS bucket that resides in the same region as the current project, and object is the full path of the file including the file name extension.</para>
            /// <list type="bullet">
            /// <item><description>Example: If the URI is oss://examplebucket/outputSubtitle, multiple OSS files with URLs in the format of oss://examplebucket/outputSubtitle_${index}.${ext} are generated, where ${ext} is the file name extension of the subtitle file, and ${index} is the 0-based sequence number of the generated subtitle file corresponding to the subtitle stream of the source video.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>oss://test-bucket/extractsubtitle</para>
            /// </summary>
            [NameInMap("URI")]
            [Validation(Required=false)]
            public string URI { get; set; }

        }

        /// <summary>
        /// <para>The list of subtitle stream index numbers in the source file to be processed. An empty value (default) or an index number greater than 100 indicates that all subtitle streams are processed.</para>
        /// <list type="bullet">
        /// <item><description>Example: <c>[0,1]</c> processes the subtitle streams with index numbers 0 and 1; <c>[1]</c> processes the subtitle stream with index number 1; <c>[101]</c> processes all subtitle streams.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Only subtitle streams with existing index numbers are processed. If a subtitle stream corresponding to an index number does not exist, the index number is ignored.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("Stream")]
        [Validation(Required=false)]
        public List<int?> Stream { get; set; }

    }

}
