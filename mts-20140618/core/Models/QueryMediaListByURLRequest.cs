// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class QueryMediaListByURLRequest : TeaModel {
        /// <summary>
        /// <para>The URLs of the media files to be queried. You can log on to the MPS console, choose <b>Media management</b> &gt; <b>Media list</b> to find the media file to be queried, click <b>Manage</b> in the <b>Actions</b> column, and obtain the media file URL on the <b>Obtain transcoding URL</b> tab. Separate multiple URLs with commas (,). You can query up to 10 URLs at a time.</para>
        /// <list type="bullet">
        /// <item><description><para>The URL must comply with RFC 3986. It must be UTF-8 encoded, and reserved characters must be URL-encoded. For more information, see <a href="https://help.aliyun.com/document_detail/423796.html">URL encoding</a>. The URL cannot exceed 3,200 bytes in length.</para>
        /// </description></item>
        /// <item><description><para>Only OSS HTTP URLs are supported. CDN URLs and HTTPS URLs are not supported.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://example-bucket-****.oss-cn-shanghai.aliyuncs.com/example.mp4">http://example-bucket-****.oss-cn-shanghai.aliyuncs.com/example.mp4</a></para>
        /// </summary>
        [NameInMap("FileURLs")]
        [Validation(Required=false)]
        public string FileURLs { get; set; }

        /// <summary>
        /// <para>Specifies whether the response includes media information.
        /// Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Included.</description></item>
        /// <item><description>false: Not included.</description></item>
        /// </list>
        /// <para>Default value: <b>false</b>.</para>
        /// <pre><c>&gt; To obtain detailed media information, set this parameter to true.
        /// </c></pre>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeMediaInfo")]
        [Validation(Required=false)]
        public bool? IncludeMediaInfo { get; set; }

        /// <summary>
        /// <para>Specifies whether the response includes playback information.</para>
        /// <para>Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Included.</description></item>
        /// <item><description>false: Not included.</description></item>
        /// </list>
        /// <para>Default value: <b>false</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludePlayList")]
        [Validation(Required=false)]
        public bool? IncludePlayList { get; set; }

        /// <summary>
        /// <para>Specifies whether the response includes snapshot information.
        /// Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Included.</description></item>
        /// <item><description>false: Not included.</description></item>
        /// </list>
        /// <para>Default value: <b>false</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeSnapshotList")]
        [Validation(Required=false)]
        public bool? IncludeSnapshotList { get; set; }

        /// <summary>
        /// <para>Specifies whether the response includes the summary list.
        /// Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Yes.</description></item>
        /// <item><description>false: No.</description></item>
        /// </list>
        /// <para>Default value: <b>false</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeSummaryList")]
        [Validation(Required=false)]
        public bool? IncludeSummaryList { get; set; }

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

    }

}
