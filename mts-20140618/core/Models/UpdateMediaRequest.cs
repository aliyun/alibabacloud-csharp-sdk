// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class UpdateMediaRequest : TeaModel {
        /// <summary>
        /// <para>The category ID. The value must be an integer.</para>
        /// <list type="bullet">
        /// <item><description>If you do not specify this parameter, the field is cleared.</description></item>
        /// <item><description>The value cannot be a negative number.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CateId")]
        [Validation(Required=false)]
        public long? CateId { get; set; }

        /// <summary>
        /// <para>The URL of the cover image. This is the storage address of the cover image that you want to set. You can obtain the address from the <b>MPS console</b> &gt; <b>workflow management</b> &gt; <b>media bucket</b> or the <b>OSS console</b> &gt; <b>my access paths</b>.</para>
        /// <list type="bullet">
        /// <item><description>The value can be up to 3,200 bytes in size.</description></item>
        /// <item><description>The URL must comply with RFC 2396 (UTF-8 encoded and URL-encoded). For more information, see <a href="https://help.aliyun.com/document_detail/423796.html">URL encoding description</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://example-bucket-****.oss-cn-hangzhou.aliyuncs.com/test****.jpg">http://example-bucket-****.oss-cn-hangzhou.aliyuncs.com/test****.jpg</a></para>
        /// </summary>
        [NameInMap("CoverURL")]
        [Validation(Required=false)]
        public string CoverURL { get; set; }

        /// <summary>
        /// <para>The description of the media file. Chinese characters, English letters, and digits are supported.</para>
        /// <list type="bullet">
        /// <item><description>If you do not specify this parameter, the field is cleared.</description></item>
        /// <item><description>The value must be UTF-8 encoded and can be up to 1,024 bytes in size.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>example description</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ID of the media file whose basic information you want to update. You can obtain the ID from the <b>MPS console</b> &gt; <b>media management</b> &gt; <b>media list</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3e1cd21131a94525be55acf65888****</para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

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
        /// <list type="bullet">
        /// <item><description>Separate multiple tags with commas (,). You can specify up to 16 tags.</description></item>
        /// <item><description>Each tag can be up to 32 bytes in size.</description></item>
        /// <item><description>The value must be UTF-8 encoded.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>tag1,tag2</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public string Tags { get; set; }

        /// <summary>
        /// <para>The title of the media file. Chinese characters, English letters, and digits are supported.</para>
        /// <list type="bullet">
        /// <item><description>If you do not specify this parameter, the field is cleared.</description></item>
        /// <item><description>The value must be UTF-8 encoded and can be up to 128 bytes in size.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>hello</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
