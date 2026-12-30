// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class ForkKnowledgeFileRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the ADB instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-bp19aaaaaa****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The ID of the knowledge base file. You must specify either FileId or FileLocation, but not both. The value must be a decimal positive integer string without leading zeros, ranging from 1 to 9223372036854775807.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("FileId")]
        [Validation(Required=false)]
        public string FileId { get; set; }

        /// <summary>
        /// <para>The location of a single file in the knowledge base. You must specify either FileLocation or FileId, but not both. You cannot specify a directory. The location must uniquely identify an existing file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://bucket/doc.pdf</para>
        /// </summary>
        [NameInMap("FileLocation")]
        [Validation(Required=false)]
        public string FileLocation { get; set; }

        /// <summary>
        /// <para>The initial business tags for the new record. Use a JSON object or a JSON string of an array of tag_key/tag_value objects. If this parameter is omitted, the source tags are not inherited.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;biz.game&quot;:&quot;yys&quot;}</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public string Tags { get; set; }

        /// <summary>
        /// <para>The initial authorized user for the new record. You can pass a single user identifier or a JSON string of a user array. If this parameter is omitted, no initial user authorization is granted, and the source authorization is not inherited.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;alice&quot;,&quot;bob&quot;]</para>
        /// </summary>
        [NameInMap("UploadUser")]
        [Validation(Required=false)]
        public string UploadUser { get; set; }

    }

}
