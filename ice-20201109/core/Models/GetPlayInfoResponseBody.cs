// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetPlayInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The media asset information.</para>
        /// </summary>
        [NameInMap("MediaBase")]
        [Validation(Required=false)]
        public GetPlayInfoResponseBodyMediaBase MediaBase { get; set; }
        public class GetPlayInfoResponseBodyMediaBase : TeaModel {
            /// <summary>
            /// <para>The category ID. You can obtain the category ID by using one of the following methods:</para>
            /// <list type="bullet">
            /// <item><description>Log on to the <a href="https://ims.console.aliyun.com">IMS console</a> and choose <b>Media Assets</b> &gt; <b>Categories</b> to view the category ID.</description></item>
            /// <item><description>Call the API operation for creating a category. The category ID is the value of the CateId response parameter.</description></item>
            /// <item><description>Call the API operation for querying a category. The category ID is the value of the CateId response parameter.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>4220</para>
            /// </summary>
            [NameInMap("CateId")]
            [Validation(Required=false)]
            public long? CateId { get; set; }

            /// <summary>
            /// <para>The URL of the cover image.</para>
            /// 
            /// <b>Example:</b>
            /// <para>https://***.oss-cn-shanghai.aliyuncs.com/cover/281c64d6-b5fb-4c57-97cd-84da56a8b151_large_cover_url.jpg</para>
            /// </summary>
            [NameInMap("CoverURL")]
            [Validation(Required=false)]
            public string CoverURL { get; set; }

            /// <summary>
            /// <para>The creation time. The time is in the ISO 8601 format and includes the time zone offset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-09-22T10:07:31+08:00</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The content description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>desc</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The media ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2eea77a61c7b4ddd95bec34a6f65b***</para>
            /// </summary>
            [NameInMap("MediaId")]
            [Validation(Required=false)]
            public string MediaId { get; set; }

            /// <summary>
            /// <para>The tags.</para>
            /// <list type="bullet">
            /// <item><description><para>A maximum of 16 tags are supported.</para>
            /// </description></item>
            /// <item><description><para>Separate multiple tags with commas.</para>
            /// </description></item>
            /// <item><description><para>Each tag cannot exceed 32 bytes in size.</para>
            /// </description></item>
            /// <item><description><para>The tags are encoded in UTF-8.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>test,ccc</para>
            /// </summary>
            [NameInMap("MediaTags")]
            [Validation(Required=false)]
            public string MediaTags { get; set; }

            /// <summary>
            /// <para>The media file type. Valid values:</para>
            /// <para>video: Video.
            /// audio: Audio only.</para>
            /// 
            /// <b>Example:</b>
            /// <para>video</para>
            /// </summary>
            [NameInMap("MediaType")]
            [Validation(Required=false)]
            public string MediaType { get; set; }

            /// <summary>
            /// <para>The resource status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>Init: The initial state. The source file is not ready.</para>
            /// </description></item>
            /// <item><description><para>Preparing: The source file is being prepared, such as being uploaded or edited and produced.</para>
            /// </description></item>
            /// <item><description><para>PrepareFail: The preparation of the source file failed, such as a failure to obtain the source file information.</para>
            /// </description></item>
            /// <item><description><para>Normal: The normal state. The source file is ready.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Normal</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The title.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testTitle</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <para>The playback information (stream information) of the audio or video.</para>
        /// </summary>
        [NameInMap("PlayInfoList")]
        [Validation(Required=false)]
        public List<GetPlayInfoResponseBodyPlayInfoList> PlayInfoList { get; set; }
        public class GetPlayInfoResponseBodyPlayInfoList : TeaModel {
            /// <summary>
            /// <para>The color bit depth.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("BitDepth")]
            [Validation(Required=false)]
            public int? BitDepth { get; set; }

            /// <summary>
            /// <para>The bitrate of the media stream. Unit: Kbps.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("Bitrate")]
            [Validation(Required=false)]
            public string Bitrate { get; set; }

            /// <summary>
            /// <para>The creation time. The time is in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format. The time is displayed in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-05-10T02:28:49Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The definition of the video stream. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>FD</b>: Smooth.</description></item>
            /// <item><description><b>LD</b>: Standard definition.</description></item>
            /// <item><description><b>SD</b>: High definition.</description></item>
            /// <item><description><b>HD</b>: Ultra high definition.</description></item>
            /// <item><description><b>OD</b>: Original definition.</description></item>
            /// <item><description><b>2K</b>: 2K.</description></item>
            /// <item><description><b>4K</b>: 4K.</description></item>
            /// <item><description><b>SQ</b>: Standard audio quality.</description></item>
            /// <item><description><b>HQ</b>: High audio quality.</description></item>
            /// <item><description><b>AUTO</b>: Adaptive bitrate.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>HD</para>
            /// </summary>
            [NameInMap("Definition")]
            [Validation(Required=false)]
            public string Definition { get; set; }

            /// <summary>
            /// <para>The duration of the media stream. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9.0464</para>
            /// </summary>
            [NameInMap("Duration")]
            [Validation(Required=false)]
            public string Duration { get; set; }

            /// <summary>
            /// <para>Specifies whether the media stream is encrypted. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: No.</description></item>
            /// <item><description><b>1</b>: Yes.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Encrypt")]
            [Validation(Required=false)]
            public long? Encrypt { get; set; }

            /// <summary>
            /// <para>The encryption type of the media stream. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>AliyunVoDEncryption</b>: Alibaba Cloud video encryption.</description></item>
            /// <item><description><b>HLSEncryption</b>: HLS standard encryption.</description></item>
            /// </list>
            /// <remarks>
            /// <para>If the encryption type is <b>AliyunVoDEncryption</b>, the media stream can be played only by using the ApsaraVideo Player SDK.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>AliyunVoDEncryption</para>
            /// </summary>
            [NameInMap("EncryptType")]
            [Validation(Required=false)]
            public string EncryptType { get; set; }

            /// <summary>
            /// <para>The OSS URL of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://outin-***.oss-cn-shanghai.aliyuncs.com/sv/43a68ee9-181809b6aba/43a68ee9-181809b6aba.mpeg">http://outin-***.oss-cn-shanghai.aliyuncs.com/sv/43a68ee9-181809b6aba/43a68ee9-181809b6aba.mpeg</a></para>
            /// </summary>
            [NameInMap("FileURL")]
            [Validation(Required=false)]
            public string FileURL { get; set; }

            /// <summary>
            /// <para>The format of the media stream.</para>
            /// <list type="bullet">
            /// <item><description>If the media file is a video, valid values are <b>mp4</b> and <b>m3u8</b>.</description></item>
            /// <item><description>If the media file is an audio file, the value is <b>mp3</b>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>mp4</para>
            /// </summary>
            [NameInMap("Format")]
            [Validation(Required=false)]
            public string Format { get; set; }

            /// <summary>
            /// <para>The frame rate of the media stream. Unit: frames per second.</para>
            /// 
            /// <b>Example:</b>
            /// <para>25</para>
            /// </summary>
            [NameInMap("Fps")]
            [Validation(Required=false)]
            public string Fps { get; set; }

            /// <summary>
            /// <para>The HDR type of the media stream. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>HDR</description></item>
            /// <item><description>HDR10</description></item>
            /// <item><description>HLG</description></item>
            /// <item><description>DolbyVision</description></item>
            /// <item><description>HDRVivid</description></item>
            /// <item><description>SDR+</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>HDR</para>
            /// </summary>
            [NameInMap("HDRType")]
            [Validation(Required=false)]
            public string HDRType { get; set; }

            /// <summary>
            /// <para>The height of the media stream. Unit: px.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1080</para>
            /// </summary>
            [NameInMap("Height")]
            [Validation(Required=false)]
            public long? Height { get; set; }

            /// <summary>
            /// <para>The job ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>36c9d38e70bf43ed9f7f8f48d6356***</para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>The update time. The time is in the <i>yyyy-MM-dd</i>T<i>HH:mm:ss</i>Z format. The time is displayed in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-05-13T11:39:41.714+08:00</para>
            /// </summary>
            [NameInMap("ModificationTime")]
            [Validation(Required=false)]
            public string ModificationTime { get; set; }

            /// <summary>
            /// <para>The Narrowband HD type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: Standard.</description></item>
            /// <item><description><b>1.0</b>: Narrowband HD 1.0.</description></item>
            /// <item><description><b>2.0</b>: Narrowband HD 2.0.</description></item>
            /// </list>
            /// <para>This parameter takes effect only when the definition of the built-in transcoding template for Narrowband HD 1.0 is configured. For more information, see <a href="https://help.aliyun.com/document_detail/52839.html">Transcoding template configuration - Definition</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("NarrowBandType")]
            [Validation(Required=false)]
            public string NarrowBandType { get; set; }

            /// <summary>
            /// <para>The playback URL of the video stream.</para>
            /// 
            /// <b>Example:</b>
            /// <para>https://***.aliyuncdn.com/sv/756bee1-17f980f0945/756bee1-17f980f0945.mp4</para>
            /// </summary>
            [NameInMap("PlayURL")]
            [Validation(Required=false)]
            public string PlayURL { get; set; }

            /// <summary>
            /// <para>The size of the media stream. Unit: bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>418112</para>
            /// </summary>
            [NameInMap("Size")]
            [Validation(Required=false)]
            public long? Size { get; set; }

            /// <summary>
            /// <para>The status of the media stream. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Normal</b>: Normal.</description></item>
            /// <item><description><b>Invisible</b>: Invisible.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Normal</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The stream tag, which is used to identify the transcoding processing type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>&quot;{&quot;ims.audioServiceType&quot;: &quot;AudioEnhancement&quot;}&quot;</para>
            /// </summary>
            [NameInMap("StreamTags")]
            [Validation(Required=false)]
            public string StreamTags { get; set; }

            /// <summary>
            /// <para>The type of the media stream. If the media stream is a video, the value is <b>video</b>. If the media stream is an audio file, the value is <b>audio</b>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>video</para>
            /// </summary>
            [NameInMap("StreamType")]
            [Validation(Required=false)]
            public string StreamType { get; set; }

            /// <summary>
            /// <para>The transcoding templatetype. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Normal: Standard template.</description></item>
            /// <item><description>AudioTranscode: Audio transcoding.</description></item>
            /// <item><description>Remux: Re-encapsulation.</description></item>
            /// <item><description>NarrowBandV1: Narrowband HD 1.0.</description></item>
            /// <item><description>NarrowBandV2: Narrowband HD 2.0.</description></item>
            /// <item><description>UHD: Audio and video enhancement (Ultra HD).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Normal</para>
            /// </summary>
            [NameInMap("TransTemplateType")]
            [Validation(Required=false)]
            public string TransTemplateType { get; set; }

            /// <summary>
            /// <para>The ID of the watermark associated with the current media stream.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5bed88672b1e2520ead228935ed51***</para>
            /// </summary>
            [NameInMap("WatermarkId")]
            [Validation(Required=false)]
            public string WatermarkId { get; set; }

            /// <summary>
            /// <para>The width of the media stream. Unit: px.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("Width")]
            [Validation(Required=false)]
            public long? Width { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b><b>11-DB8D-4A9A-875B-275798</b></b></b></para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
