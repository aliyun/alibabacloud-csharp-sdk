// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class AddMediaRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the category to which the media file belongs. The ID cannot be a negative number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("CateId")]
        [Validation(Required=false)]
        public long? CateId { get; set; }

        /// <summary>
        /// <para>The URL of the cover image. This is the storage address of the cover image that you want to set. You can obtain the URL by choosing <b>MPS Console</b> &gt; <b>Workflows</b> &gt; <b>Media Buckets</b> or <b>OSS Console</b> &gt; <b>My Access Paths</b>.</para>
        /// <list type="bullet">
        /// <item><description>The URL cannot exceed 3,200 bytes in length.</description></item>
        /// <item><description>The URL must comply with RFC 2396 and be encoded in UTF-8 and URL-encoded. For more information, see <a href="https://help.aliyun.com/document_detail/423796.html">URL encoding</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://bucket.oss-cn-hangzhou.aliyuncs.com/example/1.png">http://bucket.oss-cn-hangzhou.aliyuncs.com/example/1.png</a></para>
        /// </summary>
        [NameInMap("CoverURL")]
        [Validation(Required=false)]
        public string CoverURL { get; set; }

        /// <summary>
        /// <para>The description.</para>
        /// <list type="bullet">
        /// <item><description>The description cannot exceed 1,024 bytes in length.</description></item>
        /// <item><description>The description must be encoded in UTF-8.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>A test video</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The path of the input file. You can obtain the path from the MPS or OSS console. For detailed trigger rules, see <b>Workflow trigger matching rules</b> below.</para>
        /// <list type="bullet">
        /// <item><description>Only OSS HTTP URLs are supported. CDN URLs and HTTPS URLs are not supported.</description></item>
        /// <item><description>The URL cannot exceed 3,200 bytes in length.</description></item>
        /// <item><description>The URL must comply with RFC 2396 and be encoded in UTF-8 and URL-encoded. For more information, see <a href="https://help.aliyun.com/document_detail/423796.html">URL encoding</a>.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://bucket.oss-cn-hangzhou.aliyuncs.com/A/B/C/test.mp4">http://bucket.oss-cn-hangzhou.aliyuncs.com/A/B/C/test.mp4</a></para>
        /// </summary>
        [NameInMap("FileURL")]
        [Validation(Required=false)]
        public string FileURL { get; set; }

        /// <summary>
        /// <para>Specifies whether to check whether the specified workflow supports the input path. We recommend that you set this parameter to true to avoid errors caused by incorrect paths. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b>: checks the input path.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: does not check the input path.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("InputUnbind")]
        [Validation(Required=false)]
        public bool? InputUnbind { get; set; }

        /// <summary>
        /// <para>The ID of the media workflow. You can obtain the ID from the MPS console or by calling the <a href="https://help.aliyun.com/document_detail/44437.html">Add a media workflow</a> operation.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The task for this parameter is an <a href="https://help.aliyun.com/document_detail/3027615.html">asynchronous task</a>. After the task is submitted, it is not completed immediately but queued for asynchronous execution in the background.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>07da6c65da7f458997336e0de192****</para>
        /// </summary>
        [NameInMap("MediaWorkflowId")]
        [Validation(Required=false)]
        public string MediaWorkflowId { get; set; }

        /// <summary>
        /// <para>The custom user data of the media workflow.</para>
        /// <list type="bullet">
        /// <item><description>The data cannot exceed 1,024 bytes in length.</description></item>
        /// <item><description>The data must be encoded in UTF-8.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("MediaWorkflowUserData")]
        [Validation(Required=false)]
        public string MediaWorkflowUserData { get; set; }

        /// <summary>
        /// <para>The override parameters.</para>
        /// <list type="bullet">
        /// <item><description>Example 1: Override subtitles for HLS packaging: <c>{&quot;WebVTTSubtitleOverrides&quot;,[{&quot;RefActivityName&quot;:&quot;subtitleNode&quot;,&quot;WebVTTSubtitleURL&quot;:&quot;http://test.oss-cn-hangzhou.aliyuncs.com/example1.vtt&quot;}]}</c>.</description></item>
        /// <item><description>Example 2: Override subtitles for DASH packaging: <c>{&quot;subtitleTransNodeName&quot;:{&quot;InputConfig&quot;:{&quot;Format&quot;:&quot;stl&quot;,&quot;InputFile&quot;:{&quot;URL&quot;:&quot;http://subtitleBucket.oss-cn-hangzhou.aliyuncs.com/package/example/CENG.stl&quot;}}}}</c>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{“subtitleTransNodeName”:{“InputConfig”:{“Format”:”stl”,”InputFile”:{“URL”:”<a href="http://exampleBucket.oss-cn-hangzhou.aliyuncs.com/package/example/CENG.stl%22%7D%7D%7D%7D">http://exampleBucket.oss-cn-hangzhou.aliyuncs.com/package/example/CENG.stl&quot;}}}}</a></para>
        /// </summary>
        [NameInMap("OverrideParams")]
        [Validation(Required=false)]
        public string OverrideParams { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// <remarks>
        /// <para>In ApsaraVideo Media Processing, each tag of a media file is independent. You can search the Media Library to find all media files that have the same tag.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><para>Separate multiple tags with commas (,). You can specify up to 16 tags.</para>
        /// </description></item>
        /// <item><description><para>A single tag cannot exceed 32 bytes in length.</para>
        /// </description></item>
        /// <item><description><para>The tags must be encoded in UTF-8.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>tag1,tag2</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public string Tags { get; set; }

        /// <summary>
        /// <para>The title of the media file.</para>
        /// <list type="bullet">
        /// <item><description>The title cannot exceed 128 bytes in length.</description></item>
        /// <item><description>The title must be encoded in UTF-8.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>mytest</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
