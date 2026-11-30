// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class VodPackagingGroup : TeaModel {
        /// <summary>
        /// <para>The approximate number of packaged assets in the packaging group. This value cannot be used as a strict real-time count.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ApproximateAssetCount")]
        [Validation(Required=false)]
        public long? ApproximateAssetCount { get; set; }

        /// <summary>
        /// <para>The number of packaging configurations in the packaging group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ConfigurationCount")]
        [Validation(Required=false)]
        public long? ConfigurationCount { get; set; }

        /// <summary>
        /// <para>The creation time of the packaging group. This value is returned by the service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-11-21T06:45:32Z</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The description of the packaging group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Course video VOD packaging group</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The playback domain name of the packaging group. All VOD packaged assets in the same packaging group share the same domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vod.example.com</para>
        /// </summary>
        [NameInMap("DomainName")]
        [Validation(Required=false)]
        public string DomainName { get; set; }

        /// <summary>
        /// <para>The name of the packaging group. It is unique per user, up to 128 characters in length, and matches the format [A-Za-z0-9_-]+.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-group</para>
        /// </summary>
        [NameInMap("GroupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

    }

}
