// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class File : TeaModel {
        /// <summary>
        /// <para>The allowed origins for cross-origin requests.</para>
        /// </summary>
        [NameInMap("AccessControlAllowOrigin")]
        [Validation(Required=false)]
        public string AccessControlAllowOrigin { get; set; }

        /// <summary>
        /// <para>The allowed methods for the cross-origin request.</para>
        /// </summary>
        [NameInMap("AccessControlRequestMethod")]
        [Validation(Required=false)]
        public string AccessControlRequestMethod { get; set; }

        /// <summary>
        /// <para>The address information.</para>
        /// </summary>
        [NameInMap("Addresses")]
        [Validation(Required=false)]
        public List<Address> Addresses { get; set; }

        /// <summary>
        /// <para>The album.</para>
        /// </summary>
        [NameInMap("Album")]
        [Validation(Required=false)]
        public string Album { get; set; }

        /// <summary>
        /// <para>The album artist.</para>
        /// </summary>
        [NameInMap("AlbumArtist")]
        [Validation(Required=false)]
        public string AlbumArtist { get; set; }

        /// <summary>
        /// <para>The artist.</para>
        /// </summary>
        [NameInMap("Artist")]
        [Validation(Required=false)]
        public string Artist { get; set; }

        /// <summary>
        /// <para>The cover images for the audio.</para>
        /// </summary>
        [NameInMap("AudioCovers")]
        [Validation(Required=false)]
        public List<Image> AudioCovers { get; set; }

        /// <summary>
        /// <para>A list of audio streams.</para>
        /// </summary>
        [NameInMap("AudioStreams")]
        [Validation(Required=false)]
        public List<AudioStream> AudioStreams { get; set; }

        /// <summary>
        /// <para>The bitrate, in bit/s.</para>
        /// </summary>
        [NameInMap("Bitrate")]
        [Validation(Required=false)]
        public long? Bitrate { get; set; }

        /// <summary>
        /// <para>The web cache behavior that the browser should use when the object is downloaded.</para>
        /// <para>This parameter is returned only if the Cache-Control HTTP header is set for the OSS object. For more information, see <a href="https://help.aliyun.com/document_detail/31859.html">Manage object metadata</a>.</para>
        /// </summary>
        [NameInMap("CacheControl")]
        [Validation(Required=false)]
        public string CacheControl { get; set; }

        /// <summary>
        /// <para>The composer.</para>
        /// </summary>
        [NameInMap("Composer")]
        [Validation(Required=false)]
        public string Composer { get; set; }

        /// <summary>
        /// <para>The name of the object when it is downloaded.</para>
        /// <para>This parameter is returned only if the Content-Disposition HTTP header is set for the OSS object. For more information, see <a href="https://help.aliyun.com/document_detail/31859.html">Manage object metadata</a>.</para>
        /// </summary>
        [NameInMap("ContentDisposition")]
        [Validation(Required=false)]
        public string ContentDisposition { get; set; }

        /// <summary>
        /// <para>The content encoding format of the object when it is downloaded.</para>
        /// <para>This parameter is returned only if the Content-Encoding HTTP header is set for the OSS object. For more information, see <a href="https://help.aliyun.com/document_detail/31859.html">Manage object metadata</a>.</para>
        /// </summary>
        [NameInMap("ContentEncoding")]
        [Validation(Required=false)]
        public string ContentEncoding { get; set; }

        /// <summary>
        /// <para>The language of the object content.</para>
        /// <para>This parameter is returned only if the Content-Language HTTP header is set for the OSS object. For more information, see <a href="https://help.aliyun.com/document_detail/31859.html">Manage object metadata</a>.</para>
        /// </summary>
        [NameInMap("ContentLanguage")]
        [Validation(Required=false)]
        public string ContentLanguage { get; set; }

        /// <summary>
        /// <para>The MD5 hash of the object content.</para>
        /// </summary>
        [NameInMap("ContentMd5")]
        [Validation(Required=false)]
        public string ContentMd5 { get; set; }

        /// <summary>
        /// <para>The content type of the file (MIME type).</para>
        /// </summary>
        [NameInMap("ContentType")]
        [Validation(Required=false)]
        public string ContentType { get; set; }

        /// <summary>
        /// <para>The time when the metadata was created. The time is in the RFC3339Nano format.</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The cropping suggestions for the image.</para>
        /// <remarks>
        /// <para>This feature is not supported.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("CroppingSuggestions")]
        [Validation(Required=false)]
        public List<CroppingSuggestion> CroppingSuggestions { get; set; }

        /// <summary>
        /// <para>The custom ID of the file, which you can use to associate the file with an ID in your business system. When the file is indexed into a dataset, this ID is stored as a metadata attribute. We recommend using a globally unique value.</para>
        /// </summary>
        [NameInMap("CustomId")]
        [Validation(Required=false)]
        public string CustomId { get; set; }

        /// <summary>
        /// <para>Custom key-value labels for the file. This parameter is optional and can be used to store business-specific data and to filter queries.</para>
        /// </summary>
        [NameInMap("CustomLabels")]
        [Validation(Required=false)]
        public Dictionary<string, object> CustomLabels { get; set; }

        /// <summary>
        /// <para>The dataset name. For more information, see <a href="https://help.aliyun.com/document_detail/478160.html">Create a dataset</a>.</para>
        /// </summary>
        [NameInMap("DatasetName")]
        [Validation(Required=false)]
        public string DatasetName { get; set; }

        /// <summary>
        /// <para>The total duration of the video, in seconds.</para>
        /// </summary>
        [NameInMap("Duration")]
        [Validation(Required=false)]
        public double? Duration { get; set; }

        /// <summary>
        /// <para>An ETag is generated when an object is created. The ETag identifies the content of an object.</para>
        /// </summary>
        [NameInMap("ETag")]
        [Validation(Required=false)]
        public string ETag { get; set; }

        /// <summary>
        /// <para>The original EXIF information of the image, stored as a serialized JSON object. For more information, see <a href="https://help.aliyun.com/document_detail/44975.html">Obtain image information</a>.</para>
        /// </summary>
        [NameInMap("EXIF")]
        [Validation(Required=false)]
        public string EXIF { get; set; }

        /// <summary>
        /// <para>A list of document fragments that match the current search content when you use the SemanticQuery API to perform a semantic search.</para>
        /// </summary>
        [NameInMap("Elements")]
        [Validation(Required=false)]
        public List<Element> Elements { get; set; }

        /// <summary>
        /// <para>The number of figures.</para>
        /// </summary>
        [NameInMap("FigureCount")]
        [Validation(Required=false)]
        public long? FigureCount { get; set; }

        /// <summary>
        /// <para>A list of figures detected by the AI model.</para>
        /// </summary>
        [NameInMap("Figures")]
        [Validation(Required=false)]
        public List<Figure> Figures { get; set; }

        /// <summary>
        /// <para>The time when the file was last accessed. The time is in the RFC3339Nano format.</para>
        /// </summary>
        [NameInMap("FileAccessTime")]
        [Validation(Required=false)]
        public string FileAccessTime { get; set; }

        /// <summary>
        /// <para>The time when the file was created. The time is in the RFC3339Nano format.</para>
        /// </summary>
        [NameInMap("FileCreateTime")]
        [Validation(Required=false)]
        public string FileCreateTime { get; set; }

        /// <summary>
        /// <para>The hash of the file.</para>
        /// </summary>
        [NameInMap("FileHash")]
        [Validation(Required=false)]
        public string FileHash { get; set; }

        /// <summary>
        /// <para>The time when the file was last modified. The time is in the RFC3339Nano format.</para>
        /// </summary>
        [NameInMap("FileModifiedTime")]
        [Validation(Required=false)]
        public string FileModifiedTime { get; set; }

        /// <summary>
        /// <para>The name of the file. For an OSS object, this parameter is the ObjectKey.</para>
        /// </summary>
        [NameInMap("Filename")]
        [Validation(Required=false)]
        public string Filename { get; set; }

        /// <summary>
        /// <para>The full name of the media format.</para>
        /// </summary>
        [NameInMap("FormatLongName")]
        [Validation(Required=false)]
        public string FormatLongName { get; set; }

        /// <summary>
        /// <para>The name of the media format.</para>
        /// </summary>
        [NameInMap("FormatName")]
        [Validation(Required=false)]
        public string FormatName { get; set; }

        /// <summary>
        /// <para>The height of the image, in pixels (px).</para>
        /// </summary>
        [NameInMap("ImageHeight")]
        [Validation(Required=false)]
        public long? ImageHeight { get; set; }

        /// <summary>
        /// <para>The image score information, detected by an AI model.</para>
        /// </summary>
        [NameInMap("ImageScore")]
        [Validation(Required=false)]
        public ImageScore ImageScore { get; set; }

        /// <summary>
        /// <para>The width of the image, in pixels (px).</para>
        /// </summary>
        [NameInMap("ImageWidth")]
        [Validation(Required=false)]
        public long? ImageWidth { get; set; }

        /// <summary>
        /// <para>Summary and description of the file.</para>
        /// <remarks>
        /// <para>Currently not supported</para>
        /// </remarks>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("Insights")]
        [Validation(Required=false)]
        public Insights Insights { get; set; }

        /// <summary>
        /// <para>A list of AI-detected labels for the file.</para>
        /// </summary>
        [NameInMap("Labels")]
        [Validation(Required=false)]
        public List<Label> Labels { get; set; }

        /// <summary>
        /// <para>The language in BCP 47 format.</para>
        /// </summary>
        [NameInMap("Language")]
        [Validation(Required=false)]
        public string Language { get; set; }

        /// <summary>
        /// <para>The GPS latitude and longitude.</para>
        /// </summary>
        [NameInMap("LatLong")]
        [Validation(Required=false)]
        public string LatLong { get; set; }

        /// <summary>
        /// <para>The media type of the file.</para>
        /// </summary>
        [NameInMap("MediaType")]
        [Validation(Required=false)]
        public string MediaType { get; set; }

        /// <summary>
        /// <para>The OCR results.</para>
        /// <remarks>
        /// <para>This feature is not supported.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("OCRContents")]
        [Validation(Required=false)]
        public List<OCRContents> OCRContents { get; set; }

        /// <summary>
        /// <para>The text detected in the image.</para>
        /// </summary>
        [NameInMap("OCRTexts")]
        [Validation(Required=false)]
        public string OCRTexts { get; set; }

        /// <summary>
        /// <para>The CRC-64 value of the object.</para>
        /// </summary>
        [NameInMap("OSSCRC64")]
        [Validation(Required=false)]
        public string OSSCRC64 { get; set; }

        /// <summary>
        /// <para>The OSS delete marker.</para>
        /// </summary>
        [NameInMap("OSSDeleteMarker")]
        [Validation(Required=false)]
        public string OSSDeleteMarker { get; set; }

        /// <summary>
        /// <para>The expiration time of the OSS object.</para>
        /// <para>This parameter is returned only if the Expires HTTP header is set for the OSS object. For more information, see <a href="https://help.aliyun.com/document_detail/31859.html">Manage object metadata</a>.</para>
        /// </summary>
        [NameInMap("OSSExpiration")]
        [Validation(Required=false)]
        public string OSSExpiration { get; set; }

        /// <summary>
        /// <para>The type of the OSS object. A common value is <c>Normal</c>.</para>
        /// </summary>
        [NameInMap("OSSObjectType")]
        [Validation(Required=false)]
        public string OSSObjectType { get; set; }

        /// <summary>
        /// <para>The storage class of the OSS object.</para>
        /// </summary>
        [NameInMap("OSSStorageClass")]
        [Validation(Required=false)]
        public string OSSStorageClass { get; set; }

        /// <summary>
        /// <para>The tags of the OSS object.</para>
        /// <para>For more information, see <a href="https://help.aliyun.com/document_detail/106678.html">Object tagging</a>.</para>
        /// </summary>
        [NameInMap("OSSTagging")]
        [Validation(Required=false)]
        public Dictionary<string, object> OSSTagging { get; set; }

        /// <summary>
        /// <para>The number of tags on the OSS object.</para>
        /// <para>This parameter is returned only if tags are set for the OSS object. For more information, see <a href="https://help.aliyun.com/document_detail/106678.html">Object tagging</a>.</para>
        /// </summary>
        [NameInMap("OSSTaggingCount")]
        [Validation(Required=false)]
        public long? OSSTaggingCount { get; set; }

        /// <summary>
        /// <para>The URI of the OSS file. This parameter is returned only if the URI is a PDS address.</para>
        /// </summary>
        [NameInMap("OSSURI")]
        [Validation(Required=false)]
        public string OSSURI { get; set; }

        /// <summary>
        /// <para>The user-defined metadata of the OSS object.</para>
        /// <para>This parameter is returned only if user-defined metadata is set for the OSS object. For more information, see <a href="https://help.aliyun.com/document_detail/31859.html">Manage object metadata</a>.</para>
        /// </summary>
        [NameInMap("OSSUserMeta")]
        [Validation(Required=false)]
        public Dictionary<string, object> OSSUserMeta { get; set; }

        /// <summary>
        /// <para>The version ID of the OSS object.</para>
        /// <para>This parameter is returned only if versioning is enabled for the bucket. For more information, see <a href="https://help.aliyun.com/document_detail/109695.html">Overview of versioning</a>.</para>
        /// </summary>
        [NameInMap("OSSVersionId")]
        [Validation(Required=false)]
        public string OSSVersionId { get; set; }

        /// <summary>
        /// <para>The access control list (ACL) of the OSS object.</para>
        /// </summary>
        [NameInMap("ObjectACL")]
        [Validation(Required=false)]
        public string ObjectACL { get; set; }

        /// <summary>
        /// <para>The unique ID of the object.</para>
        /// </summary>
        [NameInMap("ObjectId")]
        [Validation(Required=false)]
        public string ObjectId { get; set; }

        /// <summary>
        /// <para>File index status.</para>
        /// </summary>
        [NameInMap("ObjectStatus")]
        [Validation(Required=false)]
        public string ObjectStatus { get; set; }

        /// <summary>
        /// <para>The type of the object. The value is always <b>file</b>.</para>
        /// </summary>
        [NameInMap("ObjectType")]
        [Validation(Required=false)]
        public string ObjectType { get; set; }

        /// <summary>
        /// <para>The rotation value of the image, read from its EXIF data.</para>
        /// <para>This parameter is returned only if this value is available in the EXIF data.</para>
        /// </summary>
        [NameInMap("Orientation")]
        [Validation(Required=false)]
        public long? Orientation { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud account.</para>
        /// </summary>
        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public string OwnerId { get; set; }

        /// <summary>
        /// <para>The number of pages.</para>
        /// <remarks>
        /// <para>This feature is not supported.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("PageCount")]
        [Validation(Required=false)]
        public long? PageCount { get; set; }

        /// <summary>
        /// <para>The performer.</para>
        /// </summary>
        [NameInMap("Performer")]
        [Validation(Required=false)]
        public string Performer { get; set; }

        /// <summary>
        /// <para>The time when the photo was taken.</para>
        /// </summary>
        [NameInMap("ProduceTime")]
        [Validation(Required=false)]
        public string ProduceTime { get; set; }

        /// <summary>
        /// <para>The number of programs in the media container.</para>
        /// </summary>
        [NameInMap("ProgramCount")]
        [Validation(Required=false)]
        public long? ProgramCount { get; set; }

        /// <summary>
        /// <para>The project name. For more information, see <a href="https://help.aliyun.com/document_detail/478153.html">Create a project</a>.</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The reason the file failed to be indexed.</para>
        /// </summary>
        [NameInMap("Reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>A list of scene elements extracted from the video by the AI model during analysis.</para>
        /// </summary>
        [NameInMap("SceneElements")]
        [Validation(Required=false)]
        public List<SceneElement> SceneElements { get; set; }

        /// <summary>
        /// <para>Indicates why this file was returned when you use the SemanticQuery API to perform a semantic search.</para>
        /// </summary>
        [NameInMap("SemanticTypes")]
        [Validation(Required=false)]
        public List<string> SemanticTypes { get; set; }

        /// <summary>
        /// <para>The encryption algorithm of the object.</para>
        /// <para>This parameter is returned only if server-side encryption is enabled for the bucket. For more information, see <a href="https://help.aliyun.com/document_detail/31871.html">Server-side encryption</a>.</para>
        /// </summary>
        [NameInMap("ServerSideDataEncryption")]
        [Validation(Required=false)]
        public string ServerSideDataEncryption { get; set; }

        /// <summary>
        /// <para>The server-side encryption method.</para>
        /// <para>This parameter is returned only if server-side encryption is enabled for the bucket. For more information, see <a href="https://help.aliyun.com/document_detail/31871.html">Server-side encryption</a>.</para>
        /// </summary>
        [NameInMap("ServerSideEncryption")]
        [Validation(Required=false)]
        public string ServerSideEncryption { get; set; }

        /// <summary>
        /// <para>The encryption algorithm used for server-side encryption with customer-provided keys.</para>
        /// </summary>
        [NameInMap("ServerSideEncryptionCustomerAlgorithm")]
        [Validation(Required=false)]
        public string ServerSideEncryptionCustomerAlgorithm { get; set; }

        /// <summary>
        /// <para>The ID of the customer master key (CMK) that is managed by KMS.</para>
        /// <para>This parameter is returned only if server-side encryption is enabled for the bucket. For more information, see <a href="https://help.aliyun.com/document_detail/31871.html">Server-side encryption</a>.</para>
        /// </summary>
        [NameInMap("ServerSideEncryptionKeyId")]
        [Validation(Required=false)]
        public string ServerSideEncryptionKeyId { get; set; }

        /// <summary>
        /// <para>The size of the file, in bytes.</para>
        /// </summary>
        [NameInMap("Size")]
        [Validation(Required=false)]
        public long? Size { get; set; }

        /// <summary>
        /// <para>The start time of the first frame, in seconds.</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public double? StartTime { get; set; }

        /// <summary>
        /// <para>The number of media streams in the media container.</para>
        /// </summary>
        [NameInMap("StreamCount")]
        [Validation(Required=false)]
        public long? StreamCount { get; set; }

        /// <summary>
        /// <para>A list of subtitle streams.</para>
        /// </summary>
        [NameInMap("Subtitles")]
        [Validation(Required=false)]
        public List<SubtitleStream> Subtitles { get; set; }

        /// <summary>
        /// <para>The timezone.</para>
        /// <remarks>
        /// <para>This feature is not supported.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("Timezone")]
        [Validation(Required=false)]
        public string Timezone { get; set; }

        /// <summary>
        /// <para>The title of the file.</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>A reserved parameter.</para>
        /// <remarks>
        /// <para>This feature is not supported.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("TravelClusterId")]
        [Validation(Required=false)]
        public string TravelClusterId { get; set; }

        /// <summary>
        /// <para>The address of the file.</para>
        /// <para>An OSS URI must be in the <c>oss://${Bucket}/${Object}</c> format, where <c>${Bucket}</c> is the name of the bucket in the same region as the current project and <c>${Object}</c> is the full path to the object, including the file extension.</para>
        /// <para>A PDS URI must be in the <c>pds://domains/${domain}/drives/${drive}/files/${file}/revisions/${revision}</c> format.</para>
        /// </summary>
        [NameInMap("URI")]
        [Validation(Required=false)]
        public string URI { get; set; }

        /// <summary>
        /// <para>The time when the metadata was last updated. The time is in the RFC3339Nano format.</para>
        /// </summary>
        [NameInMap("UpdateTime")]
        [Validation(Required=false)]
        public string UpdateTime { get; set; }

        /// <summary>
        /// <para>The height of the video, in pixels (px).</para>
        /// </summary>
        [NameInMap("VideoHeight")]
        [Validation(Required=false)]
        public long? VideoHeight { get; set; }

        /// <summary>
        /// <para>A list of video streams.</para>
        /// </summary>
        [NameInMap("VideoStreams")]
        [Validation(Required=false)]
        public List<VideoStream> VideoStreams { get; set; }

        /// <summary>
        /// <para>The width of the video, in pixels (px).</para>
        /// </summary>
        [NameInMap("VideoWidth")]
        [Validation(Required=false)]
        public long? VideoWidth { get; set; }

    }

}
